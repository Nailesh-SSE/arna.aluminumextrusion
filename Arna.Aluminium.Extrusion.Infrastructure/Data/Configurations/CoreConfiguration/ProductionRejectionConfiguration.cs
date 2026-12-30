using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionRejectionConfiguration : IEntityTypeConfiguration<ProductionRejection>
{
    public void Configure(EntityTypeBuilder<ProductionRejection> builder)
    {
        builder.ToTable("ProductionRejection");
        builder.HasKey(e => e.Id).HasName("PK_ProductionRejection");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ProductionRejection_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ProductionRejection_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ProductionRejection_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionBatchId);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(e => e.ProductionBatchId).HasConstraintName("FK_ProductionRejection_ProductionBatch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_ProductionRejection_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_ProductionRejection_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ReasonCodeId).IsRequired();
        builder.HasOne<ReasonCode>().WithMany().HasForeignKey(e => e.ReasonCodeId).HasConstraintName("FK_ProductionRejection_ReasonCode").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RejectedQuantity).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(e => e.UomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.UomId).HasConstraintName("FK_ProductionRejection_Uom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RejectedWeight).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(e => e.RejectionDateTime).IsRequired();
        builder.Property(e => e.DispositionType).IsRequired().HasMaxLength(30).HasDefaultValue("SCRAP");
        builder.Property(e => e.Remarks).HasMaxLength(1000);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
