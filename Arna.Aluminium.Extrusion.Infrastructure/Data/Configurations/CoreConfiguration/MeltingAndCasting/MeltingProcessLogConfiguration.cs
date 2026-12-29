using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class MeltingProcessLogConfiguration : IEntityTypeConfiguration<MeltingProcessLog>
{
    public void Configure(EntityTypeBuilder<MeltingProcessLog> builder)
    {
        builder.ToTable("MeltingProcessLog");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MeltingBatch>().WithMany().HasForeignKey(record => record.MeltingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(record => record.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.StartTime).HasPrecision(0);
        builder.Property(record => record.EndTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
