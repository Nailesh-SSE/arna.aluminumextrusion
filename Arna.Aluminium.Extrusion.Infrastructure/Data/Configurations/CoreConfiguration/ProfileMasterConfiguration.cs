using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProfileMasterConfiguration : IEntityTypeConfiguration<ProfileMaster>
{
    public void Configure(EntityTypeBuilder<ProfileMaster> builder)
    {
        builder.ToTable("ProfileMaster");

        builder.HasKey(p => p.Id).HasName("PK_ProfileMaster");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

                builder.Property(p => p.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .HasConstraintName("FK_ProfileMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(p => p.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(p => p.BranchId)
            .HasConstraintName("FK_ProfileMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(p => p.ItemId)
            .HasConstraintName("FK_ProfileMaster_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ProfileCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.ProfileName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.DrawingNumber)
            .HasMaxLength(100);

        builder.Property(p => p.DrawingImage)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(p => p.AlloyId).IsRequired();
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(p => p.AlloyId)
            .HasConstraintName("FK_ProfileMaster_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.TemperId);
        builder.HasOne<Temper>()
            .WithMany()
            .HasForeignKey(p => p.TemperId)
            .HasConstraintName("FK_ProfileMaster_Temper")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.NominalWeightPerMeterKg)
            .HasColumnType("decimal(18,6)");

        builder.Property(p => p.StandardLengthMm)
            .HasColumnType("decimal(18,3)");

        builder.Property(p => p.IsCustomProfile)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);

        builder.HasIndex(p => new { p.BranchId, p.ProfileCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
