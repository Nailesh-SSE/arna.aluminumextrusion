using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class QualityCheckParameterConfiguration : IEntityTypeConfiguration<QualityCheckParameter>
{
    public void Configure(EntityTypeBuilder<QualityCheckParameter> builder)
    {
        builder.ToTable("QualityCheckParameter");

        builder.HasKey(p => p.Id).HasName("PK_QualityCheckParameter");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.QualityCheckItemId).IsRequired();
        builder.HasOne<QualityCheckItem>()
            .WithMany()
            .HasForeignKey(p => p.QualityCheckItemId)
            .HasConstraintName("FK_QualityCheckParameter_QualityCheckItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ParameterName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.ExpectedSpec).HasMaxLength(100);
        builder.Property(p => p.MeasuredValue).HasMaxLength(100);
        builder.Property(p => p.IsPassed).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.Remarks).HasMaxLength(500);

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);
    }
}
