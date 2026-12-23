using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Tin nhắn liên hệ từ khách hàng qua trang Liên hệ.
/// </summary>
public class ContactMessage
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    [MaxLength(1000)]
    public string? AdminReplyNote { get; set; }

    public DateTime CreatedAt { get; set; } = VnTime.Now;
}
