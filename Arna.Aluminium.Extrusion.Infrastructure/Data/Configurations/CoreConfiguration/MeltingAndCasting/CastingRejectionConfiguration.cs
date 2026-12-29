using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class CastingRejectionConfiguration : IEntityTypeConfiguration<CastingRejection>
{
    public void Configure(EntityTypeBuilder<CastingRejection> builder)
    {
        builder.ToTable("CastingRejection");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CastingBatch>().WithMany().HasForeignKey(record => record.CastingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReasonCode>().WithMany().HasForeignKey(record => record.ReasonCodeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RejectionWeight).HasPrecision(18, 6);
        builder.Property(record => record.RejectionDate).HasPrecision(0);
    }
}
