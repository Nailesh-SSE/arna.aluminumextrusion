using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class PackingOrderConfiguration : IEntityTypeConfiguration<PackingOrder>
{
    public void Configure(EntityTypeBuilder<PackingOrder> builder)
    {
        builder.ToTable("PackingOrder");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.PackingOrderNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.PlantId, record.PackingOrderNo }).IsUnique();
        builder.HasOne<SalesOrder>().WithMany().HasForeignKey(record => record.SalesOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionOrder>().WithMany().HasForeignKey(record => record.ProductionOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(record => new { record.PlantId, record.RequestKey }).IsUnique();
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
