using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class BarcodeLabelConfiguration : IEntityTypeConfiguration<BarcodeLabel>
{
    public void Configure(EntityTypeBuilder<BarcodeLabel> builder)
    {
        builder.ToTable("BarcodeLabel");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.BarcodeType).HasMaxLength(20);
        builder.Property(record => record.BarcodeValue).HasMaxLength(200);
        builder.Property(record => record.EntityType).HasMaxLength(30);
        builder.Property(record => record.LabelType).HasMaxLength(30);
        builder.Property(record => record.PrintedOn).HasPrecision(0);
        builder.Property(record => record.PrintStatus).HasMaxLength(20);
        builder.Property(record => record.EntityReferenceNo).HasMaxLength(100);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
