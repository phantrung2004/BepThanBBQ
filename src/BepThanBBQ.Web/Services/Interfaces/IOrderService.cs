using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Services.Interfaces;

public record OrderPricingResult(
    decimal SubTotal,
    decimal ShippingFee,
    decimal DiscountAmount,
    decimal TotalAmount,
    decimal FreeShippingThreshold,
    decimal RemainingForFreeShip,
    string? AppliedVoucherCode,
    string? VoucherMessage,
    bool VoucherValid);

public record CreateOrderRequest(
    string? UserId,
    string SessionId,
    string CustomerName,
    string PhoneNumber,
    string? Email,
    OrderType OrderType,
    string? DeliveryAddress,
    string? Note,
    PaymentMethod PaymentMethod,
    string? VoucherCode);

/// <summary>
/// Xử lý tính giá, tạo đơn hàng giao dịch an toàn và hủy đơn phía khách hàng.
/// </summary>
public interface IOrderService
{
    Task<OrderPricingResult> CalculatePricingAsync(decimal subTotal, OrderType orderType, string? voucherCode);
    Task<Order> CreateOrderAsync(CreateOrderRequest request);
    Task<(bool Success, string Message)> CancelCustomerOrderAsync(int orderId, string userId);
}
