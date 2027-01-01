using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class EntityRemarkConfiguration : IEntityTypeConfiguration<EntityRemark>
{
    public void Configure(EntityTypeBuilder<EntityRemark> builder)
    {
        builder.ToTable("EntityRemark");

        builder.HasKey(r => r.Id)
            .HasName("PK_EntityRemark");

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.RemarkText)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(r => r.UserId)
            .IsRequired();

        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .HasConstraintName("FK_EntityRemark_Users")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.CompanyId);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(r => r.CompanyId)
            .HasConstraintName("FK_EntityRemark_Company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.BranchId)
            .IsRequired();

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(r => r.BranchId)
            .HasConstraintName("FK_EntityRemark_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.PlantId);

        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .HasConstraintName("FK_EntityRemark_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ModuleName)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(r => r.EntityName)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(r => r.EntityId)
            .IsRequired();

        builder.Property(r => r.EntityReferenceNo)
            .HasMaxLength(80);

        builder.Property(r => r.RemarkType)
            .IsRequired()
            .HasMaxLength(40)
            .HasDefaultValue("GENERAL");

        // Fast per-record remark history timeline (includes EntityName to prevent cross-table ID collisions)
        builder.HasIndex(r => new { r.ModuleName, r.EntityName, r.EntityId, r.IsDelete, r.CreatedOn });
        // Fast org-scoped remarks list/report filtering
        builder.HasIndex(r => new { r.CompanyId, r.BranchId, r.PlantId, r.IsDelete, r.CreatedOn });
        // Fast per-user audit lookup
        builder.HasIndex(r => new { r.UserId, r.IsDelete, r.CreatedOn });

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
