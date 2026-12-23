using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Services.Interfaces;

public record CreateReservationRequest(
    string? UserId,
    string CustomerName,
    string PhoneNumber,
    string? Email,
    DateOnly ReservationDate,
    TimeOnly ReservationTime,
    int GuestCount,
    TableZone PreferredZone,
    string? SpecialRequests);

/// <summary>
/// Quản lý đặt bàn, kiểm tra sức chứa bàn trống và hủy lịch đặt bàn.
/// </summary>
public interface IReservationService
{
    Task<Reservation> CreateReservationAsync(CreateReservationRequest request);
    Task<(bool Success, string Message)> CancelCustomerReservationAsync(int reservationId, string userId);
}
