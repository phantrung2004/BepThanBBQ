using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Cài đặt hệ thống nhà hàng (lưu dạng key-value theo nhóm).
/// </summary>
public class SystemSetting
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Value { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Group { get; set; } = "General";

    [Required]
    [MaxLength(150)]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; } = VnTime.Now;
}
