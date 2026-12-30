using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProcessMasterConfiguration : IEntityTypeConfiguration<ProcessMaster>
{
    public void Configure(EntityTypeBuilder<ProcessMaster> builder)
    {
        builder.ToTable("ProcessMaster");

        builder.HasKey(p => p.Id).HasName("PK_ProcessMaster");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

                builder.Property(p => p.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .HasConstraintName("FK_ProcessMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(p => p.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(p => p.BranchId)
            .HasConstraintName("FK_ProcessMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.ProcessCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.ProcessName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.ProcessCategory)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.IsQualityRelevant).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.IsWipStage).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);

        builder.HasIndex(p => new { p.BranchId, p.ProcessCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
