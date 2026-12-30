using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class UomConfiguration : IEntityTypeConfiguration<Uom>
{
    public void Configure(EntityTypeBuilder<Uom> builder)
    {
        builder.ToTable("Uom");

        builder.HasKey(u => u.Id).HasName("PK_Uom");
        builder.Property(u => u.Id).ValueGeneratedOnAdd();

                builder.Property(u => u.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(u => u.CompanyId)
            .HasConstraintName("FK_Uom_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(u => u.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(u => u.BranchId)
            .HasConstraintName("FK_Uom_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(u => u.UomCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(u => u.UomName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.UomCategory)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(u => u.IsBaseUnit).IsRequired().HasDefaultValue(false);

        builder.Property(u => u.ConversionFactorToBase)
            .IsRequired()
            .HasColumnType("decimal(18,6)");

        builder.Property(u => u.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(u => u.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(u => u.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(u => u.CreatedOn).IsRequired();
        builder.Property(u => u.UpdatedBy);
        builder.Property(u => u.UpdatedOn);

        builder.HasIndex(u => new { u.BranchId, u.UomCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
