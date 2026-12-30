using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class ConfigurationConfiguration : IEntityTypeConfiguration<Configuration>
{
    public void Configure(EntityTypeBuilder<Configuration> builder)
    {
        builder.ToTable("Configuration");

        builder.HasKey(c => c.Id)
            .HasName("PK_Configuration");

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Configkey)
            .HasMaxLength(150);

        builder.Property(c => c.ConfigName)
            .HasMaxLength(150);

        builder.Property(c => c.ConfigValue)
            .HasMaxLength(500);

        builder.Property(c => c.Description)
            .HasMaxLength(500);

                builder.Property(c => c.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(c => c.CompanyId)
            .HasConstraintName("FK_Configuration_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(c => c.BranchId)
            .IsRequired(false);

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(c => c.BranchId)
            .HasConstraintName("FK_Configuration_Branch")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(c => c.CreatedOn)
            .IsRequired();

        builder.Property(c => c.UpdatedBy);

        builder.Property(c => c.UpdatedOn);
    }
}
