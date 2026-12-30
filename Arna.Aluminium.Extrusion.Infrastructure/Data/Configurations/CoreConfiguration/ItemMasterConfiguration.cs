using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ItemMasterConfiguration : IEntityTypeConfiguration<ItemMaster>
{
    public void Configure(EntityTypeBuilder<ItemMaster> builder)
    {
        builder.ToTable("ItemMaster");

        builder.HasKey(i => i.Id).HasName("PK_ItemMaster");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

                builder.Property(i => i.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(i => i.CompanyId)
            .HasConstraintName("FK_ItemMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(i => i.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(i => i.BranchId)
            .HasConstraintName("FK_ItemMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ItemCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.ItemName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_ItemMaster_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.CategoryId);
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(i => i.CategoryId)
            .HasConstraintName("FK_ItemMaster_Category")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ItemType)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(i => i.IsLotTracked)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(i => i.CreatedOn).IsRequired();
        builder.Property(i => i.UpdatedBy);
        builder.Property(i => i.UpdatedOn);

        builder.HasIndex(i => new { i.BranchId, i.ItemCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
