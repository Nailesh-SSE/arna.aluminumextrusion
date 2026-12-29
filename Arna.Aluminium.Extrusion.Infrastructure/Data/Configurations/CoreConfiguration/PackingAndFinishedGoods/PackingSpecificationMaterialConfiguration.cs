using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingSpecificationMaterialConfiguration : IEntityTypeConfiguration<PackingSpecificationMaterial>
{
    public void Configure(EntityTypeBuilder<PackingSpecificationMaterial> builder)
    {
        builder.ToTable("PackingSpecificationMaterial");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingSpecification>().WithMany().HasForeignKey(record => record.PackingSpecificationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingMaterial>().WithMany().HasForeignKey(record => record.PackingMaterialId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PackingSpecificationId, record.SequenceNo }).IsUnique();
        builder.Property(record => record.QuantityPerBundle).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.MaterialInstruction).HasMaxLength(500);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
