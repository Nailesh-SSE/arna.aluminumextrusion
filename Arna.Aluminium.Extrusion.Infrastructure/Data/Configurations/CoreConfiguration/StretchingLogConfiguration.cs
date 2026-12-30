using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class StretchingLogConfiguration : IEntityTypeConfiguration<StretchingLog>
{
    public void Configure(EntityTypeBuilder<StretchingLog> builder)
    {
        builder.ToTable("StretchingLog");
        builder.HasKey(e => e.Id).HasName("PK_StretchingLog");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_StretchingLog_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_StretchingLog_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_StretchingLog_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ExtrusionRunId).IsRequired();
        builder.HasOne<ExtrusionRun>().WithMany().HasForeignKey(e => e.ExtrusionRunId).HasConstraintName("FK_StretchingLog_ExtrusionRun").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.MachineId).IsRequired();
        builder.HasOne<Machine>().WithMany().HasForeignKey(e => e.MachineId).HasConstraintName("FK_StretchingLog_Machine").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_StretchingLog_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId).IsRequired();
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_StretchingLog_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.InputLengthMm).HasColumnType("decimal(18,3)");
        builder.Property(e => e.OutputLengthMm).HasColumnType("decimal(18,3)");
        builder.Property(e => e.StretchPercent).HasColumnType("decimal(9,4)");
        builder.Property(e => e.InputWeight).HasColumnType("decimal(18,6)");
        builder.Property(e => e.OutputWeight).HasColumnType("decimal(18,6)");

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
