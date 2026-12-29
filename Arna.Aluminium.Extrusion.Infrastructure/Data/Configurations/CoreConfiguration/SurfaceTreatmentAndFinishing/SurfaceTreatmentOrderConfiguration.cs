using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class SurfaceTreatmentOrderConfiguration : IEntityTypeConfiguration<SurfaceTreatmentOrder>
{
    public void Configure(EntityTypeBuilder<SurfaceTreatmentOrder> builder)
    {
        builder.ToTable("SurfaceTreatmentOrder");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.OrderNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.OrderNo }).IsUnique();
        builder.HasOne<SalesOrder>().WithMany().HasForeignKey(record => record.SalesOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<FinishMaster>().WithMany().HasForeignKey(record => record.FinishMasterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TreatmentMaster>().WithMany().HasForeignKey(record => record.TreatmentMasterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Supplier>().WithMany().HasForeignKey(record => record.VendorSupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(record => record.ProductionOperationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
