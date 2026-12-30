using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ExtrusionRunConfiguration : IEntityTypeConfiguration<ExtrusionRun>
{
    public void Configure(EntityTypeBuilder<ExtrusionRun> builder)
    {
        builder.ToTable("ExtrusionRun");
        builder.HasKey(e => e.Id).HasName("PK_ExtrusionRun");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ExtrusionRun_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ExtrusionRun_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ExtrusionRun_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RunNo).IsRequired().HasMaxLength(40);

        builder.Property(e => e.PressMachineId).IsRequired();
        builder.HasOne<Machine>().WithMany().HasForeignKey(e => e.PressMachineId).HasConstraintName("FK_ExtrusionRun_PressMachine").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.DieId).IsRequired();
        builder.HasOne<DieMaster>().WithMany().HasForeignKey(e => e.DieId).HasConstraintName("FK_ExtrusionRun_Die").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_ExtrusionRun_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.SupervisorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.SupervisorUserId).HasConstraintName("FK_ExtrusionRun_SupervisorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_ExtrusionRun_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_ExtrusionRun_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PressBilletDiameter).HasColumnType("decimal(18,3)");
        builder.Property(e => e.BilletLengthMm).HasColumnType("decimal(18,3)");
        builder.Property(e => e.PressExitTemperature).HasColumnType("decimal(18,3)");

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.BranchId, e.RunNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_ExtrusionRun_Branch_RunNo");
    }
}
