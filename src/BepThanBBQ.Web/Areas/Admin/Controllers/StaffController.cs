using System.Security.Claims;
using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin")]
public class StaffController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StaffController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var staffRoles = await _context.Roles
            .Where(r => r.Name == AppRoles.Admin || r.Name == AppRoles.Staff)
            .ToDictionaryAsync(r => r.Id, r => r.Name!);

        var roleIds = staffRoles.Keys.ToList();
        var userRoles = await _context.UserRoles
            .Where(ur => roleIds.Contains(ur.RoleId))
            .ToListAsync();

        var userIds = userRoles.Select(ur => ur.UserId).Distinct().ToList();
        var users = await _context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        var rows = users.Select(u =>
        {
            var rId = userRoles.FirstOrDefault(ur => ur.UserId == u.Id)?.RoleId;
            var roleName = rId is not null && staffRoles.TryGetValue(rId, out var rn) ? rn : AppRoles.Staff;
            return new StaffRowVm
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                PhoneNumber = u.PhoneNumber,
                StaffTitle = u.StaffTitle,
                Role = roleName,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            };
        }).ToList();

        return View(rows);
    }

    [HttpGet]
    public IActionResult Create() => View(new StaffCreateVm { Role = AppRoles.Staff });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StaffCreateVm model)
    {
        if (model.Role != AppRoles.Admin && model.Role != AppRoles.Staff)
        {
            ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ.");
        }

        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Email này đã tồn tại trong hệ thống.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            StaffTitle = model.StaffTitle?.Trim(),
            IsActive = true,
            CreatedAt = VnTime.Now
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var err in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);
        TempData["Success"] = $"Đã tạo tài khoản nhân sự '{user.FullName}' ({model.Role}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.Contains(AppRoles.Admin) ? AppRoles.Admin : AppRoles.Staff;

        return View(new StaffEditVm
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            StaffTitle = user.StaffTitle,
            Role = role,
            IsActive = user.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StaffEditVm model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user is null) return NotFound();

        model.Email = user.Email ?? string.Empty;
        if (model.Role != AppRoles.Admin && model.Role != AppRoles.Staff)
        {
            ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ.");
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (user.Id == currentUserId && (!model.IsActive || model.Role != AppRoles.Admin))
        {
            ModelState.AddModelError(string.Empty, "Không thể tự khóa hoặc tự hạ quyền Admin của chính bạn.");
        }

        if (!ModelState.IsValid) return View(model);

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber.Trim();
        user.StaffTitle = model.StaffTitle?.Trim();
        user.IsActive = model.IsActive;
        user.LockoutEnd = model.IsActive ? null : DateTimeOffset.UtcNow.AddYears(100);

        var updateRes = await _userManager.UpdateAsync(user);
        if (!updateRes.Succeeded)
        {
            foreach (var err in updateRes.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (!currentRoles.Contains(model.Role))
        {
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, model.Role);
        }

        if (!string.IsNullOrWhiteSpace(model.NewPassword))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var pwRes = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
            if (!pwRes.Succeeded)
            {
                foreach (var err in pwRes.Errors) ModelState.AddModelError(string.Empty, err.Description);
                return View(model);
            }
        }

        TempData["Success"] = $"Đã cập nhật nhân sự '{user.FullName}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == currentUserId)
        {
            TempData["Error"] = "Không thể tự vô hiệu hóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.IsActive = !user.IsActive;
        user.LockoutEnabled = true;
        user.LockoutEnd = user.IsActive ? null : DateTimeOffset.UtcNow.AddYears(100);
        await _userManager.UpdateAsync(user);

        TempData["Success"] = $"Đã {(user.IsActive ? "kích hoạt" : "tạm khóa")} tài khoản '{user.FullName}'.";
        return RedirectToAction(nameof(Index));
    }
}
