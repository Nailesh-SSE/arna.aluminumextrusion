using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionOrderConfiguration : IEntityTypeConfiguration<ProductionOrder>
{
    public void Configure(EntityTypeBuilder<ProductionOrder> builder)
    {
        builder.ToTable("ProductionOrder");

        builder.HasKey(p => p.Id).HasName("PK_ProductionOrder");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

                builder.Property(p => p.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .HasConstraintName("FK_ProductionOrder_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(p => p.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(p => p.BranchId)
            .HasConstraintName("FK_ProductionOrder_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(p => p.PlantId)
            .HasConstraintName("FK_ProductionOrder_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ProductionOrderNo).IsRequired().HasMaxLength(50);

        builder.Property(p => p.SalesOrderId);
        builder.HasOne<SalesOrder>()
            .WithMany()
            .HasForeignKey(p => p.SalesOrderId)
            .HasConstraintName("FK_ProductionOrder_SalesOrder")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.OrderType).IsRequired().HasMaxLength(30);

        builder.Property(p => p.PlannedStartDateTime);
        builder.Property(p => p.PlannedFinishDateTime);

        builder.Property(p => p.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(p => p.StatusId)
            .HasConstraintName("FK_ProductionOrder_Status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ReleasedByUserId);
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(p => p.ReleasedByUserId)
            .HasConstraintName("FK_ProductionOrder_ReleasedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ReleasedOn);

        builder.Property(p => p.Remarks).HasMaxLength(1000);

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired();
        builder.Property(p => p.CreatedOn).IsRequired();

        builder.HasIndex(p => new { p.BranchId, p.ProductionOrderNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_ProductionOrder_BranchId_OrderNo");
    }
}

