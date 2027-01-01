using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Role");

        builder.HasKey(r => r.Id)
            .HasName("PK_Role");

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(r => r.CompanyId)
            .HasConstraintName("FK_Role_Company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.BranchId);

        builder.Property(r => r.PlantId);
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .HasConstraintName("FK_Role_Plant")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.Property(r => r.RoleName)
            .IsRequired()
            .HasMaxLength(100);

        // Allow identical role names across different Company / Branch / Plant scopes
        builder.HasIndex(r => new { r.CompanyId, r.BranchId, r.PlantId, r.RoleName })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");

        builder.Property(r => r.RoleLevel)
            .IsRequired();

        builder.Property(r => r.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(r => r.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(r => r.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(r => r.CreatedOn)
            .IsRequired();

        builder.Property(r => r.UpdatedBy);

        builder.Property(r => r.UpdatedOn);
    }
}
