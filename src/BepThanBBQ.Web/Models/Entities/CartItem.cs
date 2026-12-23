using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Mục giỏ hàng tạm thời (theo UserId hoặc SessionId khách vãng lai).
/// </summary>
public class CartItem
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    [MaxLength(100)]
    public string? SessionId { get; set; }

    public int DishId { get; set; }

    public int Quantity { get; set; } = 1;

    [MaxLength(250)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public Dish Dish { get; set; } = null!;
}
