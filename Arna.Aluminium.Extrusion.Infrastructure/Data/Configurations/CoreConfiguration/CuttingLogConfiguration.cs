using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class CuttingLogConfiguration : IEntityTypeConfiguration<CuttingLog>
{
    public void Configure(EntityTypeBuilder<CuttingLog> builder)
    {
        builder.ToTable("CuttingLog");
        builder.HasKey(e => e.Id).HasName("PK_CuttingLog");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_CuttingLog_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_CuttingLog_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_CuttingLog_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_CuttingLog_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.MachineId).IsRequired();
        builder.HasOne<Machine>().WithMany().HasForeignKey(e => e.MachineId).HasConstraintName("FK_CuttingLog_Machine").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_CuttingLog_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RequiredLengthMm).HasColumnType("decimal(18,3)");
        builder.Property(e => e.Remarks).HasMaxLength(1000);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
