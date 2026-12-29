using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class BundleItemConfiguration : IEntityTypeConfiguration<BundleItem>
{
    public void Configure(EntityTypeBuilder<BundleItem> builder)
    {
        builder.ToTable("BundleItem");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Bundle>().WithMany().HasForeignKey(record => record.BundleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.BundleId, record.PieceNo }).IsUnique();
        builder.Property(record => record.LengthMm).HasPrecision(18, 3);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.QualityStatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.SourceWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
