using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
namespace StockFlow.Services;
public class SaleRejectedException(string message) : Exception(message) { }
public class SalesService(AppDbContext db) {
    public async Task<int> CreateAsync(CheckoutInput input, string actor) {
        if (input.Lines.Count is < 1 or > 50 || input.Lines.Any(l => l.ProductId <= 0 || l.Quantity is < 1 or > 1000000))
            throw new SaleRejectedException("Add 1 to 50 valid sale lines.");
        if (input.Lines.Select(l => l.ProductId).Distinct().Count() != input.Lines.Count)
            throw new SaleRejectedException("Use each product only once.");
        // All writes occur in one transaction; rowversion prevents concurrent overselling.
        await using var tx = await db.Database.BeginTransactionAsync();
        var ids = input.Lines.Select(l => l.ProductId).ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id) && p.IsActive).ToDictionaryAsync(p => p.Id);
        var sale = new Sale { Customer=string.IsNullOrWhiteSpace(input.Customer) ? "Walk-in customer" : input.Customer.Trim(), Cashier=actor };
        foreach (var line in input.Lines.OrderBy(l => l.ProductId)) {
            if (!products.TryGetValue(line.ProductId, out var p)) throw new SaleRejectedException("A selected product is unavailable.");
            if (line.Quantity > p.Quantity) throw new SaleRejectedException($"Insufficient stock for {p.Name}. Available: {p.Quantity}.");
            p.Quantity -= line.Quantity;
            sale.Items.Add(new SaleItem { ProductId=p.Id, ProductName=p.Name, Quantity=line.Quantity, UnitPrice=p.SalePrice, UnitCost=p.CostPrice });
        }
        sale.Total = sale.Items.Sum(i => i.LineTotal);
        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        foreach (var line in input.Lines) db.StockMovements.Add(new StockMovement { ProductId=line.ProductId, Change=-line.Quantity, Balance=products[line.ProductId].Quantity, Reason=$"Sale INV-{sale.Id:D6}", Actor=actor });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return sale.Id;
    }
}
