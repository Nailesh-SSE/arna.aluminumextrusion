using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class BatchGenealogyConfiguration : IEntityTypeConfiguration<BatchGenealogy>
{
    public void Configure(EntityTypeBuilder<BatchGenealogy> builder)
    {
        builder.ToTable("BatchGenealogy");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ParentBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionBatch>().WithMany().HasForeignKey(record => record.ChildBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.GenealogyType).HasMaxLength(20);
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(record => record.ProductionOperationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Quantity).HasPrecision(18, 6);
        builder.HasOne<Uom>().WithMany().HasForeignKey(record => record.UomId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Weight).HasPrecision(18, 6);
        builder.Property(record => record.TransactionDateTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
