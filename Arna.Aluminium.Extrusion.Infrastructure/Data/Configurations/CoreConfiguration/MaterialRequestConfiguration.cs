using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MaterialRequestConfiguration : IEntityTypeConfiguration<MaterialRequest>
{
    public void Configure(EntityTypeBuilder<MaterialRequest> builder)
    {
        builder.ToTable("MaterialRequest");

        builder.HasKey(m => m.Id).HasName("PK_MaterialRequest");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

                builder.Property(m => m.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(m => m.CompanyId)
            .HasConstraintName("FK_MaterialRequest_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(m => m.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(m => m.BranchId)
            .HasConstraintName("FK_MaterialRequest_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(m => m.PlantId)
            .HasConstraintName("FK_MaterialRequest_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.RequestNo).IsRequired().HasMaxLength(50);

        builder.Property(m => m.ProductionOrderId);
        builder.HasOne<ProductionOrder>()
            .WithMany()
            .HasForeignKey(m => m.ProductionOrderId)
            .HasConstraintName("FK_MaterialRequest_ProductionOrder")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.RequestedByUserId).IsRequired();
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(m => m.RequestedByUserId)
            .HasConstraintName("FK_MaterialRequest_RequestedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.RequestDate).IsRequired();

        builder.Property(m => m.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(m => m.StatusId)
            .HasConstraintName("FK_MaterialRequest_Status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.Remarks).HasMaxLength(500);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired();
        builder.Property(m => m.CreatedOn).IsRequired();

        builder.HasIndex(m => new { m.BranchId, m.PlantId, m.RequestNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_MaterialRequest_Branch_Plant_RequestNo");
    }
}

