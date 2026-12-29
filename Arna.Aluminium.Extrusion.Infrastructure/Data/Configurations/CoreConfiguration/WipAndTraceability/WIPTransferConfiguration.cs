using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class WIPTransferConfiguration : IEntityTypeConfiguration<WIPTransfer>
{
    public void Configure(EntityTypeBuilder<WIPTransfer> builder)
    {
        builder.ToTable("WIPTransfer");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TransferNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.TransferNo }).IsUnique();
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.SourceWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(record => record.FromProductionOperationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(record => record.ToProductionOperationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.FromLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.ToLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TransferQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TransferWeight).HasPrecision(18, 6);
        builder.Property(record => record.TransferDateTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.TransferredByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReasonCode>().WithMany().HasForeignKey(record => record.ReasonCodeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
