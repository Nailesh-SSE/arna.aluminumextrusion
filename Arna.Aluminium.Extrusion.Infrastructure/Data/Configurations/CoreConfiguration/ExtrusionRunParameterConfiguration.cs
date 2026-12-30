using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ExtrusionRunParameterConfiguration : IEntityTypeConfiguration<ExtrusionRunParameter>
{
    public void Configure(EntityTypeBuilder<ExtrusionRunParameter> builder)
    {
        builder.ToTable("ExtrusionRunParameter");
        builder.HasKey(e => e.Id).HasName("PK_ExtrusionRunParameter");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ExtrusionRunParameter_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ExtrusionRunParameter_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ExtrusionRunParameter_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ExtrusionRunId).IsRequired();
        builder.HasOne<ExtrusionRun>().WithMany().HasForeignKey(e => e.ExtrusionRunId).HasConstraintName("FK_ExtrusionRunParameter_ExtrusionRun").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.UomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.UomId).HasConstraintName("FK_ExtrusionRunParameter_Uom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ParameterCode).IsRequired().HasMaxLength(50);
        builder.Property(e => e.TargetValue).HasColumnType("decimal(18,6)");
        builder.Property(e => e.ActualValue).HasColumnType("decimal(18,6)");
        builder.Property(e => e.RecordedOn).IsRequired();

        builder.Property(e => e.RecordedByUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.RecordedByUserId).HasConstraintName("FK_ExtrusionRunParameter_RecordedByUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
