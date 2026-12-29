using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class MeltingOutputConfiguration : IEntityTypeConfiguration<MeltingOutput>
{
    public void Configure(EntityTypeBuilder<MeltingOutput> builder)
    {
        builder.ToTable("MeltingOutput");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MeltingBatch>().WithMany().HasForeignKey(record => record.MeltingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.OutputType).HasMaxLength(30);
        builder.HasOne<CastingBatch>().WithMany().HasForeignKey(record => record.CastingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ItemMaster>().WithMany().HasForeignKey(record => record.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.Property(record => record.OutputDateTime).HasPrecision(0);
        builder.HasOne<ReasonCode>().WithMany().HasForeignKey(record => record.ReasonCodeId).OnDelete(DeleteBehavior.Restrict);
    }
}
