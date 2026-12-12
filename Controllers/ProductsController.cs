using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
namespace StockFlow.Controllers;
[Authorize(Roles="Admin,Staff")]
public class ProductsController(AppDbContext db) : Controller {
    public async Task<IActionResult> Index(string? q, bool low=false, bool archived=false) {
        ViewBag.Query=q; ViewBag.Low=low; ViewBag.Archived=archived;
        var items=db.Products.AsNoTracking().Where(p=>p.IsActive != archived);
        if (!string.IsNullOrWhiteSpace(q)) items=items.Where(p=>p.Name.Contains(q) || p.Sku.Contains(q) || p.Category.Contains(q));
        if (low) items=items.Where(p=>p.Quantity<=p.ReorderLevel);
        return View(await items.OrderBy(p=>p.Name).ToListAsync());
    }
    [Authorize(Roles="Admin")] public IActionResult Create()=>View("Form",new ProductInput());
    [HttpPost, Authorize(Roles="Admin")] public async Task<IActionResult> Create(ProductInput input) {
        if (!string.IsNullOrWhiteSpace(input.Sku) && await db.Products.AnyAsync(p=>p.Sku==input.Sku.Trim().ToUpperInvariant())) ModelState.AddModelError(nameof(input.Sku),"SKU already exists.");
        if (!ModelState.IsValid) return View("Form",input);
        var p=new Product { Quantity=input.OpeningStock }; Apply(p,input); db.Products.Add(p);
        if (p.Quantity>0) db.StockMovements.Add(new StockMovement { Product=p, Change=p.Quantity, Balance=p.Quantity, Reason="Opening stock", Actor=Actor });
        try { await db.SaveChangesAsync(); } catch (DbUpdateException) { ModelState.AddModelError("","Could not save product. Check the SKU and try again."); return View("Form",input); }
        TempData["Success"]="Product created."; return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles="Admin")] public async Task<IActionResult> Edit(int id) {
        var p=await db.Products.FindAsync(id); if(p==null) return NotFound();
        return View("Form",new ProductInput { Id=p.Id,Sku=p.Sku,Name=p.Name,Category=p.Category,CostPrice=p.CostPrice,SalePrice=p.SalePrice,ReorderLevel=p.ReorderLevel,Version=Convert.ToBase64String(p.RowVersion) });
    }
    [HttpPost, Authorize(Roles="Admin")] public async Task<IActionResult> Edit(int id, ProductInput input) {
        if (id!=input.Id) return BadRequest(); var p=await db.Products.FindAsync(id); if(p==null) return NotFound();
        if (!string.IsNullOrWhiteSpace(input.Sku) && await db.Products.AnyAsync(x=>x.Id!=id && x.Sku==input.Sku.Trim().ToUpperInvariant())) ModelState.AddModelError(nameof(input.Sku),"SKU already exists.");
        if (!ModelState.IsValid) return View("Form",input);
        try { db.Entry(p).Property(x=>x.RowVersion).OriginalValue=Convert.FromBase64String(input.Version ?? ""); }
        catch(FormatException) { return BadRequest(); }
        Apply(p,input);
        try { await db.SaveChangesAsync(); } catch(DbUpdateConcurrencyException) { TempData["Error"]="Product changed. Review the latest values and try again."; return RedirectToAction(nameof(Edit),new{id}); } catch(DbUpdateException) { ModelState.AddModelError("","Could not save product. Check the SKU and try again."); return View("Form",input); }
        TempData["Success"]="Product updated."; return RedirectToAction(nameof(Index));
    }
    [HttpPost, Authorize(Roles="Admin")] public async Task<IActionResult> Toggle(int id) {
        var p=await db.Products.FindAsync(id); if(p==null) return NotFound(); p.IsActive=!p.IsActive;
        try { await db.SaveChangesAsync(); TempData["Success"]=p.IsActive?"Product restored.":"Product archived."; } catch(DbUpdateConcurrencyException) { TempData["Error"]="Product changed; try again."; }
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles="Admin")] public async Task<IActionResult> Adjust(int id) {
        var p=await db.Products.FindAsync(id); if(p==null || !p.IsActive) return NotFound(); ViewBag.Product=p; return View(new AdjustmentInput{ProductId=id});
    }
    [HttpPost, Authorize(Roles="Admin")] public async Task<IActionResult> Adjust(AdjustmentInput input) {
        var p=await db.Products.FindAsync(input.ProductId); if(p==null || !p.IsActive) return NotFound(); ViewBag.Product=p;
        if(input.Change==0 || ((long)p.Quantity + input.Change) is <0 or >1000000) ModelState.AddModelError(nameof(input.Change),"Change must be nonzero and resulting stock must be 0–1,000,000.");
        if(!ModelState.IsValid) return View(input);
        p.Quantity+=input.Change; db.StockMovements.Add(new StockMovement{ProductId=p.Id,Change=input.Change,Balance=p.Quantity,Reason=input.Reason.Trim(),Actor=Actor});
        try { await db.SaveChangesAsync(); } catch(DbUpdateConcurrencyException) { TempData["Error"]="Stock changed; review and retry."; return RedirectToAction(nameof(Adjust),new{id=p.Id}); }
        TempData["Success"]="Stock adjusted."; return RedirectToAction(nameof(History),new{id=p.Id});
    }
    public async Task<IActionResult> History(int id) { var p=await db.Products.FindAsync(id); if(p==null) return NotFound(); ViewBag.Product=p; return View(await db.StockMovements.AsNoTracking().Where(m=>m.ProductId==id).OrderByDescending(m=>m.Id).ToListAsync()); }
    private string Actor=>User.Identity?.Name ?? "Unknown";
    private static void Apply(Product p,ProductInput i) { p.Sku=i.Sku.Trim().ToUpperInvariant(); p.Name=i.Name.Trim(); p.Category=i.Category.Trim(); p.CostPrice=decimal.Round(i.CostPrice,2); p.SalePrice=decimal.Round(i.SalePrice,2); p.ReorderLevel=i.ReorderLevel; }
}
