using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Supplier");

        builder.HasKey(s => s.Id).HasName("PK_Supplier");
        builder.Property(s => s.Id).ValueGeneratedOnAdd();

                builder.Property(s => s.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(s => s.CompanyId)
            .HasConstraintName("FK_Supplier_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(s => s.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(s => s.BranchId)
            .HasConstraintName("FK_Supplier_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.SupplierCode).IsRequired().HasMaxLength(50);
        builder.Property(s => s.SupplierName).IsRequired().HasMaxLength(200);
        builder.Property(s => s.ContactPerson).HasMaxLength(100);
        builder.Property(s => s.Email).HasMaxLength(100);
        builder.Property(s => s.Phone).HasMaxLength(50);
        builder.Property(s => s.Address).HasMaxLength(500);
        builder.Property(s => s.GstNumber).HasMaxLength(50);
        builder.Property(s => s.PanNumber).HasMaxLength(50);
        builder.Property(s => s.PaymentTerms).HasMaxLength(100);
        builder.Property(s => s.Remarks).HasMaxLength(500);

        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(s => s.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(s => s.CreatedBy).IsRequired();
        builder.Property(s => s.CreatedOn).IsRequired();

        builder.HasIndex(s => new { s.BranchId, s.SupplierCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_Supplier_BranchId_SupplierCode");
    }
}

