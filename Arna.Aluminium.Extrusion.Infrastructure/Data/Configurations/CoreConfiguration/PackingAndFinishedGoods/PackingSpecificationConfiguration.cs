using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingSpecificationConfiguration : IEntityTypeConfiguration<PackingSpecification>
{
    public void Configure(EntityTypeBuilder<PackingSpecification> builder)
    {
        builder.ToTable("PackingSpecification");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PackingSpecificationCode).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.PackingSpecificationCode, record.EffectiveFrom }).IsUnique();
        builder.Property(record => record.PackingSpecificationName).HasMaxLength(150);
        builder.HasOne<Customer>().WithMany().HasForeignKey(record => record.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(record => record.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProfileMaster>().WithMany().HasForeignKey(record => record.ProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PackingType>().WithMany().HasForeignKey(record => record.PackingTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PackingBasis).HasMaxLength(20);
        builder.Property(record => record.BundleQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.BundleQuantityUomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.LabelInstruction).HasMaxLength(1000);
        builder.Property(record => record.SpecialInstruction).HasMaxLength(2000);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
