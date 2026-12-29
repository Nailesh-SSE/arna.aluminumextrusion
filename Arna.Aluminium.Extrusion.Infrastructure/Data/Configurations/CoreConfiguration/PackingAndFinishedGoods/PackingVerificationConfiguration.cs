using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingVerificationConfiguration : IEntityTypeConfiguration<PackingVerification>
{
    public void Configure(EntityTypeBuilder<PackingVerification> builder)
    {
        builder.ToTable("PackingVerification");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Bundle>().WithMany().HasForeignKey(record => record.BundleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.VerifiedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.VerifiedOn).HasPrecision(0);
        builder.Property(record => record.ResultStatus).HasMaxLength(20);
        builder.Property(record => record.VerifiedQuantity).HasPrecision(18, 6);
        builder.Property(record => record.VerifiedWeight).HasPrecision(18, 6);
    }
}
