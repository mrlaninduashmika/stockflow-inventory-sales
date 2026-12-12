using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace StockFlow.Models;
public class Product {
    public int Id { get; set; }
    [MaxLength(40)] public string Sku { get; set; } = "";
    [MaxLength(120)] public string Name { get; set; } = "";
    [MaxLength(80)] public string Category { get; set; } = "";
    [Precision(18,2)] public decimal CostPrice { get; set; }
    [Precision(18,2)] public decimal SalePrice { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsActive { get; set; } = true;
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
public class Sale {
    public int Id { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(120)] public string Customer { get; set; } = "Walk-in customer";
    [MaxLength(256)] public string Cashier { get; set; } = "";
    [Precision(18,2)] public decimal Total { get; set; }
    public List<SaleItem> Items { get; set; } = [];
}
public class SaleItem {
    public int Id { get; set; }
    public int SaleId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    [MaxLength(120)] public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    [Precision(18,2)] public decimal UnitPrice { get; set; }
    [Precision(18,2)] public decimal UnitCost { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}
public class StockMovement {
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Change { get; set; }
    public int Balance { get; set; }
    [MaxLength(200)] public string Reason { get; set; } = "";
    [MaxLength(256)] public string Actor { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
