using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Thông tin đặt bàn của khách hàng.
/// </summary>
public class Reservation
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string ReservationCode { get; set; } = string.Empty;

    public string? UserId { get; set; }

    public int? DiningTableId { get; set; }

    [Required]
    [MaxLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Email { get; set; }

    public DateOnly ReservationDate { get; set; }

    public TimeOnly ReservationTime { get; set; }

    public int GuestCount { get; set; }

    public TableZone PreferredZone { get; set; } = TableZone.Indoor;

    [MaxLength(500)]
    public string? SpecialRequests { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    [MaxLength(500)]
    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public DiningTable? DiningTable { get; set; }
}
