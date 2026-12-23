using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BepThanBBQ.Web.Data.Configurations;

public class DishImageConfiguration : IEntityTypeConfiguration<DishImage>
{
    public void Configure(EntityTypeBuilder<DishImage> builder)
    {
        builder.ToTable("DishImages");

        builder.HasOne(di => di.Dish)
            .WithMany(d => d.DishImages)
            .HasForeignKey(di => di.DishId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
