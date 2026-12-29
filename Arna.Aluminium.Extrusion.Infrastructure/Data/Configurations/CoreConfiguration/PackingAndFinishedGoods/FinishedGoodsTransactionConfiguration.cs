using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class FinishedGoodsTransactionConfiguration : IEntityTypeConfiguration<FinishedGoodsTransaction>
{
    public void Configure(EntityTypeBuilder<FinishedGoodsTransaction> builder)
    {
        builder.ToTable("FinishedGoodsTransaction");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Bundle>().WithMany().HasForeignKey(record => record.BundleId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TransactionType).HasMaxLength(30);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.FromLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.ToLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.Property(record => record.TransactionDate).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(record => record.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<FinishedGoodsReceiptItem>().WithMany().HasForeignKey(record => record.FinishedGoodsReceiptItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<FinishedGoodsTransaction>().WithMany().HasForeignKey(record => record.ReversalOfTransactionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => record.ReversalOfTransactionId).IsUnique();
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
    }
}
