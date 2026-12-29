using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class ProductionBatchRawMaterialConfiguration : IEntityTypeConfiguration<ProductionBatchRawMaterial>
{
    public void Configure(EntityTypeBuilder<ProductionBatchRawMaterial> builder)
    {
        builder.ToTable("ProductionBatchRawMaterial");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RawMaterialLot>().WithMany().HasForeignKey(record => record.RawMaterialLotId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<BilletHeatingChargeItem>().WithMany().HasForeignKey(record => record.BilletHeatingChargeItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MaterialIssueItem>().WithMany().HasForeignKey(record => record.MaterialIssueItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.HasOne<ExtrusionRunItem>().WithMany().HasForeignKey(record => record.ExtrusionRunItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ConsumptionDateTime).HasPrecision(0);
    }
}
