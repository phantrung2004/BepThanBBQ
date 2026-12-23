using System.Security.Claims;
using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Reservation;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Controllers;

public class ReservationController : Controller
{
    private const string LastReservationSessionKey = "BepThanBBQ.LastReservationCode";

    private readonly ApplicationDbContext _context;
    private readonly IReservationService _reservationService;
    private readonly ISettingService _settingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReservationController(
        ApplicationDbContext context,
        IReservationService reservationService,
        ISettingService settingService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _reservationService = reservationService;
        _settingService = settingService;
        _userManager = userManager;
    }

    [HttpGet("/dat-ban")]
    public async Task<IActionResult> Index()
    {
        var now = VnTime.Now;
        var defaultDate = now.Hour >= 21 ? VnTime.Today.AddDays(1) : VnTime.Today;
        var defaultTime = now.Hour >= 21
            ? new TimeOnly(18, 30)
            : (now.Hour < 18 ? new TimeOnly(18, 30) : new TimeOnly(Math.Min(21, now.Hour + 1), 0));

        var model = new ReservationFormViewModel
        {
            ReservationDate = defaultDate,
            ReservationTime = defaultTime,
            GuestCount = 4,
            PreferredZone = TableZone.Indoor
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is not null)
            {
                model.CustomerName = user.FullName;
                model.PhoneNumber = user.PhoneNumber ?? string.Empty;
                model.Email = user.Email;
            }
        }

        await PopulateContextAsync(model);
        return View(model);
    }

    [HttpPost("/dat-ban")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ReservationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateContextAsync(model);
            return View(model);
        }

        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var created = await _reservationService.CreateReservationAsync(new CreateReservationRequest(
                userId,
                model.CustomerName,
                model.PhoneNumber,
                model.Email,
                model.ReservationDate,
                model.ReservationTime,
                model.GuestCount,
                model.PreferredZone,
                model.SpecialRequests));

            HttpContext.Session.SetString(LastReservationSessionKey, created.ReservationCode);
            TempData["Success"] = $"Đặt bàn thành công! Mã đặt bàn của bạn là {created.ReservationCode}.";
            return RedirectToAction(nameof(Confirmation), new { code = created.ReservationCode });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateContextAsync(model);
            return View(model);
        }
    }

    [HttpGet("/dat-ban/xac-nhan/{code}")]
    public async Task<IActionResult> Confirmation(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return RedirectToAction(nameof(Index));
        }

        var reservation = await _context.Reservations
            .AsNoTracking()
            .Include(r => r.DiningTable)
            .FirstOrDefaultAsync(r => r.ReservationCode == code);

        if (reservation is null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var lastCode = HttpContext.Session.GetString(LastReservationSessionKey);
        var isOwner = !string.IsNullOrEmpty(userId) && reservation.UserId == userId;
        var isSessionBooking = string.Equals(lastCode, reservation.ReservationCode, StringComparison.OrdinalIgnoreCase);

        if (!isOwner && !isSessionBooking && !User.IsInRole(AppRoles.Admin) && !User.IsInRole(AppRoles.Staff))
        {
            return RedirectToAction(nameof(Lookup), new { code = reservation.ReservationCode });
        }

        ViewData["Hotline"] = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686");
        ViewData["Address"] = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh");
        return View(reservation);
    }

    [HttpGet("/dat-ban/tra-cuu")]
    public async Task<IActionResult> Lookup(string? code, string? phoneNumber)
    {
        var model = new ReservationLookupViewModel
        {
            Code = code?.Trim().ToUpperInvariant(),
            PhoneNumber = phoneNumber?.Trim(),
            HasSearched = !string.IsNullOrWhiteSpace(code) || !string.IsNullOrWhiteSpace(phoneNumber)
        };

        if (!string.IsNullOrWhiteSpace(model.Code) && !string.IsNullOrWhiteSpace(model.PhoneNumber))
        {
            model.Result = await _context.Reservations
                .AsNoTracking()
                .Include(r => r.DiningTable)
                .FirstOrDefaultAsync(r => r.ReservationCode == model.Code && r.PhoneNumber == model.PhoneNumber);
        }

        return View(model);
    }

    private async Task PopulateContextAsync(ReservationFormViewModel model)
    {
        model.Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686");
        model.Address = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh");
        model.OpeningHours = await _settingService.GetValueAsync(SettingKeys.OpeningHours, "10:30 - 22:30 hằng ngày");

        var tableCounts = await _context.DiningTables
            .AsNoTracking()
            .Where(t => t.IsActive)
            .GroupBy(t => t.Zone)
            .Select(g => new { Zone = g.Key, Count = g.Count() })
            .ToListAsync();

        model.IndoorTableCount = tableCounts.FirstOrDefault(x => x.Zone == TableZone.Indoor)?.Count ?? 0;
        model.GardenTableCount = tableCounts.FirstOrDefault(x => x.Zone == TableZone.Garden)?.Count ?? 0;
        model.VipTableCount = tableCounts.FirstOrDefault(x => x.Zone == TableZone.VipRoom)?.Count ?? 0;
    }
}
