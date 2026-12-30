using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
{
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        builder.ToTable("GoodsReceipt");

        builder.HasKey(g => g.Id).HasName("PK_GoodsReceipt");
        builder.Property(g => g.Id).ValueGeneratedOnAdd();

                builder.Property(g => g.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(g => g.CompanyId)
            .HasConstraintName("FK_GoodsReceipt_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(g => g.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(g => g.BranchId)
            .HasConstraintName("FK_GoodsReceipt_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(g => g.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(g => g.PlantId)
            .HasConstraintName("FK_GoodsReceipt_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(g => g.GoodsReceiptNo).IsRequired().HasMaxLength(50);

        builder.Property(g => g.SupplierId).IsRequired();
        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(g => g.SupplierId)
            .HasConstraintName("FK_GoodsReceipt_Supplier")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(g => g.ReceiptDateTime).IsRequired();
        builder.Property(g => g.PackingSlipNo).HasMaxLength(50);
        builder.Property(g => g.VehicleNumber).HasMaxLength(30);

        builder.Property(g => g.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(g => g.StatusId)
            .HasConstraintName("FK_GoodsReceipt_Status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(g => g.ReceivedByUserId);
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(g => g.ReceivedByUserId)
            .HasConstraintName("FK_GoodsReceipt_ReceivedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(g => g.Remarks).HasMaxLength(500);

        builder.Property(g => g.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(g => g.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(g => g.CreatedBy).IsRequired();
        builder.Property(g => g.CreatedOn).IsRequired();

        builder.HasIndex(g => new { g.BranchId, g.PlantId, g.GoodsReceiptNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_GoodsReceipt_Branch_Plant_ReceiptNo");
    }
}

