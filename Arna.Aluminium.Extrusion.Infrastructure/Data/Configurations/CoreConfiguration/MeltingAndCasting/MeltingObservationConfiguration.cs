using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class MeltingObservationConfiguration : IEntityTypeConfiguration<MeltingObservation>
{
    public void Configure(EntityTypeBuilder<MeltingObservation> builder)
    {
        builder.ToTable("MeltingObservation");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MeltingBatch>().WithMany().HasForeignKey(record => record.MeltingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ObservationCode).HasMaxLength(50);
        builder.Property(record => record.ObservationValue).HasMaxLength(200);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ObservedAt).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.ObservedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
