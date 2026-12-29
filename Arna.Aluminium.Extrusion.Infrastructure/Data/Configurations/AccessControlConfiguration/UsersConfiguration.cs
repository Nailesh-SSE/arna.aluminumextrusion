using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class UsersConfiguration : IEntityTypeConfiguration<Users>
{
    public void Configure(EntityTypeBuilder<Users> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id)
            .HasName("PK_Users");

        builder.Property(u => u.Id)
            .ValueGeneratedOnAdd();

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(u => u.UserName)
            .IsUnique()
            .HasFilter("[IsDelete] = 0");

        builder.Property(u => u.EmailId)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Password)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.ContactNo)
            .HasMaxLength(20);

        builder.Property(u => u.IsLoginAllowed)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.UserTypeId)
            .IsRequired();

        builder.Property(u => u.UserType)
            .HasMaxLength(50);

        builder.Property(u => u.IsGlobal)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.CompanyId);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(u => u.CompanyId)
            .HasConstraintName("FK_Users_Company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(u => u.BranchId);

        builder.Property(u => u.PlantId);

        builder.HasIndex(u => u.IsGlobal);
        builder.HasIndex(u => u.CompanyId);
        builder.HasIndex(u => u.BranchId);

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(u => u.CreatedOn)
            .IsRequired();

        builder.Property(u => u.UpdatedBy);

        builder.Property(u => u.UpdatedOn);

        // Ignore unmapped helper properties
        builder.Ignore(u => u.Name);
        builder.Ignore(u => u.RoleName);
        builder.Ignore(u => u.RoleId);
    }
}
