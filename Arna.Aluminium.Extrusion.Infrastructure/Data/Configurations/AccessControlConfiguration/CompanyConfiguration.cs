using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Company");

        builder.HasKey(h => h.Id)
            .HasName("PK_Company");

        builder.Property(h => h.Id)
            .ValueGeneratedOnAdd();

        builder.Property(h => h.CompanyCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(h => h.CompanyCode)
            .IsUnique()
            .HasFilter("[IsDelete] = 0");

        builder.Property(h => h.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(h => h.Description)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue(string.Empty);

        builder.Property(h => h.Address1)
            .HasMaxLength(250);

        builder.Property(h => h.Address2)
            .HasMaxLength(250);

        builder.Property(h => h.City)
            .IsRequired()
            .HasMaxLength(200)
            .HasDefaultValue(string.Empty);

        builder.Property(h => h.StateId);

        builder.HasOne<State>()
            .WithMany()
            .HasForeignKey(h => h.StateId)
            .HasConstraintName("FK_Company_State")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(h => h.Country)
            .IsRequired()
            .HasMaxLength(200)
            .HasDefaultValue("India");

        builder.Property(h => h.Pincode)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(string.Empty);

        builder.Property(h => h.ContactPerson)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue(string.Empty);

        builder.Property(h => h.PhoneNo)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(string.Empty);

        builder.Property(h => h.Email)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue(string.Empty);

        builder.Property(h => h.GSTNo)
            .HasMaxLength(50);

        builder.HasIndex(h => new { h.IsDelete, h.IsActive });

        builder.Property(h => h.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(h => h.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(h => h.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(h => h.CreatedOn)
            .IsRequired();

        builder.Property(h => h.UpdatedBy);

        builder.Property(h => h.UpdatedOn);
    }
}
