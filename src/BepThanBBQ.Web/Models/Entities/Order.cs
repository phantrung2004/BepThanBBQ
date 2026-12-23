using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Đơn đặt món (giao tận nơi hoặc đến nhà hàng lấy).
/// </summary>
public class Order
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string OrderCode { get; set; } = string.Empty;

    public string? UserId { get; set; }

    public int? PromotionId { get; set; }

    [MaxLength(40)]
    public string? PromotionCode { get; set; }

    [Required]
    [MaxLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Email { get; set; }

    public OrderType OrderType { get; set; } = OrderType.Delivery;

    [MaxLength(350)]
    public string? DeliveryAddress { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public decimal SubTotal { get; set; }

    public decimal ShippingFee { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

    [MaxLength(6)]
    public string? QrBankId { get; set; }
    [MaxLength(25)]
    public string? QrAccountNumber { get; set; }
    [MaxLength(150)]
    public string? QrAccountHolder { get; set; }
    [MaxLength(80)]
    public string? SePayTransactionId { get; set; }
    public DateTime? SePayPaidAt { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [MaxLength(500)]
    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; } = VnTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public Promotion? Promotion { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
