using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class TemperConfiguration : IEntityTypeConfiguration<Temper>
{
    public void Configure(EntityTypeBuilder<Temper> builder)
    {
        builder.ToTable("Temper");

        builder.HasKey(t => t.Id).HasName("PK_Temper");
        builder.Property(t => t.Id).ValueGeneratedOnAdd();

                builder.Property(t => t.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(t => t.CompanyId)
            .HasConstraintName("FK_Temper_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(t => t.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(t => t.BranchId)
            .HasConstraintName("FK_Temper_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.TemperCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(t => t.TemperName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.TemperType)
            .HasMaxLength(50);

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        builder.Property(t => t.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(t => t.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(t => t.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(t => t.CreatedOn).IsRequired();
        builder.Property(t => t.UpdatedBy);
        builder.Property(t => t.UpdatedOn);

        builder.HasIndex(t => new { t.BranchId, t.TemperCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
