using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Services;
namespace StockFlow.Controllers;
[Authorize(Roles="Admin,Staff")]
public class SalesController(AppDbContext db,SalesService service) : Controller {
    public async Task<IActionResult> Index()=>View(await db.Sales.AsNoTracking().OrderByDescending(s=>s.Id).Take(200).ToListAsync());
    public async Task<IActionResult> Create() { await LoadProducts(); return View(new CheckoutInput{Lines=[new CheckoutLine{Quantity=1}]}); }
    [HttpPost] public async Task<IActionResult> Create(CheckoutInput input) {
        if(ModelState.IsValid) {
            try { var id=await service.CreateAsync(input,User.Identity?.Name??"Unknown"); TempData["Success"]="Sale recorded successfully."; return RedirectToAction(nameof(Invoice),new{id}); }
            catch(SaleRejectedException e) { ModelState.AddModelError("",e.Message); }
            catch(DbUpdateConcurrencyException) { ModelState.AddModelError("","Stock changed during checkout. Review and try again."); }
        }
        db.ChangeTracker.Clear(); if (input.Lines.Count == 0) input.Lines.Add(new CheckoutLine { Quantity = 1 }); await LoadProducts(); return View(input);
    }
    public async Task<IActionResult> Invoice(int id) { var sale=await db.Sales.AsNoTracking().Include(s=>s.Items).SingleOrDefaultAsync(s=>s.Id==id); return sale==null?NotFound():View(sale); }
    private async Task LoadProducts()=>ViewBag.Products=await db.Products.AsNoTracking().Where(p=>p.IsActive && p.Quantity>0).OrderBy(p=>p.Name).ToListAsync();
}
