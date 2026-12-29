using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class MeltingBatchConfiguration : IEntityTypeConfiguration<MeltingBatch>
{
    public void Configure(EntityTypeBuilder<MeltingBatch> builder)
    {
        builder.ToTable("MeltingBatch");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Machine>().WithMany().HasForeignKey(record => record.MachineId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Code).HasMaxLength(50);
        builder.HasIndex(record => new { record.BranchId, record.PlantId, record.Code }).IsUnique();
        builder.Property(record => record.HeatNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.BranchId, record.HeatNo }).IsUnique();
        builder.HasOne<Alloy>().WithMany().HasForeignKey(record => record.TargetAlloyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Alloy>().WithMany().HasForeignKey(record => record.ActualAlloyId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.StartTime).HasPrecision(0);
        builder.Property(record => record.EndTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.SupervisorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TotalInputWeight).HasPrecision(18, 6);
        builder.Property(record => record.TotalOutputWeight).HasPrecision(18, 6);
        builder.Property(record => record.RejectedWeight).HasPrecision(18, 6);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
