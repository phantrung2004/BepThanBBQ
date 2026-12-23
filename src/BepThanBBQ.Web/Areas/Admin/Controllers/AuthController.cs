using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AuthController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;

    public AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true && (User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Staff)))
            return RedirectToAdmin(returnUrl);
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _users.FindByEmailAsync(model.Email.Trim());
        if (user is null || !user.IsActive ||
            !(await _users.IsInRoleAsync(user, AppRoles.Admin) || await _users.IsInRoleAsync(user, AppRoles.Staff)))
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng, hoặc tài khoản không có quyền quản trị.");
            return View(model);
        }
        var result = await _signIn.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.IsLockedOut ? "Tài khoản đang bị khóa. Vui lòng thử lại sau." : "Không thể đăng nhập. Hãy kiểm tra email và mật khẩu.");
            return View(model);
        }
        if (await _users.GetTwoFactorEnabledAsync(user))
        {
            ModelState.AddModelError(string.Empty, "Tài khoản yêu cầu xác thực hai bước. Vui lòng liên hệ quản trị hệ thống.");
            return View(model);
        }
        var principal = await _signIn.CreateUserPrincipalAsync(user);
        await HttpContext.SignInAsync(AppAuthentication.AdminCookie, principal,
            new AuthenticationProperties { IsPersistent = model.RememberMe });
        return RedirectToAdmin(model.ReturnUrl);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(AuthenticationSchemes = AppAuthentication.AdminCookie, Roles = AppRoles.AdminOrStaff)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AppAuthentication.AdminCookie);
        return RedirectToAction(nameof(Login), "Auth", new { area = "Admin" });
    }

    [AllowAnonymous, HttpGet]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToAdmin(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) &&
            (returnUrl.Equals("/Admin", StringComparison.OrdinalIgnoreCase) || returnUrl.StartsWith("/Admin/", StringComparison.OrdinalIgnoreCase)))
            return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }
}
