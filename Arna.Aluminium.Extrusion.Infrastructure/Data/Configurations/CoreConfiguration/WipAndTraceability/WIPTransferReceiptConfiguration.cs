using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class WIPTransferReceiptConfiguration : IEntityTypeConfiguration<WIPTransferReceipt>
{
    public void Configure(EntityTypeBuilder<WIPTransferReceipt> builder)
    {
        builder.ToTable("WIPTransferReceipt");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceiptNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.ReceiptNo }).IsUnique();
        builder.HasOne<WIPTransfer>().WithMany().HasForeignKey(record => record.WIPTransferId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.DestinationWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceivedQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceivedWeight).HasPrecision(18, 6);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.ReceivedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceivedDateTime).HasPrecision(0);
        builder.HasOne<ReasonCode>().WithMany().HasForeignKey(record => record.ReasonCodeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
        builder.HasOne<WIPTransferReceipt>().WithMany().HasForeignKey(record => record.ReversalOfReceiptId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => record.ReversalOfReceiptId).IsUnique();
    }
}
