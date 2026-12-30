using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class BilletHeatingChargeConfiguration : IEntityTypeConfiguration<BilletHeatingCharge>
{
    public void Configure(EntityTypeBuilder<BilletHeatingCharge> builder)
    {
        builder.ToTable("BilletHeatingCharge");
        builder.HasKey(e => e.Id).HasName("PK_BilletHeatingCharge");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_BilletHeatingCharge_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_BilletHeatingCharge_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_BilletHeatingCharge_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ChargeNo).IsRequired().HasMaxLength(40);

        builder.Property(e => e.ProductionOrderId).IsRequired();
        builder.HasOne<ProductionOrder>().WithMany().HasForeignKey(e => e.ProductionOrderId).HasConstraintName("FK_BilletHeatingCharge_ProductionOrder").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId);
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_BilletHeatingCharge_ProductionOperation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.MaterialIssueId).IsRequired();
        builder.HasOne<MaterialIssue>().WithMany().HasForeignKey(e => e.MaterialIssueId).HasConstraintName("FK_BilletHeatingCharge_MaterialIssue").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.FurnaceMachineId).IsRequired();
        builder.HasOne<Machine>().WithMany().HasForeignKey(e => e.FurnaceMachineId).HasConstraintName("FK_BilletHeatingCharge_FurnaceMachine").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.SupervisorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.SupervisorUserId).HasConstraintName("FK_BilletHeatingCharge_SupervisorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId).IsRequired();
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_BilletHeatingCharge_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.TargetTemperature).HasColumnType("decimal(10,2)");
        builder.Property(e => e.ActualTemperature).HasColumnType("decimal(10,2)");
        builder.Property(e => e.TargetSoakTimeMinutes).HasColumnType("decimal(10,2)");
        builder.Property(e => e.ActualSoakTimeMinutes).HasColumnType("decimal(10,2)");
        builder.Property(e => e.ChargeWeight).IsRequired().HasColumnType("decimal(18,3)");

        builder.Property(e => e.ChargeWeightUomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.ChargeWeightUomId).HasConstraintName("FK_BilletHeatingCharge_Uom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_BilletHeatingCharge_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Remarks).HasMaxLength(2000);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.BranchId, e.PlantId, e.ChargeNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_BilletHeatingCharge_Branch_Plant_ChargeNo");
    }
}
