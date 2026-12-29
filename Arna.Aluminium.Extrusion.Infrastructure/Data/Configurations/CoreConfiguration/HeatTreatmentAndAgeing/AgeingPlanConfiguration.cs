using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class AgeingPlanConfiguration : IEntityTypeConfiguration<AgeingPlan>
{
    public void Configure(EntityTypeBuilder<AgeingPlan> builder)
    {
        builder.ToTable("AgeingPlan");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PlanNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.BranchId, record.PlantId, record.PlanNo }).IsUnique();
        builder.HasOne<ProfileMaster>().WithMany().HasForeignKey(record => record.ProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Temper>().WithMany().HasForeignKey(record => record.TemperId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MachineProcessMapping>().WithMany().HasForeignKey(record => record.MachineProcessMappingId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TargetTemperature).HasPrecision(18, 3);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.AgeingType).HasMaxLength(30);
        builder.Property(record => record.RampRate).HasPrecision(18, 6);
        builder.Property(record => record.CoolingMethod).HasMaxLength(50);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
