using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Services.Implementations;

public class ReservationService : IReservationService
{
    private static readonly TimeOnly OpenTime = new(10, 30);
    private static readonly TimeOnly LastBookingTime = new(21, 30);

    private readonly ApplicationDbContext _context;

    public ReservationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation> CreateReservationAsync(CreateReservationRequest request)
    {
        var now = VnTime.Now;
        var today = VnTime.Today;

        if (request.ReservationDate < today)
        {
            throw new InvalidOperationException("Ngày đặt bàn không được nằm trong quá khứ.");
        }

        if (request.ReservationTime < OpenTime || request.ReservationTime > LastBookingTime)
        {
            throw new InvalidOperationException("Nhà hàng nhận đặt bàn trong khung giờ từ 10:30 đến 21:30.");
        }

        if (request.ReservationDate == today)
        {
            var minTodayTime = TimeOnly.FromDateTime(now.AddMinutes(30));
            if (request.ReservationTime < minTodayTime)
            {
                throw new InvalidOperationException("Vui lòng đặt bàn trước giờ đến ít nhất 30 phút.");
            }
        }

        if (request.GuestCount < 1 || request.GuestCount > 30)
        {
            throw new InvalidOperationException("Số lượng khách đặt bàn trực tuyến từ 1 đến 30 khách.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        // Kiểm tra bàn & sức chứa trong khung giờ ±2 tiếng
        var sameDayActive = await _context.Reservations
            .AsNoTracking()
            .Where(r => r.ReservationDate == request.ReservationDate
                        && (r.Status == ReservationStatus.Pending
                            || r.Status == ReservationStatus.Confirmed
                            || r.Status == ReservationStatus.Seated))
            .ToListAsync();

        var overlapping = sameDayActive
            .Where(r => Math.Abs((r.ReservationTime.ToTimeSpan() - request.ReservationTime.ToTimeSpan()).TotalMinutes) < 120)
            .ToList();

        var busyTableIds = overlapping
            .Where(r => r.DiningTableId.HasValue)
            .Select(r => r.DiningTableId!.Value)
            .ToHashSet();

        var activeTables = await _context.DiningTables
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Capacity)
            .ToListAsync();

        var totalCapacity = activeTables.Sum(t => t.Capacity);
        var bookedGuests = overlapping.Sum(r => r.GuestCount);

        if (totalCapacity - bookedGuests < request.GuestCount)
        {
            throw new InvalidOperationException("Khung giờ này hiện đã hết chỗ phù hợp. Vui lòng chọn khung giờ khác hoặc gọi hotline.");
        }

        var matchedTable = activeTables
            .FirstOrDefault(t => t.Zone == request.PreferredZone
                                 && t.Capacity >= request.GuestCount
                                 && !busyTableIds.Contains(t.Id));

        matchedTable ??= activeTables
            .FirstOrDefault(t => t.Capacity >= request.GuestCount && !busyTableIds.Contains(t.Id));

        if (matchedTable is null) throw new InvalidOperationException("Không còn bàn đủ sức chứa trong khung giờ này.");

        var reservationCode = await GenerateReservationCodeAsync(request.ReservationDate);

        var entity = new Reservation
        {
            ReservationCode = reservationCode,
            UserId = request.UserId,
            DiningTableId = matchedTable.Id,
            CustomerName = request.CustomerName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            ReservationDate = request.ReservationDate,
            ReservationTime = request.ReservationTime,
            GuestCount = request.GuestCount,
            PreferredZone = request.PreferredZone,
            SpecialRequests = string.IsNullOrWhiteSpace(request.SpecialRequests) ? null : request.SpecialRequests.Trim(),
            Status = ReservationStatus.Pending,
            CreatedAt = now
        };

        await _context.Reservations.AddAsync(entity);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return entity;
    }

    public async Task<(bool Success, string Message)> CancelCustomerReservationAsync(int reservationId, string userId)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == reservationId && r.UserId == userId);

        if (reservation is null)
        {
            return (false, "Không tìm thấy lịch đặt bàn.");
        }

        if (reservation.Status != ReservationStatus.Pending)
        {
            return (false, "Chỉ có thể hủy lịch đặt bàn đang ở trạng thái Chờ xác nhận.");
        }

        reservation.Status = ReservationStatus.Cancelled;
        reservation.UpdatedAt = VnTime.Now;
        reservation.AdminNote = string.IsNullOrWhiteSpace(reservation.AdminNote)
            ? "Khách hàng chủ động hủy lịch."
            : $"{reservation.AdminNote} | Khách hàng chủ động hủy lịch.";

        await _context.SaveChangesAsync();
        return (true, $"Đã hủy lịch đặt bàn {reservation.ReservationCode} thành công.");
    }

    private async Task<string> GenerateReservationCodeAsync(DateOnly date)
    {
        var prefix = $"BTB-{date:yyyyMMdd}-";
        for (var i = 0; i < 10; i++)
        {
            var suffix = Random.Shared.Next(1000, 9999);
            var candidate = $"{prefix}{suffix}";
            if (!await _context.Reservations.AnyAsync(r => r.ReservationCode == candidate))
            {
                return candidate;
            }
        }

        return $"{prefix}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }
}
