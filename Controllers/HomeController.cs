using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Services;
namespace StockFlow.Controllers;
[Authorize(Roles="Admin,Staff")]
public class HomeController(AppDbContext db) : Controller {
    public async Task<IActionResult> Index() {
        var today=BusinessClock.Today; var start=BusinessClock.UtcStart(today); var end=start.AddDays(1);
        var products=await db.Products.AsNoTracking().Where(p=>p.IsActive).ToListAsync();
        var week=await db.Sales.AsNoTracking().Where(s=>s.CreatedUtc>=start.AddDays(-6) && s.CreatedUtc<end).ToListAsync();
        var trend=Enumerable.Range(0,7).Select(i=> { var d=start.AddDays(i-6); return new DailySales(today.AddDays(i-6).ToString("ddd"), week.Where(s=>s.CreatedUtc>=d && s.CreatedUtc<d.AddDays(1)).Sum(s=>s.Total)); }).ToList();
        return View(new DashboardVm(products.Count,products.Count(p=>p.Quantity<=p.ReorderLevel),week.Where(s=>s.CreatedUtc>=start).Sum(s=>s.Total),products.Sum(p=>p.CostPrice*p.Quantity),products.Where(p=>p.Quantity<=p.ReorderLevel).OrderBy(p=>p.Quantity).Take(6).ToList(),await db.Sales.AsNoTracking().OrderByDescending(s=>s.Id).Take(6).ToListAsync(),trend));
    }
    [AllowAnonymous] public IActionResult Error() => View();
}
