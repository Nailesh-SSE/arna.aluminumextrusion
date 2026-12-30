using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class PackingTypeConfiguration : IEntityTypeConfiguration<PackingType>
{
    public void Configure(EntityTypeBuilder<PackingType> builder)
    {
        builder.ToTable("PackingType");

        builder.HasKey(p => p.Id).HasName("PK_PackingType");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

                builder.Property(p => p.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .HasConstraintName("FK_PackingType_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(p => p.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(p => p.BranchId)
            .HasConstraintName("FK_PackingType_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.PackingTypeCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.PackingTypeName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);

        builder.HasIndex(p => new { p.BranchId, p.PackingTypeCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
