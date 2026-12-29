using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingOrderItemConfiguration : IEntityTypeConfiguration<PackingOrderItem>
{
    public void Configure(EntityTypeBuilder<PackingOrderItem> builder)
    {
        builder.ToTable("PackingOrderItem");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingOrder>().WithMany().HasForeignKey(record => record.PackingOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PackingOrderId, record.LineNo }).IsUnique();
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(record => record.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingType>().WithMany().HasForeignKey(record => record.PackingTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RequiredQuantity).HasPrecision(18, 6);
        builder.HasOne<PackingSpecification>().WithMany().HasForeignKey(record => record.PackingSpecificationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RequiredLengthMm).HasPrecision(18, 3);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.CustomerSpecification).HasMaxLength(1000);
        builder.HasOne<QualityRelease>().WithMany().HasForeignKey(record => record.QualityReleaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.SourceWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
