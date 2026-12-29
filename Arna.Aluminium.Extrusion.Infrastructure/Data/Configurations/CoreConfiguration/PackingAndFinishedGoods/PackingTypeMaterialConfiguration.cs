using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingTypeMaterialConfiguration : IEntityTypeConfiguration<PackingTypeMaterial>
{
    public void Configure(EntityTypeBuilder<PackingTypeMaterial> builder)
    {
        builder.ToTable("PackingTypeMaterial");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingType>().WithMany().HasForeignKey(record => record.PackingTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingMaterial>().WithMany().HasForeignKey(record => record.PackingMaterialId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PackingTypeId, record.SequenceNo }).IsUnique();
        builder.Property(record => record.StandardQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
