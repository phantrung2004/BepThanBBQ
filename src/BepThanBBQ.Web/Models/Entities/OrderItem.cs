using System.ComponentModel.DataAnnotations;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Chi tiết từng món trong đơn hàng (lưu snapshot tên và giá tại thời điểm đặt).
/// </summary>
public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int? DishId { get; set; }

    [Required]
    [MaxLength(150)]
    public string DishName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? DishImageUrl { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }

    [MaxLength(250)]
    public string? Note { get; set; }

    public Order Order { get; set; } = null!;
    public Dish? Dish { get; set; }
}
