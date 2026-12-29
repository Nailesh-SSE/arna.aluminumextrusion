using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProfileDimensionConfiguration : IEntityTypeConfiguration<ProfileDimension>
{
    public void Configure(EntityTypeBuilder<ProfileDimension> builder)
    {
        builder.ToTable("ProfileDimension");

        builder.HasKey(d => d.Id).HasName("PK_ProfileDimension");
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.ProfileId).IsRequired();
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(d => d.ProfileId)
            .HasConstraintName("FK_ProfileDimension_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DimensionCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(d => d.DimensionName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.NominalValue)
            .IsRequired()
            .HasColumnType("decimal(18,6)");

        builder.Property(d => d.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(d => d.UomId)
            .HasConstraintName("FK_ProfileDimension_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.InspectionOrder).IsRequired().HasDefaultValue(1);
        builder.Property(d => d.IsCritical).IsRequired().HasDefaultValue(false);

        builder.Property(d => d.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(d => d.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(d => d.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(d => d.CreatedOn).IsRequired();
        builder.Property(d => d.UpdatedBy);
        builder.Property(d => d.UpdatedOn);

        builder.HasIndex(d => new { d.ProfileId, d.DimensionCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
