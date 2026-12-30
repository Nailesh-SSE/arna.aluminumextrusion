using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class CuttingLogItemConfiguration : IEntityTypeConfiguration<CuttingLogItem>
{
    public void Configure(EntityTypeBuilder<CuttingLogItem> builder)
    {
        builder.ToTable("CuttingLogItem");
        builder.HasKey(e => e.Id).HasName("PK_CuttingLogItem");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_CuttingLogItem_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_CuttingLogItem_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_CuttingLogItem_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.CuttingLogId).IsRequired();
        builder.HasOne<CuttingLog>().WithMany().HasForeignKey(e => e.CuttingLogId).HasConstraintName("FK_CuttingLogItem_CuttingLog").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionBatchId).IsRequired();
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(e => e.ProductionBatchId).HasConstraintName("FK_CuttingLogItem_ProductionBatch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.InputWeight).HasColumnType("decimal(18,6)");
        builder.Property(e => e.OutputLengthMm).HasColumnType("decimal(18,6)");
        builder.Property(e => e.OutputWeight).HasColumnType("decimal(18,6)");
        builder.Property(e => e.NoOfPieces).IsRequired();
        builder.Property(e => e.Remarks).HasMaxLength(500);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
