using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Category");

        builder.HasKey(c => c.Id).HasName("PK_Category");
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

                builder.Property(c => c.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(c => c.CompanyId)
            .HasConstraintName("FK_Category_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(c => c.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(c => c.BranchId)
            .HasConstraintName("FK_Category_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.CategoryImage)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(c => c.CategoryCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(c => c.CategoryName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.ParentId);
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(c => c.ParentId)
            .HasConstraintName("FK_Category_ParentCategory")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(c => c.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(c => c.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(c => c.CreatedOn).IsRequired();
        builder.Property(c => c.UpdatedBy);
        builder.Property(c => c.UpdatedOn);

        builder.HasIndex(c => new { c.BranchId, c.CategoryCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
