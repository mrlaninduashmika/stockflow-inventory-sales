using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Data;
using StockFlow.Models;
using StockFlow.Services;
namespace StockFlow.Controllers;
[Authorize(Roles="Admin")]
public class ReportsController(AppDbContext db):Controller {
    public async Task<IActionResult> Index(DateOnly? from,DateOnly? to) { var dates=Dates(from,to); if(dates==null) return BadRequest("Choose a valid date range of up to 366 days."); return View(await Build(dates.Value.Item1,dates.Value.Item2)); }
    public async Task<IActionResult> Csv(DateOnly? from,DateOnly? to) {
        var dates=Dates(from,to); if(dates==null) return BadRequest("Invalid date range."); var report=await Build(dates.Value.Item1,dates.Value.Item2);
        var csv=new StringBuilder("Invoice,Date (Sri Lanka),Customer,Revenue LKR,Gross profit LKR\r\n");
        foreach(var s in report.Sales) csv.AppendLine($"INV-{s.Id:D6},{Cell(BusinessClock.Display(s.CreatedUtc))},{Cell(s.Customer)},{Num(s.Total)},{Num(Profit(s))}");
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),"text/csv",$"sales-{report.From:yyyyMMdd}-{report.To:yyyyMMdd}.csv");
    }
    private static (DateOnly,DateOnly)? Dates(DateOnly? from,DateOnly? to) { var t=to??BusinessClock.Today; var f=from??BusinessClock.Today.AddDays(-29); return f.Year<2000 || t.Year>9998 || t<f || t.DayNumber-f.DayNumber>365?null:(f,t); }
    private async Task<ReportVm> Build(DateOnly f,DateOnly t) { var start=BusinessClock.UtcStart(f); var end=BusinessClock.UtcStart(t.AddDays(1)); var sales=await db.Sales.AsNoTracking().Include(s=>s.Items).Where(s=>s.CreatedUtc>=start && s.CreatedUtc<end).OrderByDescending(s=>s.Id).ToListAsync(); return new(f,t,sales,sales.Sum(s=>s.Total),sales.Sum(Profit)); }
    private static decimal Profit(Sale s)=>s.Items.Sum(i=>(i.UnitPrice-i.UnitCost)*i.Quantity);
    private static string Num(decimal n)=>n.ToString("0.00",CultureInfo.InvariantCulture);
    private static string Cell(string s) { if(s.TrimStart().StartsWith('=') || s.TrimStart().StartsWith('+') || s.TrimStart().StartsWith('-') || s.TrimStart().StartsWith('@') || s.StartsWith('\t') || s.StartsWith('\r') || s.StartsWith('\n')) s="'"+s; return "\""+s.Replace("\"","\"\"")+"\""; }
}
