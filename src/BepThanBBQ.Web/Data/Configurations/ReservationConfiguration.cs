using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BepThanBBQ.Web.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");
        builder.HasIndex(r => r.ReservationCode).IsUnique();
        builder.HasIndex(r => new { r.ReservationDate, r.Status });

        builder.HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(r => r.DiningTable)
            .WithMany(t => t.Reservations)
            .HasForeignKey(r => r.DiningTableId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
