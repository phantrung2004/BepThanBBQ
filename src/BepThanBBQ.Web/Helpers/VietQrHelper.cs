using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Helpers;

public static class VietQrHelper
{
    public static bool IsConfigured(IConfiguration config) =>
        config.GetValue<bool>("VietQR:Enabled") &&
        Regex.IsMatch(config["VietQR:BankId"] ?? "", @"^[0-9]{6}$") &&
        Regex.IsMatch(config["VietQR:AccountNumber"] ?? "", @"^[0-9]{6,25}$") &&
        !string.IsNullOrWhiteSpace(config["VietQR:AccountHolder"]) && config["VietQR:AccountHolder"]!.Length <= 150;

    public static string? BuildUrl(IConfiguration config, Order order)
    {
        if (string.IsNullOrWhiteSpace(order.QrAccountNumber) || string.IsNullOrWhiteSpace(order.QrBankId) || string.IsNullOrWhiteSpace(order.QrAccountHolder) || order.PaymentMethod != PaymentMethod.BankTransfer ||
            order.PaymentStatus != PaymentStatus.Unpaid || order.Status == OrderStatus.Cancelled ||
            order.TotalAmount <= 0 || order.TotalAmount != decimal.Truncate(order.TotalAmount)) return null;
        var amount = order.TotalAmount.ToString("0", CultureInfo.InvariantCulture);
        return $"https://img.vietqr.io/image/{order.QrBankId}-{order.QrAccountNumber}-compact2.png?amount={amount}&addInfo={Uri.EscapeDataString(order.OrderCode)}&accountName={Uri.EscapeDataString(order.QrAccountHolder!)}";
    }
}
