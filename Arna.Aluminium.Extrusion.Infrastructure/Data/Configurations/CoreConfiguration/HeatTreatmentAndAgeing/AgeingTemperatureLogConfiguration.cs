using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class AgeingTemperatureLogConfiguration : IEntityTypeConfiguration<AgeingTemperatureLog>
{
    public void Configure(EntityTypeBuilder<AgeingTemperatureLog> builder)
    {
        builder.ToTable("AgeingTemperatureLog");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AgeingBatch>().WithMany().HasForeignKey(record => record.AgeingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RecordedAt).HasPrecision(0);
        builder.Property(record => record.Temperature).HasPrecision(18, 3);
        builder.Property(record => record.TargetTemperature).HasPrecision(18, 3);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.RecordedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
