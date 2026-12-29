using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class SurfaceTreatmentItemConfiguration : IEntityTypeConfiguration<SurfaceTreatmentItem>
{
    public void Configure(EntityTypeBuilder<SurfaceTreatmentItem> builder)
    {
        builder.ToTable("SurfaceTreatmentItem");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SurfaceTreatmentOrder>().WithMany().HasForeignKey(record => record.SurfaceTreatmentOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.InputQuantity).HasPrecision(18, 6);
        builder.Property(record => record.InputWeight).HasPrecision(18, 6);
        builder.Property(record => record.RequiredColourCode).HasMaxLength(50);
        builder.Property(record => record.OutputQuantity).HasPrecision(18, 6);
        builder.Property(record => record.OutputWeight).HasPrecision(18, 6);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.SourceWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.OutputWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionRejection>().WithMany().HasForeignKey(record => record.ProductionRejectionId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.CoatingWeight).HasPrecision(18, 6);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
