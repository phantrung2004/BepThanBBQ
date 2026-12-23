using System.ComponentModel.DataAnnotations;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Bộ sưu tập ảnh phụ cho trang chi tiết món ăn.
/// </summary>
public class DishImage
{
    public int Id { get; set; }

    public int DishId { get; set; }

    [Required]
    [MaxLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? AltText { get; set; }

    public int DisplayOrder { get; set; }

    public Dish Dish { get; set; } = null!;
}
