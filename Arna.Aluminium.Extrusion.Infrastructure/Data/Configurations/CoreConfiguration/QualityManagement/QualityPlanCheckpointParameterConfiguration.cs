using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityPlanCheckpointParameterConfiguration : IEntityTypeConfiguration<QualityPlanCheckpointParameter>
{
    public void Configure(EntityTypeBuilder<QualityPlanCheckpointParameter> builder)
    {
        builder.ToTable("QualityPlanCheckpointParameter");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QualityPlanCheckpoint>().WithMany().HasForeignKey(record => record.QualityPlanCheckpointId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QualityParameterMaster>().WithMany().HasForeignKey(record => record.QualityParameterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.QualityPlanCheckpointId, record.SequenceNo }).IsUnique();
        builder.Property(record => record.LowerLimit).HasPrecision(18, 6);
        builder.Property(record => record.UpperLimit).HasPrecision(18, 6);
        builder.Property(record => record.TargetValue).HasPrecision(18, 6);
        builder.Property(record => record.SpecificationText).HasMaxLength(500);
        builder.Property(record => record.SamplingQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.SamplingUomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
