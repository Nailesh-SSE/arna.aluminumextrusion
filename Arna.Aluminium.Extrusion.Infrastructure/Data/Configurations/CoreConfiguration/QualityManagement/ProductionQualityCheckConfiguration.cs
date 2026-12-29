using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class ProductionQualityCheckConfiguration : IEntityTypeConfiguration<ProductionQualityCheck>
{
    public void Configure(EntityTypeBuilder<ProductionQualityCheck> builder)
    {
        builder.ToTable("FinishQualityCheck");
        builder.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.CheckNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.SubjectType).HasMaxLength(20).IsRequired();
        builder.Property(x => x.OverallResult).HasMaxLength(20);
        builder.Property(x => x.Remarks).HasMaxLength(1000);
        builder.Property(x => x.InspectedQuantity).HasColumnType("decimal(18,6)");
        builder.Property(x => x.InspectedWeight).HasColumnType("decimal(18,6)");
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => new { x.PlantId, x.CheckNo }).IsUnique();
        builder.HasIndex(x => new { x.PlantId, x.RequestKey }).IsUnique();
        builder.HasIndex(x => new { x.CompanyId, x.BranchId, x.PlantId, x.IsDelete });
    }
}
