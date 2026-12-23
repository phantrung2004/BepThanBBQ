using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Services.Interfaces;

public record PromotionValidationResult(
    bool IsValid,
    string Message,
    Promotion? Promotion,
    decimal DiscountAmount);

/// <summary>
/// Kiểm tra điều kiện áp dụng và tính toán giá trị giảm giá từ mã khuyến mãi.
/// </summary>
public interface IPromotionService
{
    Task<PromotionValidationResult> ValidateAndCalculateAsync(string? code, decimal subTotal);
}
