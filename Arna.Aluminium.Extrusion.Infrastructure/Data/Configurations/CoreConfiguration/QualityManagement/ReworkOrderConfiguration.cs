using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class ReworkOrderConfiguration : IEntityTypeConfiguration<ReworkOrder>
{
    public void Configure(EntityTypeBuilder<ReworkOrder> builder)
    {
        builder.ToTable("ReworkOrder");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReworkNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.ReworkNo }).IsUnique();
        builder.HasOne<NonConformance>().WithMany().HasForeignKey(record => record.NonConformanceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(record => record.ReworkProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PlannedQuantity).HasPrecision(18, 6);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.PlannedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.SourceWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PlannedWeight).HasPrecision(18, 6);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
