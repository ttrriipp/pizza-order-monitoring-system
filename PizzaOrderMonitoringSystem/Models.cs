using System;
using System.Collections.Generic;

namespace PizzaOrderMonitoringSystem
{
    public sealed class UserRecord
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
    }

    public sealed class ProductRecord
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class IngredientRecord
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal QuantityInStock { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ReorderLevel { get; set; }
        public bool IsLowStock
        {
            get { return QuantityInStock <= ReorderLevel; }
        }
    }

    public sealed class IngredientInput
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal QuantityInStock { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ReorderLevel { get; set; }
    }

    public sealed class OrderItemInput
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }
    }

    public sealed class SalesOrderRecord
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string OrderType { get; set; }
        public string Items { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }

    public sealed class ProductSalesPoint
    {
        public string ProductName { get; set; }
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public sealed class DashboardSnapshot
    {
        public List<ProductSalesPoint> TopProducts { get; set; }
        public List<IngredientRecord> LowStockItems { get; set; }
        public decimal TotalRevenue { get; set; }
        public int CompletedOrders { get; set; }
    }

    public sealed class SalesSummary
    {
        public List<SalesOrderRecord> Orders { get; set; }
        public List<ProductSalesPoint> ProductSales { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; }
    }

    public sealed class OrderResult
    {
        public int OrderId { get; set; }
        public List<IngredientRecord> LowStockItems { get; set; }
    }
}
