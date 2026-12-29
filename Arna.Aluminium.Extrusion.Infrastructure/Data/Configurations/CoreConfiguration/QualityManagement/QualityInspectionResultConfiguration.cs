using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityInspectionResultConfiguration : IEntityTypeConfiguration<QualityInspectionResult>
{
    public void Configure(EntityTypeBuilder<QualityInspectionResult> builder)
    {
        builder.ToTable("QualityInspectionResult");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionQualityCheck>().WithMany().HasForeignKey(record => record.QualityCheckId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TestCode).HasMaxLength(50);
        builder.Property(record => record.MeasuredValue).HasPrecision(18, 6);
        builder.Property(record => record.TextValue).HasMaxLength(500);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.LowerLimit).HasPrecision(18, 6);
        builder.Property(record => record.UpperLimit).HasPrecision(18, 6);
        builder.Property(record => record.ResultStatus).HasMaxLength(20);
        builder.HasOne<QualityParameterMaster>().WithMany().HasForeignKey(record => record.QualityParameterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QualityInspectionSample>().WithMany().HasForeignKey(record => record.QualityInspectionSampleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QualityPlanCheckpointParameter>().WithMany().HasForeignKey(record => record.QualityPlanCheckpointParameterId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
