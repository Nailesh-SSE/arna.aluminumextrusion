using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionOutputConfiguration : IEntityTypeConfiguration<ProductionOutput>
{
    public void Configure(EntityTypeBuilder<ProductionOutput> builder)
    {
        builder.ToTable("ProductionOutput");
        builder.HasKey(e => e.Id).HasName("PK_ProductionOutput");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ProductionOutput_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ProductionOutput_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ProductionOutput_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionBatchId).IsRequired();
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(e => e.ProductionBatchId).HasConstraintName("FK_ProductionOutput_ProductionBatch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_ProductionOutput_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_ProductionOutput_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Quantity).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(e => e.UomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.UomId).HasConstraintName("FK_ProductionOutput_Uom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Weight).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(e => e.OutputDateTime).IsRequired();

        builder.Property(e => e.WarehouseLocationId);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(e => e.WarehouseLocationId).HasConstraintName("FK_ProductionOutput_WarehouseLocation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_ProductionOutput_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
