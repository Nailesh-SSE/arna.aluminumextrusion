using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class AlloyConfiguration : IEntityTypeConfiguration<Alloy>
{
    public void Configure(EntityTypeBuilder<Alloy> builder)
    {
        builder.ToTable("Alloy");

        builder.HasKey(a => a.Id).HasName("PK_Alloy");
        builder.Property(a => a.Id).ValueGeneratedOnAdd();

                builder.Property(a => a.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(a => a.CompanyId)
            .HasConstraintName("FK_Alloy_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(a => a.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(a => a.BranchId)
            .HasConstraintName("FK_Alloy_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(a => a.AlloyCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(a => a.AlloyName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.StandardName)
            .HasMaxLength(100);

        builder.Property(a => a.Description)
            .HasMaxLength(500);

        builder.Property(a => a.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(a => a.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(a => a.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(a => a.CreatedOn).IsRequired();
        builder.Property(a => a.UpdatedBy);
        builder.Property(a => a.UpdatedOn);

        builder.HasIndex(a => new { a.BranchId, a.AlloyCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
