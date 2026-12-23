using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BepThanBBQ.Web.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.Property(o => o.SubTotal).HasPrecision(18, 0);
        builder.Property(o => o.ShippingFee).HasPrecision(18, 0);
        builder.Property(o => o.DiscountAmount).HasPrecision(18, 0);
        builder.Property(o => o.TotalAmount).HasPrecision(18, 0);

        builder.HasIndex(o => o.OrderCode).IsUnique();
        builder.HasIndex(o => o.SePayTransactionId).IsUnique().HasFilter("[SePayTransactionId] IS NOT NULL");
        builder.HasIndex(o => new { o.CreatedAt, o.Status });

        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(o => o.Promotion)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.PromotionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
