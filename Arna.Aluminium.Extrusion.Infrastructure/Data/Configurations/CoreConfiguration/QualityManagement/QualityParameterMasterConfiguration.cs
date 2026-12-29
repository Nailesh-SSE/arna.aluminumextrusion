using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class QualityParameterMasterConfiguration : IEntityTypeConfiguration<QualityParameterMaster>
{
    public void Configure(EntityTypeBuilder<QualityParameterMaster> builder)
    {
        builder.ToTable("QualityParameterMaster");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ParameterCode).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.ParameterCode }).IsUnique();
        builder.Property(record => record.ParameterName).HasMaxLength(150);
        builder.Property(record => record.ParameterType).HasMaxLength(30);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.DefaultUomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Description).HasMaxLength(500);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
