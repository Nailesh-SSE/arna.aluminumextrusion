using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class DieTrialConfiguration : IEntityTypeConfiguration<DieTrial>
{
    public void Configure(EntityTypeBuilder<DieTrial> builder)
    {
        builder.ToTable("DieTrial");

        builder.HasKey(d => d.Id).HasName("PK_DieTrial");
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.TrialNo)
            .IsRequired()
            .HasMaxLength(50);

                builder.Property(d => d.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(d => d.CompanyId)
            .HasConstraintName("FK_DieTrial_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(d => d.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(d => d.BranchId)
            .HasConstraintName("FK_DieTrial_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(d => d.PlantId)
            .HasConstraintName("FK_DieTrial_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DieId);
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(d => d.DieId)
            .HasConstraintName("FK_DieTrial_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DiePreparationId).IsRequired();
        builder.HasOne<DiePreparation>()
            .WithMany()
            .HasForeignKey(d => d.DiePreparationId)
            .HasConstraintName("FK_DieTrial_DiePreparation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.TechnicalFeasibilityReviewId);
        builder.HasOne<TechnicalFeasibilityReview>()
            .WithMany()
            .HasForeignKey(d => d.TechnicalFeasibilityReviewId)
            .HasConstraintName("FK_DieTrial_TechnicalFeasibilityReview")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.LocationId);
        builder.HasOne<WarehouseLocation>()
            .WithMany()
            .HasForeignKey(d => d.LocationId)
            .HasConstraintName("FK_DieTrial_WarehouseLocation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.TrialDate)
            .IsRequired();

        builder.Property(d => d.PerformedByUserId).IsRequired();
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(d => d.PerformedByUserId)
            .HasConstraintName("FK_DieTrial_PerformedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.ResultStatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(d => d.ResultStatusId)
            .HasConstraintName("FK_DieTrial_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.RetestOfDieTrialId);
        builder.HasOne<DieTrial>()
            .WithMany()
            .HasForeignKey(d => d.RetestOfDieTrialId)
            .HasConstraintName("FK_DieTrial_RetestOfDieTrial")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.CorrectionRequired)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.DirectPreparationRequired)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.RemakeRequired)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.ReasonCodeId);
        builder.HasOne<ReasonCode>()
            .WithMany()
            .HasForeignKey(d => d.ReasonCodeId)
            .HasConstraintName("FK_DieTrial_ReasonCode")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.AttachmentData)
            .HasColumnType("nvarchar(max)");

        builder.Property(d => d.Remarks)
            .HasMaxLength(2000);

        builder.Property(d => d.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(d => d.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(d => d.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(d => d.CreatedOn).IsRequired();
        builder.Property(d => d.UpdatedBy);
        builder.Property(d => d.UpdatedOn);

        builder.HasIndex(d => new { d.BranchId, d.TrialNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
