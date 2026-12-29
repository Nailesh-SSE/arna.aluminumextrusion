using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class BilletCastMasterConfiguration : IEntityTypeConfiguration<BilletCastMaster>
{
    public void Configure(EntityTypeBuilder<BilletCastMaster> builder)
    {
        builder.ToTable("BilletCastMaster");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.BilletCode).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.BilletCode }).IsUnique();
        builder.HasOne<Alloy>().WithMany().HasForeignKey(record => record.AlloyId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.DiameterMm).HasPrecision(18, 3);
        builder.Property(record => record.StandardLengthMm).HasPrecision(18, 3);
        builder.Property(record => record.Description).HasMaxLength(500);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
