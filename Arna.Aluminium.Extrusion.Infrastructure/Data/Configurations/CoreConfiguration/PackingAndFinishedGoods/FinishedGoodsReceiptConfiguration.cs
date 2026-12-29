using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class FinishedGoodsReceiptConfiguration : IEntityTypeConfiguration<FinishedGoodsReceipt>
{
    public void Configure(EntityTypeBuilder<FinishedGoodsReceipt> builder)
    {
        builder.ToTable("FinishedGoodsReceipt");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceiptNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.ReceiptNo }).IsUnique();
        builder.HasOne<ProductionOrder>().WithMany().HasForeignKey(record => record.ProductionOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.WarehouseLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ReceiptDateTime).HasPrecision(0);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.ReceiptByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(record => record.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
