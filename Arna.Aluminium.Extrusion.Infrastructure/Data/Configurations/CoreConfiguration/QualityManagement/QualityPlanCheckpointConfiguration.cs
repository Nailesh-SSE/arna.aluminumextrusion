using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityPlanCheckpointConfiguration : IEntityTypeConfiguration<QualityPlanCheckpoint>
{
    public void Configure(EntityTypeBuilder<QualityPlanCheckpoint> builder)
    {
        builder.ToTable("QualityPlanCheckpoint");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QualityPlan>().WithMany().HasForeignKey(record => record.QualityPlanId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.QualityPlanId, record.SequenceNo }).IsUnique();
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(record => record.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.CheckpointCode).HasMaxLength(50);
        builder.HasIndex(record => new { record.QualityPlanId, record.CheckpointCode }).IsUnique();
        builder.Property(record => record.CheckpointName).HasMaxLength(150);
        builder.Property(record => record.InspectionType).HasMaxLength(30);
        builder.Property(record => record.SamplingMethod).HasMaxLength(50);
        builder.Property(record => record.Description).HasMaxLength(500);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
