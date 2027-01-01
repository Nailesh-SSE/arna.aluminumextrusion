using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class StatusMasterConfiguration : IEntityTypeConfiguration<StatusMaster>
{
    public void Configure(EntityTypeBuilder<StatusMaster> builder)
    {
        builder.ToTable("StatusMaster");

        builder.HasKey(s => s.Id).HasName("PK_StatusMaster");
        builder.Property(s => s.Id).ValueGeneratedOnAdd();

                builder.Property(s => s.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(s => s.CompanyId)
            .HasConstraintName("FK_StatusMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(s => s.BranchId)
            .IsRequired(false);
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(s => s.BranchId)
            .HasConstraintName("FK_StatusMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.Property(s => s.StatusCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.StatusName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.StatusGroup)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Description)
            .HasMaxLength(500);

        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(s => s.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(s => s.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(s => s.CreatedOn).IsRequired();
        builder.Property(s => s.UpdatedBy);
        builder.Property(s => s.UpdatedOn);

        builder.HasIndex(s => new { s.BranchId, s.StatusGroup, s.StatusCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
