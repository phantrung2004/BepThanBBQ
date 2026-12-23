namespace BepThanBBQ.Web.Models.Enums;

public enum TableZone
{
    Indoor = 1,
    Garden = 2,
    VipRoom = 3
}

public enum ReservationStatus
{
    Pending = 0,
    Confirmed = 1,
    Seated = 2,
    Completed = 3,
    Cancelled = 4,
    NoShow = 5
}

public enum DiscountType
{
    Percentage = 1,
    FixedAmount = 2
}

public enum OrderType
{
    Delivery = 1,
    Pickup = 2
}

public enum PaymentMethod
{
    CashOnDelivery = 1,
    BankTransfer = 2,
    PayAtRestaurant = 3
}

public enum PaymentStatus
{
    Unpaid = 0,
    Paid = 1,
    Refunded = 2
}

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Preparing = 2,
    Delivering = 3,
    Completed = 4,
    Cancelled = 5
}
