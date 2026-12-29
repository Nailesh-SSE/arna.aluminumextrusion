using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class ReworkResultConfiguration : IEntityTypeConfiguration<ReworkResult>
{
    public void Configure(EntityTypeBuilder<ReworkResult> builder)
    {
        builder.ToTable("ReworkResult");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReworkOrder>().WithMany().HasForeignKey(record => record.ReworkOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.CompletionDate).HasPrecision(0);
        builder.Property(record => record.GoodQuantity).HasPrecision(18, 6);
        builder.Property(record => record.RejectedQuantity).HasPrecision(18, 6);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.CompletedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.GoodWeight).HasPrecision(18, 6);
        builder.Property(record => record.RejectedWeight).HasPrecision(18, 6);
        builder.HasOne<WIPBatch>().WithMany().HasForeignKey(record => record.OutputWIPBatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionRejection>().WithMany().HasForeignKey(record => record.ProductionRejectionId).OnDelete(DeleteBehavior.Restrict);
    }
}
