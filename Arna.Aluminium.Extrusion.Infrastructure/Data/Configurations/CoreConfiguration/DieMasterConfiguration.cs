using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class DieMasterConfiguration : IEntityTypeConfiguration<DieMaster>
{
    public void Configure(EntityTypeBuilder<DieMaster> builder)
    {
        builder.ToTable("DieMaster");

        builder.HasKey(d => d.Id).HasName("PK_DieMaster");
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

                builder.Property(d => d.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(d => d.CompanyId)
            .HasConstraintName("FK_DieMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(d => d.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(d => d.BranchId)
            .HasConstraintName("FK_DieMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(d => d.PlantId)
            .HasConstraintName("FK_DieMaster_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DieCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.DieName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.ProfileId).IsRequired();
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(d => d.ProfileId)
            .HasConstraintName("FK_DieMaster_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DieType)
            .HasMaxLength(50);

        builder.Property(d => d.CavityCount)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(d => d.IsCustomDie)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(d => d.StatusId)
            .HasConstraintName("FK_DieMaster_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.LocationId);
        builder.HasOne<WarehouseLocation>()
            .WithMany()
            .HasForeignKey(d => d.LocationId)
            .HasConstraintName("FK_DieMaster_WarehouseLocation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.SupplierId);
        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(d => d.SupplierId)
            .HasConstraintName("FK_DieMaster_Supplier")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.IsQaVerified)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.BreakdownReason)
            .HasMaxLength(2000);

        builder.Property(d => d.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(d => d.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(d => d.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(d => d.CreatedOn).IsRequired();
        builder.Property(d => d.UpdatedBy);
        builder.Property(d => d.UpdatedOn);

        builder.HasIndex(d => new { d.BranchId, d.DieCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
