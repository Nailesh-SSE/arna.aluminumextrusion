using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class UsersInRoleConfiguration : IEntityTypeConfiguration<UsersInRole>
{
    public void Configure(EntityTypeBuilder<UsersInRole> builder)
    {
        builder.ToTable("UsersInRole");

        builder.HasKey(ur => ur.Id)
            .HasName("PK_UsersInRole");

        builder.Property(ur => ur.Id)
            .ValueGeneratedOnAdd();

        builder.Property(ur => ur.RoleId)
            .IsRequired();

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(ur => ur.RoleId)
            .HasConstraintName("FK_UsersInRole_Role")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(ur => ur.UserId)
            .IsRequired();

        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(ur => ur.UserId)
            .HasConstraintName("FK_UsersInRole_Users")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(ur => ur.CompanyId);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(ur => ur.CompanyId)
            .HasConstraintName("FK_UsersInRole_Company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ur => ur.CompanyId);

        builder.Property(ur => ur.BranchId)
            .IsRequired(false);

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(ur => ur.BranchId)
            .HasConstraintName("FK_UsersInRole_Branch")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.Property(ur => ur.AccessScope)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(AccessScope.Branch)
            .HasSentinel((AccessScope)0);

        builder.Property(ur => ur.PlantIds)
            .HasColumnType("nvarchar(max)");

        builder.Property(ur => ur.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(ur => ur.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(ur => ur.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(ur => ur.CreatedOn)
            .IsRequired();

        builder.Property(ur => ur.UpdatedBy);

        builder.Property(ur => ur.UpdatedOn);

        // Unique: a user can only have one active role per branch
        builder.HasIndex(ur => new { ur.UserId, ur.BranchId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
