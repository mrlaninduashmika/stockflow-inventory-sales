using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Models;
namespace StockFlow.Controllers;
[Authorize(Roles="Admin")]
public class UsersController(UserManager<IdentityUser> users):Controller {
    public async Task<IActionResult> Index()=>View(await users.GetUsersInRoleAsync("Staff"));
    public IActionResult Create()=>View(new StaffInput());
    [HttpPost] public async Task<IActionResult> Create(StaffInput input) {
        if(!ModelState.IsValid) return View(input);
        var user=new IdentityUser{UserName=input.Email.Trim(),Email=input.Email.Trim(),EmailConfirmed=true};
        var result=await users.CreateAsync(user,input.Password);
        if(result.Succeeded) { result=await users.AddToRoleAsync(user,"Staff"); if(result.Succeeded) { TempData["Success"]="Staff account created."; return RedirectToAction(nameof(Index)); } await users.DeleteAsync(user); }
        foreach(var e in result.Errors) ModelState.AddModelError("",e.Description); return View(input);
    }
}
