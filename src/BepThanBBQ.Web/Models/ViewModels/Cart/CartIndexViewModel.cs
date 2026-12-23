using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Cart;

public class CartIndexViewModel
{
    public List<CartItem> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal FreeShippingThreshold { get; set; }
    public decimal RemainingForFreeShip { get; set; }
    public string? AppliedVoucherCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public List<Entities.Promotion> AvailablePromotions { get; set; } = new();
}
