using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class CustomersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var customerRoleId = await _context.Roles
            .Where(r => r.Name == AppRoles.Customer)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var customerIds = customerRoleId is not null
            ? await _context.UserRoles.Where(ur => ur.RoleId == customerRoleId).Select(ur => ur.UserId).ToListAsync()
            : new List<string>();

        var query = _context.Users
            .AsNoTracking()
            .Where(u => customerIds.Contains(u.Id));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) || (u.Email != null && u.Email.Contains(term)) || (u.PhoneNumber != null && u.PhoneNumber.Contains(term)));
        }

        var rows = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new CustomerRowVm
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                PhoneNumber = u.PhoneNumber,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                OrderCount = u.Orders.Count(),
                TotalSpent = u.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => (decimal?)o.TotalAmount) ?? 0m,
                ReservationCount = u.Reservations.Count()
            })
            .ToListAsync();

        ViewBag.Search = search;
        return View(rows);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();

        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();

        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == id)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var reservations = await _context.Reservations
            .AsNoTracking()
            .Include(r => r.DiningTable)
            .Where(r => r.UserId == id)
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync();

        var model = new CustomerDetailVm
        {
            Customer = user,
            Orders = orders,
            Reservations = reservations,
            TotalSpent = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.IsActive = !user.IsActive;
        user.LockoutEnabled = true;
        user.LockoutEnd = user.IsActive ? null : DateTimeOffset.UtcNow.AddYears(100);

        await _userManager.UpdateAsync(user);
        TempData["Success"] = $"Đã {(user.IsActive ? "mở khóa" : "khóa")} tài khoản khách hàng {user.FullName}.";
        return RedirectToAction(nameof(Index));
    }
}
