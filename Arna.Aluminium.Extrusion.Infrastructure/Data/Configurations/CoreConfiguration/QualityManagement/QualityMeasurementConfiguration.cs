using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityMeasurementConfiguration : IEntityTypeConfiguration<QualityMeasurement>
{
    public void Configure(EntityTypeBuilder<QualityMeasurement> builder)
    {
        builder.ToTable("QualityMeasurement");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QualityInspectionResult>().WithMany().HasForeignKey(record => record.QualityInspectionResultId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.MeasurementPoint).HasMaxLength(50);
        builder.HasIndex(record => new { record.QualityInspectionResultId, record.MeasurementPoint, record.ReadingSequence }).IsUnique();
        builder.Property(record => record.Value).HasPrecision(18, 6);
        builder.Property(record => record.MeasuredAt).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.MeasuredByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
