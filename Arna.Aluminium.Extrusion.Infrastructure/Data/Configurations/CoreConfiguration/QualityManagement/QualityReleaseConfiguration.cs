using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityReleaseConfiguration : IEntityTypeConfiguration<QualityRelease>
{
    public void Configure(EntityTypeBuilder<QualityRelease> builder)
    {
        builder.ToTable("QualityRelease");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReleaseNo).HasMaxLength(40);
        builder.HasIndex(record => new { record.PlantId, record.ReleaseNo }).IsUnique();
        builder.Property(record => record.ReleaseDate).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.ReleasedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReleasedQuantity).HasPrecision(18, 3);
        builder.Property(record => record.ReleasedWeight).HasPrecision(18, 3);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionQualityCheck>().WithMany().HasForeignKey(record => record.QualityCheckId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.WIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
    }
}
