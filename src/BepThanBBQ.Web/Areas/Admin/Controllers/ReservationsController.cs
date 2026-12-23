using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(DateOnly? date, ReservationStatus? status, TableZone? zone, string? search)
    {
        var query = _context.Reservations
            .AsNoTracking()
            .Include(r => r.DiningTable)
            .AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(r => r.ReservationDate == date.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (zone.HasValue)
        {
            query = query.Where(r => r.PreferredZone == zone.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => r.ReservationCode.Contains(term) || r.CustomerName.Contains(term) || r.PhoneNumber.Contains(term));
        }

        var list = await query
            .OrderByDescending(r => r.ReservationDate)
            .ThenBy(r => r.ReservationTime)
            .ToListAsync();

        var model = new ReservationListAdminVm
        {
            Reservations = list,
            Date = date,
            Status = status,
            Zone = zone,
            Search = search
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var reservation = await _context.Reservations
            .AsNoTracking()
            .Include(r => r.DiningTable)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation is null) return NotFound();

        ViewBag.Tables = await _context.DiningTables
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Zone)
            .ThenBy(t => t.TableCode)
            .ToListAsync();

        return View(reservation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ReservationUpdateVm model)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var reservation = await _context.Reservations.FindAsync(model.Id);
        if (reservation is null) return NotFound();

        if (!ModelState.IsValid || !Enum.IsDefined(model.Status)) return BadRequest();
        if (model.Status is ReservationStatus.Pending or ReservationStatus.Confirmed or ReservationStatus.Seated)
        {
            var table = model.DiningTableId.HasValue ? await _context.DiningTables.FindAsync(model.DiningTableId.Value) : null;
            var conflicts = await _context.Reservations.AsNoTracking().Where(r => r.Id != reservation.Id && r.ReservationDate == reservation.ReservationDate && r.DiningTableId == model.DiningTableId && (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Seated)).ToListAsync();
            if (table == null || !table.IsActive || table.Capacity < reservation.GuestCount || conflicts.Any(r => Math.Abs((r.ReservationTime.ToTimeSpan() - reservation.ReservationTime.ToTimeSpan()).TotalMinutes) < 120))
            {
                TempData["Error"] = "Bàn không phù hợp hoặc đã được đặt trong khung giờ này.";
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
        }
        reservation.DiningTableId = model.DiningTableId;
        reservation.Status = model.Status;
        reservation.AdminNote = model.AdminNote?.Trim();
        reservation.UpdatedAt = VnTime.Now;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = $"Đã cập nhật lịch đặt bàn {reservation.ReservationCode}.";
        return RedirectToAction(nameof(Details), new { id = reservation.Id });
    }
}
