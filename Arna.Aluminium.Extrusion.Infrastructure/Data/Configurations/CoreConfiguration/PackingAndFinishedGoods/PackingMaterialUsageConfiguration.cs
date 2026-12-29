using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingMaterialUsageConfiguration : IEntityTypeConfiguration<PackingMaterialUsage>
{
    public void Configure(EntityTypeBuilder<PackingMaterialUsage> builder)
    {
        builder.ToTable("PackingMaterialUsage");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Bundle>().WithMany().HasForeignKey(record => record.BundleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingMaterial>().WithMany().HasForeignKey(record => record.PackingMaterialId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StockBalance>().WithMany().HasForeignKey(record => record.StockBalanceId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
        builder.HasOne<PackingMaterialUsage>().WithMany().HasForeignKey(record => record.ReversalOfUsageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => record.ReversalOfUsageId).IsUnique();
    }
}
