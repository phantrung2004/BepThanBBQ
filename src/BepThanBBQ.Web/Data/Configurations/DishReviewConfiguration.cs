using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BepThanBBQ.Web.Data.Configurations;
public class DishReviewConfiguration : IEntityTypeConfiguration<DishReview>
{
    public void Configure(EntityTypeBuilder<DishReview> b)
    {
        b.ToTable("DishReviews", t => t.HasCheckConstraint("CK_DishReviews_Rating", "[Rating] BETWEEN 1 AND 5"));
        b.HasIndex(x => new { x.DishId, x.UserId }).IsUnique();
        b.HasOne(x => x.Dish).WithMany().HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
