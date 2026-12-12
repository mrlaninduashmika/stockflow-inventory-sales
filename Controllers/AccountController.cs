using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Models;
namespace StockFlow.Controllers;
public class AccountController(SignInManager<IdentityUser> signIn) : Controller {
    [AllowAnonymous] public IActionResult Login(string? returnUrl) { ViewBag.ReturnUrl=returnUrl; return User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Home") : View(new LoginInput()); }
    [HttpPost, AllowAnonymous] public async Task<IActionResult> Login(LoginInput input, string? returnUrl) {
        ViewBag.ReturnUrl=returnUrl;
        if (!ModelState.IsValid) return View(input);
        var result=await signIn.PasswordSignInAsync(input.Email.Trim(), input.Password, false, true);
        if (result.Succeeded) return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
        ModelState.AddModelError("", "Invalid credentials or account temporarily locked."); return View(input);
    }
    [Authorize, HttpPost] public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction(nameof(Login)); }
    [AllowAnonymous] public IActionResult Denied() => View();
}
