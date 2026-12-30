using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class FinishMasterConfiguration : IEntityTypeConfiguration<FinishMaster>
{
    public void Configure(EntityTypeBuilder<FinishMaster> builder)
    {
        builder.ToTable("FinishMaster");

        builder.HasKey(f => f.Id).HasName("PK_FinishMaster");
        builder.Property(f => f.Id).ValueGeneratedOnAdd();

                builder.Property(f => f.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(f => f.CompanyId)
            .HasConstraintName("FK_FinishMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(f => f.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(f => f.BranchId)
            .HasConstraintName("FK_FinishMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(f => f.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(f => f.PlantId)
            .HasConstraintName("FK_FinishMaster_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(f => f.FinishCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(f => f.FinishName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.FinishCategory)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(f => f.Description)
            .HasMaxLength(500);

        builder.Property(f => f.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(f => f.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(f => f.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(f => f.CreatedOn).IsRequired();
        builder.Property(f => f.UpdatedBy);
        builder.Property(f => f.UpdatedOn);

        builder.HasIndex(f => new { f.BranchId, f.FinishCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
