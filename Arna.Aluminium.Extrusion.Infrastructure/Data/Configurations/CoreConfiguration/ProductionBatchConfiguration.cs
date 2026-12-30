using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionBatchConfiguration : IEntityTypeConfiguration<ProductionBatch>
{
    public void Configure(EntityTypeBuilder<ProductionBatch> builder)
    {
        builder.ToTable("ProductionBatch");
        builder.HasKey(e => e.Id).HasName("PK_ProductionBatch");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ProductionBatch_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ProductionBatch_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ProductionBatch_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOrderItemId).IsRequired();
        builder.HasOne<ProductionOrderItem>().WithMany().HasForeignKey(e => e.ProductionOrderItemId).HasConstraintName("FK_ProductionBatch_ProductionOrderItem").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.BatchNo).IsRequired().HasMaxLength(50);

        builder.Property(e => e.ProfileId);
        builder.HasOne<ProfileMaster>().WithMany().HasForeignKey(e => e.ProfileId).HasConstraintName("FK_ProductionBatch_Profile").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.AlloyId);
        builder.HasOne<Alloy>().WithMany().HasForeignKey(e => e.AlloyId).HasConstraintName("FK_ProductionBatch_Alloy").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.TargetTemperId);
        builder.HasOne<Temper>().WithMany().HasForeignKey(e => e.TargetTemperId).HasConstraintName("FK_ProductionBatch_Temper").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Quantity).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(e => e.UomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.UomId).HasConstraintName("FK_ProductionBatch_Uom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Weight).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_ProductionBatch_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ItemId).IsRequired();
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(e => e.ItemId).HasConstraintName("FK_ProductionBatch_Item").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RequiredLengthMm).HasColumnType("decimal(18,3)");

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.BranchId, e.PlantId, e.BatchNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_ProductionBatch_Branch_Plant_BatchNo");
    }
}
