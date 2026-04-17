using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PizzaOrderMonitoringSystem
{
    public sealed class AuthService
    {
        public AppSession Authenticate(string username, string password)
        {
            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT Id, Username, Role
FROM Users
WHERE Username = @Username AND PasswordHash = @PasswordHash;";
                    command.Parameters.AddWithValue("@Username", username.Trim());
                    command.Parameters.AddWithValue("@PasswordHash", Database.HashPassword(password));

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return new AppSession(
                            Convert.ToInt32(reader["Id"], CultureInfo.InvariantCulture),
                            reader["Username"].ToString(),
                            reader["Role"].ToString());
                    }
                }
            }
        }
    }

    public sealed class ProductService
    {
        public List<ProductRecord> GetActiveProducts()
        {
            List<ProductRecord> products = new List<ProductRecord>();

            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT Id, Name, Category, Price, Description, IsActive
FROM Products
WHERE IsActive = 1
ORDER BY Category, Name;";

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new ProductRecord
                            {
                                Id = Convert.ToInt32(reader["Id"], CultureInfo.InvariantCulture),
                                Name = reader["Name"].ToString(),
                                Category = reader["Category"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"], CultureInfo.InvariantCulture),
                                Description = reader["Description"].ToString(),
                                IsActive = Convert.ToInt32(reader["IsActive"], CultureInfo.InvariantCulture) == 1
                            });
                        }
                    }
                }
            }

            return products;
        }
    }

    public sealed class InventoryService
    {
        public List<IngredientRecord> GetIngredients()
        {
            List<IngredientRecord> ingredients = new List<IngredientRecord>();

            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT Id, Name, Category, QuantityInStock, UnitPrice, ReorderLevel
FROM Ingredients
ORDER BY Name;";

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ingredients.Add(MapIngredient(reader));
                        }
                    }
                }
            }

            return ingredients;
        }

        public List<IngredientRecord> SaveIngredient(IngredientInput ingredient)
        {
            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    if (ingredient.Id == 0)
                    {
                        Database.ExecuteNonQuery(
                            connection,
                            transaction,
                            @"INSERT INTO Ingredients (Name, Category, QuantityInStock, UnitPrice, ReorderLevel)
VALUES (@Name, @Category, @QuantityInStock, @UnitPrice, @ReorderLevel);",
                            new SqliteParameter("@Name", ingredient.Name.Trim()),
                            new SqliteParameter("@Category", ingredient.Category.Trim()),
                            new SqliteParameter("@QuantityInStock", ingredient.QuantityInStock),
                            new SqliteParameter("@UnitPrice", ingredient.UnitPrice),
                            new SqliteParameter("@ReorderLevel", ingredient.ReorderLevel));
                    }
                    else
                    {
                        Database.ExecuteNonQuery(
                            connection,
                            transaction,
                            @"UPDATE Ingredients
SET Name = @Name,
    Category = @Category,
    QuantityInStock = @QuantityInStock,
    UnitPrice = @UnitPrice,
    ReorderLevel = @ReorderLevel
WHERE Id = @Id;",
                            new SqliteParameter("@Name", ingredient.Name.Trim()),
                            new SqliteParameter("@Category", ingredient.Category.Trim()),
                            new SqliteParameter("@QuantityInStock", ingredient.QuantityInStock),
                            new SqliteParameter("@UnitPrice", ingredient.UnitPrice),
                            new SqliteParameter("@ReorderLevel", ingredient.ReorderLevel),
                            new SqliteParameter("@Id", ingredient.Id));
                    }

                    List<IngredientRecord> lowStockItems = GetLowStock(connection, transaction);
                    transaction.Commit();
                    AppEvents.RaiseDataChanged();
                    return lowStockItems;
                }
            }
        }

        public List<IngredientRecord> DeleteIngredient(int ingredientId)
        {
            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    int recipeUsageCount = Database.GetScalarInt(
                        connection,
                        transaction,
                        "SELECT COUNT(*) FROM ProductIngredients WHERE IngredientId = @IngredientId;",
                        new SqliteParameter("@IngredientId", ingredientId));

                    if (recipeUsageCount > 0)
                    {
                        throw new InvalidOperationException("Ingredient is linked to a product recipe and cannot be deleted.");
                    }

                    Database.ExecuteNonQuery(
                        connection,
                        transaction,
                        "DELETE FROM Ingredients WHERE Id = @Id;",
                        new SqliteParameter("@Id", ingredientId));

                    List<IngredientRecord> lowStockItems = GetLowStock(connection, transaction);
                    transaction.Commit();
                    AppEvents.RaiseDataChanged();
                    return lowStockItems;
                }
            }
        }

        public List<IngredientRecord> GetLowStockItems()
        {
            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                return GetLowStock(connection, null);
            }
        }

        private static IngredientRecord MapIngredient(SqliteDataReader reader)
        {
            return new IngredientRecord
            {
                Id = Convert.ToInt32(reader["Id"], CultureInfo.InvariantCulture),
                Name = reader["Name"].ToString(),
                Category = reader["Category"].ToString(),
                QuantityInStock = Convert.ToDecimal(reader["QuantityInStock"], CultureInfo.InvariantCulture),
                UnitPrice = Convert.ToDecimal(reader["UnitPrice"], CultureInfo.InvariantCulture),
                ReorderLevel = Convert.ToDecimal(reader["ReorderLevel"], CultureInfo.InvariantCulture)
            };
        }

        internal static List<IngredientRecord> GetLowStock(SqliteConnection connection, SqliteTransaction transaction)
        {
            List<IngredientRecord> items = new List<IngredientRecord>();
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"SELECT Id, Name, Category, QuantityInStock, UnitPrice, ReorderLevel
FROM Ingredients
WHERE QuantityInStock <= ReorderLevel
ORDER BY QuantityInStock ASC, Name ASC;";

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapIngredient(reader));
                    }
                }
            }

            return items;
        }
    }

    public sealed class OrderService
    {
        public OrderResult CompleteOrder(string customerName, string orderType, string notes, List<OrderItemInput> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new InvalidOperationException("Add at least one product before completing the order.");
            }

            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    Dictionary<int, decimal> requiredIngredients = GetRequiredIngredients(connection, transaction, items);
                    EnsureInventoryAvailability(connection, transaction, requiredIngredients);

                    decimal totalAmount = items.Sum(item => item.LineTotal);
                    int orderId = Database.ExecuteInsert(
                        connection,
                        transaction,
                        @"INSERT INTO Orders (CustomerName, OrderType, Notes, TotalAmount, CreatedAt, Status)
VALUES (@CustomerName, @OrderType, @Notes, @TotalAmount, @CreatedAt, @Status);
SELECT last_insert_rowid();",
                        new SqliteParameter("@CustomerName", string.IsNullOrWhiteSpace(customerName) ? "Walk-in Customer" : customerName.Trim()),
                        new SqliteParameter("@OrderType", orderType),
                        new SqliteParameter("@Notes", notes ?? string.Empty),
                        new SqliteParameter("@TotalAmount", totalAmount),
                        new SqliteParameter("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                        new SqliteParameter("@Status", "Completed"));

                    foreach (OrderItemInput item in items)
                    {
                        Database.ExecuteNonQuery(
                            connection,
                            transaction,
                            @"INSERT INTO OrderItems (OrderId, ProductId, Quantity, Price)
VALUES (@OrderId, @ProductId, @Quantity, @Price);",
                            new SqliteParameter("@OrderId", orderId),
                            new SqliteParameter("@ProductId", item.ProductId),
                            new SqliteParameter("@Quantity", item.Quantity),
                            new SqliteParameter("@Price", item.UnitPrice));
                    }

                    foreach (KeyValuePair<int, decimal> entry in requiredIngredients)
                    {
                        Database.ExecuteNonQuery(
                            connection,
                            transaction,
                            @"UPDATE Ingredients
SET QuantityInStock = QuantityInStock - @QuantityRequired
WHERE Id = @IngredientId;",
                            new SqliteParameter("@QuantityRequired", entry.Value),
                            new SqliteParameter("@IngredientId", entry.Key));
                    }

                    List<IngredientRecord> lowStockItems = InventoryService.GetLowStock(connection, transaction);
                    transaction.Commit();
                    AppEvents.RaiseDataChanged();

                    return new OrderResult
                    {
                        OrderId = orderId,
                        LowStockItems = lowStockItems
                    };
                }
            }
        }

        private static Dictionary<int, decimal> GetRequiredIngredients(SqliteConnection connection, SqliteTransaction transaction, IEnumerable<OrderItemInput> items)
        {
            Dictionary<int, decimal> requiredIngredients = new Dictionary<int, decimal>();

            foreach (OrderItemInput item in items)
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = @"SELECT IngredientId, QuantityRequired
FROM ProductIngredients
WHERE ProductId = @ProductId;";
                    command.Parameters.AddWithValue("@ProductId", item.ProductId);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int ingredientId = Convert.ToInt32(reader["IngredientId"], CultureInfo.InvariantCulture);
                            decimal quantityRequired = Convert.ToDecimal(reader["QuantityRequired"], CultureInfo.InvariantCulture) * item.Quantity;

                            if (!requiredIngredients.ContainsKey(ingredientId))
                            {
                                requiredIngredients[ingredientId] = 0m;
                            }

                            requiredIngredients[ingredientId] += quantityRequired;
                        }
                    }
                }
            }

            return requiredIngredients;
        }

        private static void EnsureInventoryAvailability(SqliteConnection connection, SqliteTransaction transaction, IDictionary<int, decimal> requiredIngredients)
        {
            foreach (KeyValuePair<int, decimal> entry in requiredIngredients)
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = @"SELECT Name, QuantityInStock
FROM Ingredients
WHERE Id = @IngredientId;";
                    command.Parameters.AddWithValue("@IngredientId", entry.Key);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Recipe ingredient was not found.");
                        }

                        decimal quantityInStock = Convert.ToDecimal(reader["QuantityInStock"], CultureInfo.InvariantCulture);
                        if (quantityInStock < entry.Value)
                        {
                            throw new InvalidOperationException(
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    "{0} is out of stock for this order. Required: {1:0.##}, Available: {2:0.##}.",
                                    reader["Name"],
                                    entry.Value,
                                    quantityInStock));
                        }
                    }
                }
            }
        }
    }

    public sealed class DashboardService
    {
        public DashboardSnapshot GetSnapshot()
        {
            DashboardSnapshot snapshot = new DashboardSnapshot();

            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT IFNULL(SUM(TotalAmount), 0) FROM Orders WHERE Status = 'Completed';";
                    snapshot.TotalRevenue = Convert.ToDecimal(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                }

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT COUNT(*) FROM Orders WHERE Status = 'Completed';";
                    snapshot.CompletedOrders = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                }

                snapshot.TopProducts = GetProductSales(connection, null, null).Take(6).ToList();
                snapshot.LowStockItems = new InventoryService().GetLowStockItems();
            }

            return snapshot;
        }

        internal static List<ProductSalesPoint> GetProductSales(SqliteConnection connection, DateTime? fromDate, DateTime? toDate)
        {
            List<ProductSalesPoint> sales = new List<ProductSalesPoint>();

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(@"SELECT p.Name AS ProductName,
       SUM(oi.Quantity) AS QuantitySold,
       SUM(oi.Quantity * oi.Price) AS Revenue
FROM OrderItems oi
INNER JOIN Orders o ON o.Id = oi.OrderId
INNER JOIN Products p ON p.Id = oi.ProductId
WHERE o.Status = 'Completed'");

            if (fromDate.HasValue)
            {
                sql.AppendLine("AND date(o.CreatedAt) >= date(@FromDate)");
            }

            if (toDate.HasValue)
            {
                sql.AppendLine("AND date(o.CreatedAt) <= date(@ToDate)");
            }

            sql.AppendLine("GROUP BY p.Name ORDER BY QuantitySold DESC, ProductName ASC;");

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = sql.ToString();
                if (fromDate.HasValue)
                {
                    command.Parameters.AddWithValue("@FromDate", fromDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                }

                if (toDate.HasValue)
                {
                    command.Parameters.AddWithValue("@ToDate", toDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                }

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sales.Add(new ProductSalesPoint
                        {
                            ProductName = reader["ProductName"].ToString(),
                            QuantitySold = Convert.ToInt32(reader["QuantitySold"], CultureInfo.InvariantCulture),
                            Revenue = Convert.ToDecimal(reader["Revenue"], CultureInfo.InvariantCulture)
                        });
                    }
                }
            }

            return sales;
        }
    }

    public sealed class SalesService
    {
        public SalesSummary GetSalesSummary(DateTime fromDate, DateTime toDate)
        {
            SalesSummary summary = new SalesSummary();

            using (SqliteConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT o.Id,
       o.CustomerName,
       o.OrderType,
       o.TotalAmount,
       o.CreatedAt,
       o.Status,
       GROUP_CONCAT(p.Name || ' x' || oi.Quantity, ', ') AS Items
FROM Orders o
LEFT JOIN OrderItems oi ON oi.OrderId = o.Id
LEFT JOIN Products p ON p.Id = oi.ProductId
WHERE o.Status = 'Completed'
  AND date(o.CreatedAt) >= date(@FromDate)
  AND date(o.CreatedAt) <= date(@ToDate)
GROUP BY o.Id, o.CustomerName, o.OrderType, o.TotalAmount, o.CreatedAt, o.Status
ORDER BY o.CreatedAt DESC;";
                    command.Parameters.AddWithValue("@FromDate", fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue("@ToDate", toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                    summary.Orders = new List<SalesOrderRecord>();
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            summary.Orders.Add(new SalesOrderRecord
                            {
                                Id = Convert.ToInt32(reader["Id"], CultureInfo.InvariantCulture),
                                CustomerName = reader["CustomerName"].ToString(),
                                OrderType = reader["OrderType"].ToString(),
                                Items = reader["Items"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"], CultureInfo.InvariantCulture),
                                CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString(), CultureInfo.InvariantCulture),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT IFNULL(SUM(TotalAmount), 0)
FROM Orders
WHERE Status = 'Completed'
  AND date(CreatedAt) >= date(@FromDate)
  AND date(CreatedAt) <= date(@ToDate);";
                    command.Parameters.AddWithValue("@FromDate", fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue("@ToDate", toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    summary.TotalRevenue = Convert.ToDecimal(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                }

                summary.ProductSales = DashboardService.GetProductSales(connection, fromDate, toDate);
                ProductSalesPoint topProduct = summary.ProductSales.FirstOrDefault();
                summary.BestSeller = topProduct == null
                    ? "No sales in selected range"
                    : string.Format(CultureInfo.InvariantCulture, "{0} ({1} sold)", topProduct.ProductName, topProduct.QuantitySold);
            }

            return summary;
        }
    }
}
