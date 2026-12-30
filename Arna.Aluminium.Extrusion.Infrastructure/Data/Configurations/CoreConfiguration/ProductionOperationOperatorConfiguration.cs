using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionOperationOperatorConfiguration : IEntityTypeConfiguration<ProductionOperationOperator>
{
    public void Configure(EntityTypeBuilder<ProductionOperationOperator> builder)
    {
        builder.ToTable("ProductionOperationOperator");
        builder.HasKey(e => e.Id).HasName("PK_ProductionOperationOperator");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ProductionOperationOperator_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ProductionOperationOperator_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ProductionOperationOperator_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_ProductionOperationOperator_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.UserId).IsRequired();
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.UserId).HasConstraintName("FK_ProductionOperationOperator_User").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RoleType).IsRequired().HasMaxLength(30);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
