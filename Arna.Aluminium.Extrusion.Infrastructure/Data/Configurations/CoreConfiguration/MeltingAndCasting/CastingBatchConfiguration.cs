using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class CastingBatchConfiguration : IEntityTypeConfiguration<CastingBatch>
{
    public void Configure(EntityTypeBuilder<CastingBatch> builder)
    {
        builder.ToTable("CastingBatch");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.BatchNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.BranchId, record.PlantId, record.BatchNo }).IsUnique();
        builder.HasOne<Machine>().WithMany().HasForeignKey(record => record.MachineId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Alloy>().WithMany().HasForeignKey(record => record.AlloyId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Diameter).HasPrecision(18, 6);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.Property(record => record.StartTime).HasPrecision(0);
        builder.Property(record => record.EndTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<BilletCastMaster>().WithMany().HasForeignKey(record => record.BilletCastMasterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WarehouseLocation>().WithMany().HasForeignKey(record => record.WarehouseLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.OutputQuantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.OutputUomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.LossWeight).HasPrecision(18, 6);
        builder.HasOne<RawMaterialLot>().WithMany().HasForeignKey(record => record.OutputLotId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
