using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class CastingChemicalCompositionConfiguration : IEntityTypeConfiguration<CastingChemicalComposition>
{
    public void Configure(EntityTypeBuilder<CastingChemicalComposition> builder)
    {
        builder.ToTable("CastingChemicalComposition");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CastingBatch>().WithMany().HasForeignKey(record => record.CastingBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.SampleNo).HasMaxLength(30);
        builder.HasIndex(record => new { record.CastingBatchId, record.SampleNo, record.ChemicalKey }).IsUnique();
        builder.Property(record => record.ChemicalKey).HasMaxLength(50);
        builder.Property(record => record.ChemicalValue).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.LowerLimit).HasPrecision(18, 6);
        builder.Property(record => record.UpperLimit).HasPrecision(18, 6);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.TestedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TestedOn).HasPrecision(0);
    }
}
