using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class MeltingRawMaterialConfiguration : IEntityTypeConfiguration<MeltingRawMaterial>
{
    public void Configure(EntityTypeBuilder<MeltingRawMaterial> builder)
    {
        builder.ToTable("MeltingRawMaterial");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MeltingBatch>().WithMany().HasForeignKey(record => record.MeltingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(record => record.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RawMaterialLot>().WithMany().HasForeignKey(record => record.RawMaterialLotId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.HasOne<ScrapRecovery>().WithMany().HasForeignKey(record => record.ScrapRecoveryId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
