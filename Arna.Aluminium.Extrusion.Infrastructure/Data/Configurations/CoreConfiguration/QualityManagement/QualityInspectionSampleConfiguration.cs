using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityInspectionSampleConfiguration : IEntityTypeConfiguration<QualityInspectionSample>
{
    public void Configure(EntityTypeBuilder<QualityInspectionSample> builder)
    {
        builder.ToTable("QualityInspectionSample");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionQualityCheck>().WithMany().HasForeignKey(record => record.QualityCheckId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.SampleNo).HasMaxLength(30);
        builder.Property(record => record.SampleIdentifier).HasMaxLength(100);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
