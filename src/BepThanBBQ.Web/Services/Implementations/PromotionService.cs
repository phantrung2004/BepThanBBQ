using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Services.Implementations;

public class PromotionService : IPromotionService
{
    private readonly ApplicationDbContext _context;

    public PromotionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PromotionValidationResult> ValidateAndCalculateAsync(string? code, decimal subTotal)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new PromotionValidationResult(false, "Vui lòng nhập mã khuyến mãi.", null, 0);
        }

        var normalizedCode = code.Trim().ToUpperInvariant();
        var promo = await _context.Promotions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Code == normalizedCode);

        if (promo is null || !promo.IsActive)
        {
            return new PromotionValidationResult(false, "Mã khuyến mãi không tồn tại hoặc đã ngừng áp dụng.", null, 0);
        }

        var now = VnTime.Now;
        if (now < promo.StartDate || now > promo.EndDate)
        {
            return new PromotionValidationResult(false, "Mã khuyến mãi chưa đến hạn hoặc đã hết hạn.", null, 0);
        }

        if (promo.UsageLimit.HasValue && promo.UsedCount >= promo.UsageLimit.Value)
        {
            return new PromotionValidationResult(false, "Mã khuyến mãi đã hết lượt sử dụng.", null, 0);
        }

        if (subTotal < promo.MinOrderAmount)
        {
            return new PromotionValidationResult(
                false,
                $"Đơn hàng tối thiểu {promo.MinOrderAmount:N0}đ để áp dụng mã này.",
                null,
                0);
        }

        decimal discount = promo.DiscountType == DiscountType.Percentage
            ? Math.Floor(subTotal * promo.DiscountValue / 100m)
            : promo.DiscountValue;

        if (promo.MaxDiscountAmount.HasValue && discount > promo.MaxDiscountAmount.Value)
        {
            discount = promo.MaxDiscountAmount.Value;
        }

        discount = Math.Min(discount, subTotal);

        return new PromotionValidationResult(true, $"Áp dụng mã {promo.Code} thành công!", promo, discount);
    }
}
