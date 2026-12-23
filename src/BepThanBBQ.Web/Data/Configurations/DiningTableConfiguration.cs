using BepThanBBQ.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BepThanBBQ.Web.Data.Configurations;

public class DiningTableConfiguration : IEntityTypeConfiguration<DiningTable>
{
    public void Configure(EntityTypeBuilder<DiningTable> builder)
    {
        builder.ToTable("DiningTables");
        builder.HasIndex(t => t.TableCode).IsUnique();
        builder.HasIndex(t => new { t.Zone, t.IsActive });
    }
}
