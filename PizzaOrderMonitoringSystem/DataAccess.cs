using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PizzaOrderMonitoringSystem
{
    public static class Database
    {
        private static readonly string DatabasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pizza-monitoring.db");
        private static readonly string ConnectionString = "Data Source=" + DatabasePath + ";Mode=ReadWriteCreate";

        public static void Initialize()
        {
            bool isNewFile = !File.Exists(DatabasePath);

            using (SqliteConnection connection = CreateConnection())
            {
                connection.Open();
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    ExecuteNonQuery(connection, transaction, @"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL
);");

                    ExecuteNonQuery(connection, transaction, @"
CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Category TEXT NOT NULL,
    Price REAL NOT NULL,
    Description TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1
);");

                    ExecuteNonQuery(connection, transaction, @"
CREATE TABLE IF NOT EXISTS Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerName TEXT,
    OrderType TEXT NOT NULL,
    Notes TEXT,
    TotalAmount REAL NOT NULL,
    CreatedAt TEXT NOT NULL,
    Status TEXT NOT NULL
);");

                    ExecuteNonQuery(connection, transaction, @"
CREATE TABLE IF NOT EXISTS OrderItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    Quantity INTEGER NOT NULL,
    Price REAL NOT NULL,
    FOREIGN KEY(OrderId) REFERENCES Orders(Id),
    FOREIGN KEY(ProductId) REFERENCES Products(Id)
);");

                    ExecuteNonQuery(connection, transaction, @"
CREATE TABLE IF NOT EXISTS Ingredients (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Category TEXT NOT NULL,
    QuantityInStock REAL NOT NULL,
    UnitPrice REAL NOT NULL,
    ReorderLevel REAL NOT NULL
);");

                    ExecuteNonQuery(connection, transaction, @"
CREATE TABLE IF NOT EXISTS ProductIngredients (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId INTEGER NOT NULL,
    IngredientId INTEGER NOT NULL,
    QuantityRequired REAL NOT NULL,
    FOREIGN KEY(ProductId) REFERENCES Products(Id),
    FOREIGN KEY(IngredientId) REFERENCES Ingredients(Id)
);");

                    EnsureOrderNotesColumn(connection, transaction);
                    SeedData(connection, transaction, isNewFile);
                    transaction.Commit();
                }
            }
        }

        public static SqliteConnection CreateConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte value in bytes)
                {
                    builder.Append(value.ToString("x2", CultureInfo.InvariantCulture));
                }

                return builder.ToString();
            }
        }

        private static void EnsureOrderNotesColumn(SqliteConnection connection, SqliteTransaction transaction)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "PRAGMA table_info(Orders);";
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (string.Equals(reader["name"].ToString(), "Notes", StringComparison.OrdinalIgnoreCase))
                        {
                            return;
                        }
                    }
                }
            }

            ExecuteNonQuery(connection, transaction, "ALTER TABLE Orders ADD COLUMN Notes TEXT;");
        }

        private static void SeedData(SqliteConnection connection, SqliteTransaction transaction, bool isNewFile)
        {
            if (!isNewFile && GetScalarInt(connection, transaction, "SELECT COUNT(*) FROM Users;") > 0)
            {
                return;
            }

            InsertUser(connection, transaction, "admin", "admin123", UserRole.Admin);
            InsertUser(connection, transaction, "staff", "staff123", UserRole.Staff);

            int doughId = InsertIngredient(connection, transaction, "Pizza Dough", "Base", 40m, 1.50m, 8m);
            int sauceId = InsertIngredient(connection, transaction, "Tomato Sauce", "Sauce", 20m, 0.80m, 5m);
            int cheeseId = InsertIngredient(connection, transaction, "Mozzarella", "Cheese", 25m, 1.20m, 6m);
            int pepperoniId = InsertIngredient(connection, transaction, "Pepperoni", "Meat", 16m, 1.80m, 4m);
            int hamId = InsertIngredient(connection, transaction, "Ham", "Meat", 12m, 1.60m, 3m);
            int pineappleId = InsertIngredient(connection, transaction, "Pineapple", "Fruit", 10m, 1.10m, 3m);
            int sodaId = InsertIngredient(connection, transaction, "Soda Bottles", "Beverage", 18m, 0.55m, 6m);
            int waterId = InsertIngredient(connection, transaction, "Water Bottles", "Beverage", 24m, 0.35m, 6m);

            int margheritaId = InsertProduct(connection, transaction, "Margherita Pizza", "Pizza", 9.99m, "Classic cheese and tomato pizza.");
            int pepperoniPizzaId = InsertProduct(connection, transaction, "Pepperoni Pizza", "Pizza", 11.99m, "Pepperoni pizza with extra cheese.");
            int hawaiianId = InsertProduct(connection, transaction, "Hawaiian Pizza", "Pizza", 12.49m, "Ham and pineapple pizza.");
            int colaId = InsertProduct(connection, transaction, "Cola", "Beverage", 1.99m, "Bottled cola.");
            int mineralWaterId = InsertProduct(connection, transaction, "Mineral Water", "Beverage", 1.49m, "Chilled bottled water.");

            InsertRecipe(connection, transaction, margheritaId, doughId, 1m);
            InsertRecipe(connection, transaction, margheritaId, sauceId, 0.30m);
            InsertRecipe(connection, transaction, margheritaId, cheeseId, 0.50m);

            InsertRecipe(connection, transaction, pepperoniPizzaId, doughId, 1m);
            InsertRecipe(connection, transaction, pepperoniPizzaId, sauceId, 0.30m);
            InsertRecipe(connection, transaction, pepperoniPizzaId, cheeseId, 0.55m);
            InsertRecipe(connection, transaction, pepperoniPizzaId, pepperoniId, 0.40m);

            InsertRecipe(connection, transaction, hawaiianId, doughId, 1m);
            InsertRecipe(connection, transaction, hawaiianId, sauceId, 0.30m);
            InsertRecipe(connection, transaction, hawaiianId, cheeseId, 0.55m);
            InsertRecipe(connection, transaction, hawaiianId, hamId, 0.35m);
            InsertRecipe(connection, transaction, hawaiianId, pineappleId, 0.25m);

            InsertRecipe(connection, transaction, colaId, sodaId, 1m);
            InsertRecipe(connection, transaction, mineralWaterId, waterId, 1m);
        }

        private static void InsertUser(SqliteConnection connection, SqliteTransaction transaction, string username, string password, string role)
        {
            ExecuteNonQuery(
                connection,
                transaction,
                "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@Username, @PasswordHash, @Role);",
                new SqliteParameter("@Username", username),
                new SqliteParameter("@PasswordHash", HashPassword(password)),
                new SqliteParameter("@Role", role));
        }

        private static int InsertProduct(SqliteConnection connection, SqliteTransaction transaction, string name, string category, decimal price, string description)
        {
            return ExecuteInsert(
                connection,
                transaction,
                "INSERT INTO Products (Name, Category, Price, Description, IsActive) VALUES (@Name, @Category, @Price, @Description, 1); SELECT last_insert_rowid();",
                new SqliteParameter("@Name", name),
                new SqliteParameter("@Category", category),
                new SqliteParameter("@Price", price),
                new SqliteParameter("@Description", description));
        }

        private static int InsertIngredient(SqliteConnection connection, SqliteTransaction transaction, string name, string category, decimal quantity, decimal unitPrice, decimal reorderLevel)
        {
            return ExecuteInsert(
                connection,
                transaction,
                "INSERT INTO Ingredients (Name, Category, QuantityInStock, UnitPrice, ReorderLevel) VALUES (@Name, @Category, @Quantity, @UnitPrice, @ReorderLevel); SELECT last_insert_rowid();",
                new SqliteParameter("@Name", name),
                new SqliteParameter("@Category", category),
                new SqliteParameter("@Quantity", quantity),
                new SqliteParameter("@UnitPrice", unitPrice),
                new SqliteParameter("@ReorderLevel", reorderLevel));
        }

        private static void InsertRecipe(SqliteConnection connection, SqliteTransaction transaction, int productId, int ingredientId, decimal quantityRequired)
        {
            ExecuteNonQuery(
                connection,
                transaction,
                "INSERT INTO ProductIngredients (ProductId, IngredientId, QuantityRequired) VALUES (@ProductId, @IngredientId, @QuantityRequired);",
                new SqliteParameter("@ProductId", productId),
                new SqliteParameter("@IngredientId", ingredientId),
                new SqliteParameter("@QuantityRequired", quantityRequired));
        }

        public static int ExecuteInsert(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                AddParameters(command, parameters);
                object value = command.ExecuteScalar();
                return Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }
        }

        public static int ExecuteNonQuery(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                AddParameters(command, parameters);
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                AddParameters(command, parameters);
                return command.ExecuteScalar();
            }
        }

        public static int GetScalarInt(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
        {
            object value = ExecuteScalar(connection, transaction, sql, parameters);
            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        private static void AddParameters(SqliteCommand command, IEnumerable<SqliteParameter> parameters)
        {
            foreach (SqliteParameter parameter in parameters)
            {
                command.Parameters.Add(parameter);
            }
        }
    }
}
