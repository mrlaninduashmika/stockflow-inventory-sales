using System.ComponentModel.DataAnnotations;
namespace StockFlow.Models;
public class LoginInput {
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
}
public class StaffInput {
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength=10)] public string Password { get; set; } = "";
}
public class ProductInput {
    public int Id { get; set; }
    [Required, StringLength(40)] public string Sku { get; set; } = "";
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(80)] public string Category { get; set; } = "";
    [Range(typeof(decimal), "0", "10000000")] public decimal CostPrice { get; set; }
    [Range(typeof(decimal), "0.01", "10000000")] public decimal SalePrice { get; set; }
    [Range(0, 1000000)] public int ReorderLevel { get; set; }
    [Range(0, 1000000)] public int OpeningStock { get; set; }
    public string? Version { get; set; }
}
public class AdjustmentInput {
    public int ProductId { get; set; }
    [Range(-1000000, 1000000)] public int Change { get; set; }
    [Required, StringLength(180)] public string Reason { get; set; } = "";
}
public class CheckoutInput {
    [StringLength(120)] public string? Customer { get; set; }
    public List<CheckoutLine> Lines { get; set; } = [];
}
public class CheckoutLine {
    [Range(1, int.MaxValue)] public int ProductId { get; set; }
    [Range(1, 1000000)] public int Quantity { get; set; }
}
public record DashboardVm(int Products, int LowStock, decimal TodaySales, decimal StockValue, List<Product> Alerts, List<Sale> Recent, List<DailySales> Trend);
public record DailySales(string Label, decimal Total);
public record ReportVm(DateOnly From, DateOnly To, List<Sale> Sales, decimal Revenue, decimal GrossProfit);
