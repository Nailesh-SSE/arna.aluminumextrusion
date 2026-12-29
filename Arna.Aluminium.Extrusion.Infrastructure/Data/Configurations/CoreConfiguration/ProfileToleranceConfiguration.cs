using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProfileToleranceConfiguration : IEntityTypeConfiguration<ProfileTolerance>
{
    public void Configure(EntityTypeBuilder<ProfileTolerance> builder)
    {
        builder.ToTable("ProfileTolerance");

        builder.HasKey(t => t.Id).HasName("PK_ProfileTolerance");
        builder.Property(t => t.Id).ValueGeneratedOnAdd();

        builder.Property(t => t.ProfileDimensionId).IsRequired();
        builder.HasOne<ProfileDimension>()
            .WithMany()
            .HasForeignKey(t => t.ProfileDimensionId)
            .HasConstraintName("FK_ProfileTolerance_ProfileDimension")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.LowerTolerance)
            .HasColumnType("decimal(18,6)");

        builder.Property(t => t.UpperTolerance)
            .HasColumnType("decimal(18,6)");

        builder.Property(t => t.ToleranceStandard)
            .HasMaxLength(100);

        builder.Property(t => t.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(t => t.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(t => t.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(t => t.CreatedOn).IsRequired();
        builder.Property(t => t.UpdatedBy);
        builder.Property(t => t.UpdatedOn);

        builder.HasIndex(t => t.ProfileDimensionId)
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
