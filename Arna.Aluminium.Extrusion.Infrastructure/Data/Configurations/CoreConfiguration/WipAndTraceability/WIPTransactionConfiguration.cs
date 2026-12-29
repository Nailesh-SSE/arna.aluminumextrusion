using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class WIPTransactionConfiguration : IEntityTypeConfiguration<WIPTransaction>
{
    public void Configure(EntityTypeBuilder<WIPTransaction> builder)
    {
        builder.ToTable("WIPTransaction");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.WIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TransactionType).HasMaxLength(30);
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(record => record.FromProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(record => record.ToProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.FromLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.ToLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.Property(record => record.TransactionDate).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReasonCode>().WithMany().HasForeignKey(record => record.ReasonCodeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReferenceNo).HasMaxLength(50);
        builder.Property(record => record.TransactionNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.TransactionNo }).IsUnique();
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.RelatedWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Direction).HasMaxLength(20);
        builder.HasIndex(record => new { record.PlantId, record.EventKey, record.LegNo }).IsUnique();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(record => record.ProductionOperationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionOutput>().WithMany().HasForeignKey(record => record.ProductionOutputId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionRejection>().WithMany().HasForeignKey(record => record.ProductionRejectionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPTransfer>().WithMany().HasForeignKey(record => record.WIPTransferId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPTransferReceipt>().WithMany().HasForeignKey(record => record.WIPTransferReceiptId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPTransaction>().WithMany().HasForeignKey(record => record.ReversalOfTransactionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => record.ReversalOfTransactionId).IsUnique();
    }
}
