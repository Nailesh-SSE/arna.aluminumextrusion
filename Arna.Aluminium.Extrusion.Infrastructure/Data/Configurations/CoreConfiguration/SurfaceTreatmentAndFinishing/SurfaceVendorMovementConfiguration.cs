using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class SurfaceVendorMovementConfiguration : IEntityTypeConfiguration<SurfaceVendorMovement>
{
    public void Configure(EntityTypeBuilder<SurfaceVendorMovement> builder)
    {
        builder.ToTable("SurfaceVendorMovement");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SurfaceTreatmentItem>().WithMany().HasForeignKey(record => record.SurfaceTreatmentItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.MovementType).HasMaxLength(20);
        builder.HasOne<SurfaceVendorMovement>().WithMany().HasForeignKey(record => record.DispatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.DocumentNo).HasMaxLength(50);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.Property(record => record.MovementDateTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
    }
}
