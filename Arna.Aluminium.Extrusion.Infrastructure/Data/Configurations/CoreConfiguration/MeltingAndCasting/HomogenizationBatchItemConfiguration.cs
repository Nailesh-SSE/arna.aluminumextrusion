using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class HomogenizationBatchItemConfiguration : IEntityTypeConfiguration<HomogenizationBatchItem>
{
    public void Configure(EntityTypeBuilder<HomogenizationBatchItem> builder)
    {
        builder.ToTable("HomogenizationBatchItem");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<HomogenizationBatch>().WithMany().HasForeignKey(record => record.HomogenizationBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CastingBatch>().WithMany().HasForeignKey(record => record.CastingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.WarehouseLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.OutputWeight).HasPrecision(18, 6);
        builder.Property(record => record.LossWeight).HasPrecision(18, 6);
        builder.HasOne<RawMaterialLot>().WithMany().HasForeignKey(record => record.OutputLotId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
