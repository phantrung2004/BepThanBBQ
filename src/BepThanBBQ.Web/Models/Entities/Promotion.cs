using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Chương trình khuyến mãi và mã giảm giá.
/// </summary>
public class Promotion
{
    public int Id { get; set; }

    [Required]
    [MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? BannerImageUrl { get; set; }

    public DiscountType DiscountType { get; set; } = DiscountType.Percentage;

    public decimal DiscountValue { get; set; }

    public decimal? MaxDiscountAmount { get; set; }

    public decimal MinOrderAmount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int? UsageLimit { get; set; }

    public int UsedCount { get; set; }

    public bool IsPublic { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
