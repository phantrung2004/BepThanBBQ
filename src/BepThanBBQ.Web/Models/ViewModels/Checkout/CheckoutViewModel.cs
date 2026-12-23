using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.ViewModels.Checkout;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
    [MaxLength(120)]
    [Display(Name = "Họ và tên người nhận")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [MaxLength(20)]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [MaxLength(150)]
    [Display(Name = "Email nhận hóa đơn (tùy chọn)")]
    public string? Email { get; set; }

    [Display(Name = "Hình thức nhận món")]
    public OrderType OrderType { get; set; } = OrderType.Delivery;

    [MaxLength(350, ErrorMessage = "Địa chỉ tối đa 350 ký tự.")]
    [Display(Name = "Địa chỉ giao hàng")]
    public string? DeliveryAddress { get; set; }

    [MaxLength(500)]
    [Display(Name = "Ghi chú đơn hàng")]
    public string? Note { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

    [MaxLength(40)]
    [Display(Name = "Mã khuyến mãi")]
    public string? VoucherCode { get; set; }

    // Summary
    public List<CartItem> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DefaultShippingFee { get; set; }
    public decimal FreeShippingThreshold { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }

    // Restaurant & Bank Info
    public string RestaurantAddress { get; set; } = string.Empty;
    public string Hotline { get; set; } = "1900 8686";
    public string BankName { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankAccountHolder { get; set; } = string.Empty;
}
