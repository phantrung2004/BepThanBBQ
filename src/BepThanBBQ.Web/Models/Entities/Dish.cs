using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Món ăn / combo nướng than hoa trong thực đơn.
/// </summary>
public class Dish
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? ShortDescription { get; set; }

    [MaxLength(4000)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    [MaxLength(100)]
    public string? ServingSize { get; set; }

    [Range(0, 3)]
    public int SpiceLevel { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsBestSeller { get; set; }

    public bool IsNew { get; set; }

    public bool IsAvailable { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<DishImage> DishImages { get; set; } = new List<DishImage>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
