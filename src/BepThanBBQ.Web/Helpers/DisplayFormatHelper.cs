using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Helpers;

/// <summary>
/// Chuẩn hóa nhãn tiếng Việt và màu badge cho các trạng thái nghiệp vụ.
/// </summary>
public static class DisplayFormatHelper
{
    public static (string Label, string BadgeClass) OrderStatusInfo(OrderStatus status) => status switch
    {
        OrderStatus.Pending => ("Chờ xác nhận", "bg-warning text-dark"),
        OrderStatus.Confirmed => ("Đã xác nhận", "bg-info text-dark"),
        OrderStatus.Preparing => ("Đang chế biến", "bg-primary text-white"),
        OrderStatus.Delivering => ("Đang giao hàng", "bg-primary text-white"),
        OrderStatus.Completed => ("Hoàn tất", "bg-success text-white"),
        OrderStatus.Cancelled => ("Đã hủy", "bg-danger text-white"),
        _ => ("Không xác định", "bg-secondary text-white")
    };

    public static (string Label, string BadgeClass) ReservationStatusInfo(ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => ("Chờ xác nhận", "bg-warning text-dark"),
        ReservationStatus.Confirmed => ("Đã giữ bàn", "bg-success text-white"),
        ReservationStatus.Seated => ("Đang dùng bữa", "bg-primary text-white"),
        ReservationStatus.Completed => ("Hoàn tất", "bg-secondary text-white"),
        ReservationStatus.Cancelled => ("Đã hủy", "bg-danger text-white"),
        ReservationStatus.NoShow => ("Không đến", "bg-dark text-white"),
        _ => ("Không xác định", "bg-secondary text-white")
    };

    public static string TableZoneName(TableZone zone) => zone switch
    {
        TableZone.Indoor => "Trong nhà (Điều hòa & Hút khói)",
        TableZone.Garden => "Sân vườn đèn lồng",
        TableZone.VipRoom => "Phòng VIP riêng tư",
        _ => "Trong nhà"
    };

    public static string PaymentMethodName(PaymentMethod method) => method switch
    {
        PaymentMethod.CashOnDelivery => "Thanh toán tiền mặt khi nhận (COD)",
        PaymentMethod.BankTransfer => "Chuyển khoản ngân hàng (VietQR)",
        PaymentMethod.PayAtRestaurant => "Thanh toán tại nhà hàng",
        _ => "Tiền mặt"
    };

    // Cho phép tiến nhanh, nhưng không mở lại đơn đã kết thúc.
    public static bool CanChangeOrderStatus(OrderStatus current, OrderStatus next, PaymentStatus payment) =>
        Enum.IsDefined(current) && Enum.IsDefined(next) &&
        (current == next ||
         (current != OrderStatus.Completed && current != OrderStatus.Cancelled &&
          (next == OrderStatus.Cancelled ? payment != PaymentStatus.Paid : (int)next > (int)current)));

    public static string PaymentStatusCss(PaymentStatus status) => status switch
    {
        PaymentStatus.Paid => "text-success fw-semibold",
        PaymentStatus.Refunded => "text-muted fw-semibold",
        _ => "text-dark fw-semibold"
    };

    public static string PaymentStatusName(PaymentStatus status) => status switch
    {
        PaymentStatus.Unpaid => "Chưa thanh toán",
        PaymentStatus.Paid => "Đã thanh toán",
        PaymentStatus.Refunded => "Đã hoàn tiền",
        _ => "Chưa thanh toán"
    };

    public static string OrderTypeName(OrderType orderType) => orderType switch
    {
        OrderType.Delivery => "Giao tận nơi",
        OrderType.Pickup => "Đến nhà hàng lấy",
        _ => "Giao tận nơi"
    };
}
