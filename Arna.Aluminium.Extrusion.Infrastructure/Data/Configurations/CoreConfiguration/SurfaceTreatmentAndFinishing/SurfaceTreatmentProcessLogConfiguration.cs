using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class SurfaceTreatmentProcessLogConfiguration : IEntityTypeConfiguration<SurfaceTreatmentProcessLog>
{
    public void Configure(EntityTypeBuilder<SurfaceTreatmentProcessLog> builder)
    {
        builder.ToTable("SurfaceTreatmentProcessLog");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SurfaceTreatmentOrder>().WithMany().HasForeignKey(record => record.SurfaceTreatmentOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Machine>().WithMany().HasForeignKey(record => record.MachineId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.SurfaceTreatmentItemId, record.SequenceNo }).IsUnique();
        builder.HasOne<TreatmentMaster>().WithMany().HasForeignKey(record => record.TreatmentMasterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.StartTime).HasPrecision(0);
        builder.Property(record => record.EndTime).HasPrecision(0);
        builder.Property(record => record.InputQuantity).HasPrecision(18, 6);
        builder.Property(record => record.OutputQuantity).HasPrecision(18, 6);
        builder.Property(record => record.InputWeight).HasPrecision(18, 6);
        builder.Property(record => record.OutputWeight).HasPrecision(18, 6);
        builder.Property(record => record.ParameterData).HasMaxLength(2000);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SurfaceTreatmentItem>().WithMany().HasForeignKey(record => record.SurfaceTreatmentItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
