using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class DieBluePrintsConfiguration : IEntityTypeConfiguration<DieBluePrints>
{
    public void Configure(EntityTypeBuilder<DieBluePrints> builder)
    {
        builder.ToTable("DieBluePrints");

        builder.HasKey(d => d.Id).HasName("PK_DieBluePrints");
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.DevelopmentNo)
            .IsRequired()
            .HasMaxLength(50);

                builder.Property(d => d.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(d => d.CompanyId)
            .HasConstraintName("FK_DieBluePrints_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(d => d.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(d => d.BranchId)
            .HasConstraintName("FK_DieBluePrints_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(d => d.PlantId)
            .HasConstraintName("FK_DieBluePrints_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DieBluePrintsImage)
            .HasColumnType("nvarchar(max)");

        builder.Property(d => d.DieBluePrintsDocument)
            .HasColumnType("nvarchar(max)");

        builder.Property(d => d.TechnicalFeasibilityReviewId).IsRequired();
        builder.HasOne<TechnicalFeasibilityReview>()
            .WithMany()
            .HasForeignKey(d => d.TechnicalFeasibilityReviewId)
            .HasConstraintName("FK_DieBluePrints_TechnicalFeasibilityReview")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.ProfileId).IsRequired();
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(d => d.ProfileId)
            .HasConstraintName("FK_DieBluePrints_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DieId);
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(d => d.DieId)
            .HasConstraintName("FK_DieBluePrints_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DevelopmentType)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(d => d.RequestedByUserId).IsRequired();
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(d => d.RequestedByUserId)
            .HasConstraintName("FK_DieBluePrints_RequestedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(d => d.StatusId)
            .HasConstraintName("FK_DieBluePrints_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.RequiredDate)
            .HasColumnType("date");

        builder.Property(d => d.Remarks)
            .HasMaxLength(2000);

        builder.Property(d => d.RequestedCorrection)
            .HasColumnType("nvarchar(max)");

        builder.Property(d => d.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(d => d.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(d => d.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(d => d.CreatedOn).IsRequired();
        builder.Property(d => d.UpdatedBy);
        builder.Property(d => d.UpdatedOn);

        builder.HasIndex(d => new { d.BranchId, d.DevelopmentNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
