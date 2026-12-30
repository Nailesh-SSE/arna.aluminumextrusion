using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MaterialIssueConfiguration : IEntityTypeConfiguration<MaterialIssue>
{
    public void Configure(EntityTypeBuilder<MaterialIssue> builder)
    {
        builder.ToTable("MaterialIssue");

        builder.HasKey(m => m.Id).HasName("PK_MaterialIssue");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

                builder.Property(m => m.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(m => m.CompanyId)
            .HasConstraintName("FK_MaterialIssue_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(m => m.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(m => m.BranchId)
            .HasConstraintName("FK_MaterialIssue_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(m => m.PlantId)
            .HasConstraintName("FK_MaterialIssue_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IssueNo).IsRequired().HasMaxLength(50);

        builder.Property(m => m.MaterialRequestId);
        builder.HasOne<MaterialRequest>()
            .WithMany()
            .HasForeignKey(m => m.MaterialRequestId)
            .HasConstraintName("FK_MaterialIssue_MaterialRequest")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.ProductionOrderId);
        builder.HasOne<ProductionOrder>()
            .WithMany()
            .HasForeignKey(m => m.ProductionOrderId)
            .HasConstraintName("FK_MaterialIssue_ProductionOrder")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IssuedByUserId).IsRequired();
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(m => m.IssuedByUserId)
            .HasConstraintName("FK_MaterialIssue_IssuedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IssueDateTime).IsRequired();

        builder.Property(m => m.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(m => m.StatusId)
            .HasConstraintName("FK_MaterialIssue_Status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.Remarks).HasMaxLength(500);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired();
        builder.Property(m => m.CreatedOn).IsRequired();

        builder.HasIndex(m => new { m.BranchId, m.PlantId, m.IssueNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_MaterialIssue_Branch_Plant_IssueNo");
    }
}

