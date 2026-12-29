using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class FinishTreatmentMappingConfiguration : IEntityTypeConfiguration<FinishTreatmentMapping>
{
    public void Configure(EntityTypeBuilder<FinishTreatmentMapping> builder)
    {
        builder.ToTable("FinishTreatmentMapping");

        builder.HasKey(m => m.Id).HasName("PK_FinishTreatmentMapping");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

        builder.Property(m => m.FinishMasterId).IsRequired();
        builder.HasOne<FinishMaster>()
            .WithMany()
            .HasForeignKey(m => m.FinishMasterId)
            .HasConstraintName("FK_FinishTreatmentMapping_FinishMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.SequenceNo).IsRequired();

        builder.Property(m => m.TreatmentMasterId).IsRequired();
        builder.HasOne<TreatmentMaster>()
            .WithMany()
            .HasForeignKey(m => m.TreatmentMasterId)
            .HasConstraintName("FK_FinishTreatmentMapping_TreatmentMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.StepDescription)
            .HasMaxLength(500);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(m => m.CreatedOn).IsRequired();
        builder.Property(m => m.UpdatedBy);
        builder.Property(m => m.UpdatedOn);

        builder.HasIndex(m => new { m.FinishMasterId, m.SequenceNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
