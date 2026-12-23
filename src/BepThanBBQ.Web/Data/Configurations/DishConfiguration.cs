using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BepThanBBQ.Web.Data.Configurations;

public class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.ToTable("Dishes");

        builder.Property(d => d.Price).HasPrecision(18, 0);
        builder.Property(d => d.OriginalPrice).HasPrecision(18, 0);

        builder.HasIndex(d => d.Slug).IsUnique();
        builder.HasIndex(d => new { d.CategoryId, d.IsActive, d.IsAvailable });
        builder.HasIndex(d => new { d.IsFeatured, d.IsBestSeller });

        builder.HasOne(d => d.Category)
            .WithMany(c => c.Dishes)
            .HasForeignKey(d => d.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
