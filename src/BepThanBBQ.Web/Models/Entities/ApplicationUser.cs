using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;
using Microsoft.AspNetCore.Identity;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Người dùng hệ thống (Khách hàng, Nhân viên, Quản trị viên).
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(300)]
    public string? AvatarUrl { get; set; }

    [MaxLength(100)]
    public string? StaffTitle { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
