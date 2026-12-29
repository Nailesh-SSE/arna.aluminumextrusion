using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class BundleConfiguration : IEntityTypeConfiguration<Bundle>
{
    public void Configure(EntityTypeBuilder<Bundle> builder)
    {
        builder.ToTable("Bundle");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.BundleNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.BundleNo }).IsUnique();
        builder.HasOne<PackingOrder>().WithMany().HasForeignKey(record => record.PackingOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SalesOrderItem>().WithMany().HasForeignKey(record => record.SalesOrderItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(record => record.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingSpecification>().WithMany().HasForeignKey(record => record.PackingSpecificationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProfileMaster>().WithMany().HasForeignKey(record => record.ProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Customer>().WithMany().HasForeignKey(record => record.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingType>().WithMany().HasForeignKey(record => record.PackingTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.NetWeight).HasPrecision(18, 6);
        builder.Property(record => record.GrossWeight).HasPrecision(18, 6);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<BarcodeLabel>().WithMany().HasForeignKey(record => record.BarcodeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.PackedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PackedOn).HasPrecision(0);
        builder.HasOne<PackingOrderItem>().WithMany().HasForeignKey(record => record.PackingOrderItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
