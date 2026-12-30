using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customer");

        builder.HasKey(c => c.Id).HasName("PK_Customer");
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

                builder.Property(c => c.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(c => c.CompanyId)
            .HasConstraintName("FK_Customer_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(c => c.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(c => c.BranchId)
            .HasConstraintName("FK_Customer_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.CustomerCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.BusinessName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.ContactPersonName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Email)
            .HasMaxLength(100);

        builder.Property(c => c.PhoneNo)
            .HasMaxLength(50);

        builder.Property(c => c.GSTNo)
            .HasMaxLength(50);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.CreatedBy).IsRequired();
        builder.Property(c => c.CreatedOn).IsRequired();

        builder.HasIndex(c => new { c.BranchId, c.CustomerCode }, "UQ_Customer_Branch_CustomerCode")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
