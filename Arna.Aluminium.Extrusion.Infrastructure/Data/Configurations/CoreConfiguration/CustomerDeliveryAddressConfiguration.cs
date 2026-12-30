using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class CustomerDeliveryAddressConfiguration : IEntityTypeConfiguration<CustomerDeliveryAddress>
{
    public void Configure(EntityTypeBuilder<CustomerDeliveryAddress> builder)
    {
        builder.ToTable("CustomerDeliveryAddress");

        builder.HasKey(a => a.Id).HasName("PK_CustomerDeliveryAddress");
        builder.Property(a => a.Id).ValueGeneratedOnAdd();

                builder.Property(a => a.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(a => a.CompanyId)
            .HasConstraintName("FK_CustomerDeliveryAddress_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(a => a.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(a => a.BranchId)
            .HasConstraintName("FK_CustomerDeliveryAddress_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(a => a.CustomerId).IsRequired();
        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(a => a.CustomerId)
            .HasConstraintName("FK_CustomerDeliveryAddress_Customer")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(a => a.AddressType)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.Address)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(a => a.City)
            .HasMaxLength(100);

        builder.Property(a => a.StateId);
        builder.HasOne<State>()
            .WithMany()
            .HasForeignKey(a => a.StateId)
            .HasConstraintName("FK_CustomerDeliveryAddress_State")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(a => a.Country)
            .IsRequired()
            .HasMaxLength(100)
            .HasDefaultValue("India");

        builder.Property(a => a.Pincode)
            .HasMaxLength(15);

        builder.Property(a => a.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(a => a.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(a => a.CreatedBy).IsRequired();
        builder.Property(a => a.CreatedOn).IsRequired();

        builder.HasIndex(a => new { a.CustomerId, a.AddressType }, "UQ_CustomerDeliveryAddress_Default")
            .IsUnique()
            .HasFilter("[IsDefault] = 1 AND [IsActive] = 1 AND [IsDelete] = 0");
    }
}
