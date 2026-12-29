using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class ScrapRecoveryConfiguration : IEntityTypeConfiguration<ScrapRecovery>
{
    public void Configure(EntityTypeBuilder<ScrapRecovery> builder)
    {
        builder.ToTable("ScrapRecovery");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionRejection>().WithMany().HasForeignKey(record => record.ProductionRejectionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(record => record.DestinationItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RecoveryNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.RecoveryNo }).IsUnique();
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.WIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RecoveryQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RecoveryWeight).HasPrecision(18, 6);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.WarehouseLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RecoveryDateTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.RecoveredByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
