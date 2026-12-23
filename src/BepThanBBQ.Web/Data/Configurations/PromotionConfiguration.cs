using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BepThanBBQ.Web.Data.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");

        builder.Property(p => p.DiscountValue).HasPrecision(18, 0);
        builder.Property(p => p.MaxDiscountAmount).HasPrecision(18, 0);
        builder.Property(p => p.MinOrderAmount).HasPrecision(18, 0);

        builder.HasIndex(p => p.Code).IsUnique();
        builder.HasIndex(p => new { p.IsActive, p.StartDate, p.EndDate });
    }
}
