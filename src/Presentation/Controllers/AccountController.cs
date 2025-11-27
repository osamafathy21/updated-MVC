using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure.Identity;
using WebApplication1.Viewmodels;

namespace WebApplication1.Presentation.Controllers
{
 [AllowAnonymous]
 public class AccountController : Controller
 {
 private readonly SignInManager<ApplicationUser> _signInManager;
 private readonly UserManager<ApplicationUser> _userManager;

 public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
 {
 _signInManager = signInManager;
 _userManager = userManager;
 }

 // GET: /Account/Login
 [HttpGet]
 public IActionResult Login(string? returnUrl = null)
 {
 ViewData["ReturnUrl"] = returnUrl;
 return View(new LoginViewModel { });
 }

 // POST: /Account/Login
 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
 {
 ViewData["ReturnUrl"] = returnUrl;
 if (!ModelState.IsValid)
 return View(model);

 var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
 if (result.Succeeded)
 {
 if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
 return Redirect(returnUrl);
 return RedirectToAction("Index", "Home");
 }

 ModelState.AddModelError(string.Empty, "Invalid login attempt.");
 return View(model);
 }

 // GET: /Account/Register
 [HttpGet]
 public IActionResult Register()
 {
 return View(new RegisterViewModel());
 }

 // POST: /Account/Register
 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Register(RegisterViewModel model)
 {
 if (!ModelState.IsValid) return View(model);

 // Split FullName into first and last
 var names = (model.FullName ?? string.Empty).Trim().Split(' ',2);
 var first = names.Length >0 ? names[0] : string.Empty;
 var last = names.Length >1 ? names[1] : string.Empty;

 var user = new ApplicationUser
 {
 UserName = model.Email,
 Email = model.Email,
 FirstName = first,
 LastName = last,
 EmailConfirmed = true
 };

 var result = await _userManager.CreateAsync(user, model.Password);
 if (result.Succeeded)
 {
 // assign role if provided
 if (!string.IsNullOrEmpty(model.Role))
 {
 await _userManager.AddToRoleAsync(user, model.Role);
 }

 // Redirect to login page so user can authenticate
 return RedirectToAction("Login", "Account");
 }

 foreach (var e in result.Errors)
 ModelState.AddModelError(string.Empty, e.Description);

 return View(model);
 }

 // POST: /Account/Logout
 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Logout()
 {
 await _signInManager.SignOutAsync();
 return RedirectToAction("Login", "Account");
 }

 public IActionResult AccessDenied()
 {
 return View();
 }
 }
}
