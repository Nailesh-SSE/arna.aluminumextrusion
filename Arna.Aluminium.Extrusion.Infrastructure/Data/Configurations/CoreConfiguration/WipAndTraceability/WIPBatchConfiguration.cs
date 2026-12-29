using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class WIPBatchConfiguration : IEntityTypeConfiguration<WIPBatch>
{
    public void Configure(EntityTypeBuilder<WIPBatch> builder)
    {
        builder.ToTable("WIPBatch");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(record => record.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.WarehouseLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.HasOne<BarcodeLabel>().WithMany().HasForeignKey(record => record.BarcodeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.WIPBatchNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.WIPBatchNo }).IsUnique();
        builder.HasOne<ProductionOutput>().WithMany().HasForeignKey(record => record.ProductionOutputId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => record.ProductionOutputId).IsUnique();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(record => record.ProductionOperationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceivedDateTime).HasPrecision(0);
        builder.Property(record => record.ClosedDateTime).HasPrecision(0);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
