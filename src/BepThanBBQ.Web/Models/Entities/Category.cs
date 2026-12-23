using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Danh mục món ăn / đồ uống của nhà hàng.
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
