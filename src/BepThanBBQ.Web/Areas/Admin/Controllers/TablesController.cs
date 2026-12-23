using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class TablesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.DiningTables.AsNoTracking().OrderBy(t => t.TableCode).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue) return View(new DiningTable { Capacity = 4 });
        var table = await db.DiningTables.FindAsync(id.Value);
        if (table == null) return NotFound();
        return View(table);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([Bind("Id,TableCode,TableName,Zone,Capacity,IsActive,Notes")] DiningTable input)
    {
        input.TableCode = input.TableCode?.Trim() ?? "";
        input.TableName = input.TableName?.Trim() ?? "";
        if (input.Capacity < 1 || input.Capacity > 100) ModelState.AddModelError(nameof(input.Capacity), "Sức chứa từ 1 đến 100 khách.");
        if (!Enum.IsDefined(input.Zone)) ModelState.AddModelError(nameof(input.Zone), "Khu vực không hợp lệ.");
        if (string.IsNullOrWhiteSpace(input.TableName) || string.IsNullOrWhiteSpace(input.TableCode)) ModelState.AddModelError("", "Nhập mã và tên bàn.");
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (await db.DiningTables.AnyAsync(t => t.TableCode == input.TableCode && t.Id != input.Id)) ModelState.AddModelError(nameof(input.TableCode), "Mã bàn đã tồn tại.");
        if (input.Id != 0 && await db.Reservations.AnyAsync(r => r.DiningTableId == input.Id && (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Seated) && (!input.IsActive || r.GuestCount > input.Capacity))) ModelState.AddModelError("", "Bàn còn lịch đặt đang hoạt động; không thể ngừng sử dụng hoặc giảm sức chứa dưới số khách.");
        if (!ModelState.IsValid) return View(input);
        var table = input.Id == 0 ? new DiningTable() : await db.DiningTables.FindAsync(input.Id);
        if (table == null) return NotFound();
        table.TableCode = input.TableCode;
        table.TableName = input.TableName;
        table.Zone = input.Zone;
        table.Capacity = input.Capacity;
        table.IsActive = input.IsActive;
        table.Notes = input.Notes;
        if (input.Id == 0) db.DiningTables.Add(table);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Đã lưu thông tin bàn ăn.";
        return RedirectToAction(nameof(Index));
    }
}
