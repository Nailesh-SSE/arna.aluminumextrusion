using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class DiePreparationConfiguration : IEntityTypeConfiguration<DiePreparation>
{
    public void Configure(EntityTypeBuilder<DiePreparation> builder)
    {
        builder.ToTable("DiePreparation");

        builder.HasKey(d => d.Id).HasName("PK_DiePreparation");
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

                builder.Property(d => d.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(d => d.CompanyId)
            .HasConstraintName("FK_DiePreparation_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(d => d.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(d => d.BranchId)
            .HasConstraintName("FK_DiePreparation_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(d => d.PlantId)
            .HasConstraintName("FK_DiePreparation_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DieId).IsRequired();
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(d => d.DieId)
            .HasConstraintName("FK_DiePreparation_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.PreparationNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.PreparedByUserId).IsRequired();
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(d => d.PreparedByUserId)
            .HasConstraintName("FK_DiePreparation_PreparedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.WorkDescription)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(d => d.StartDate)
            .IsRequired();

        builder.Property(d => d.EndDate);

        builder.Property(d => d.PreparationType)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(d => d.ProofReference)
            .HasMaxLength(500);

        builder.Property(d => d.BreakdownReason)
            .HasMaxLength(2000);

        builder.Property(d => d.DieType)
            .HasMaxLength(50);

        builder.Property(d => d.CavityCount)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(d => d.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(d => d.StatusId)
            .HasConstraintName("FK_DiePreparation_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(d => d.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(d => d.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(d => d.CreatedOn).IsRequired();
        builder.Property(d => d.UpdatedBy);
        builder.Property(d => d.UpdatedOn);

        builder.HasIndex(d => new { d.BranchId, d.PreparationNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
