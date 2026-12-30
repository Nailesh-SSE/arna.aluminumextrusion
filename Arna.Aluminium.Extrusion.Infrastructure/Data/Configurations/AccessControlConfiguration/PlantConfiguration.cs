using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class PlantConfiguration : IEntityTypeConfiguration<Plant>
{
    public void Configure(EntityTypeBuilder<Plant> builder)
    {
        builder.ToTable("Plant");

        builder.HasKey(p => p.Id)
            .HasName("PK_Plant");

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.CompanyId);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .HasConstraintName("FK_Plant_Company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.BranchId)
            .IsRequired();

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(p => p.BranchId)
            .HasConstraintName("FK_Plant_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.PlantCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.PlantName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Address1)
            .HasMaxLength(250);

        builder.Property(p => p.StateId);

        builder.HasOne<State>()
            .WithMany()
            .HasForeignKey(p => p.StateId)
            .HasConstraintName("FK_Plant_State")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.City)
            .HasMaxLength(100);

        builder.Property(p => p.Pincode)
            .HasMaxLength(15);

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(p => p.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(p => p.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(p => p.CreatedOn)
            .IsRequired();

        builder.Property(p => p.UpdatedBy);

        builder.Property(p => p.UpdatedOn);

        // Unique index: BranchId + PlantCode (ignoring soft-deleted)
        builder.HasIndex(p => new { p.BranchId, p.PlantCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
