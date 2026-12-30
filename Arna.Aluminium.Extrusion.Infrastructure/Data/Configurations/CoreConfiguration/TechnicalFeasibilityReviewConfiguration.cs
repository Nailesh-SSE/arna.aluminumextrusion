using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class TechnicalFeasibilityReviewConfiguration : IEntityTypeConfiguration<TechnicalFeasibilityReview>
{
    public void Configure(EntityTypeBuilder<TechnicalFeasibilityReview> builder)
    {
        builder.ToTable("TechnicalFeasibilityReview");

        builder.HasKey(t => t.Id).HasName("PK_TechnicalFeasibilityReview");
        builder.Property(t => t.Id).ValueGeneratedOnAdd();

                builder.Property(t => t.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(t => t.CompanyId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(t => t.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(t => t.BranchId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(t => t.PlantId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.SalesOrderItemId).IsRequired();
        builder.HasOne<SalesOrderItem>()
            .WithMany()
            .HasForeignKey(t => t.SalesOrderItemId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_SalesOrderItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.ReviewNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.ReviewedByEmployeeId).IsRequired();
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(t => t.ReviewedByEmployeeId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_Users")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.ReviewDate).IsRequired();

        builder.Property(t => t.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(t => t.StatusId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.TechnicalReport)
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.RequiredAlloyId);
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(t => t.RequiredAlloyId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.RequiredTemperId);
        builder.HasOne<Temper>()
            .WithMany()
            .HasForeignKey(t => t.RequiredTemperId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_Temper")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.RequiredDieId);
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(t => t.RequiredDieId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.RequiredBOMId);
        builder.HasOne<BillOfMaterial>()
            .WithMany()
            .HasForeignKey(t => t.RequiredBOMId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_BOM")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.RequiredProcessRouteId);
        builder.HasOne<ProcessRouteMaster>()
            .WithMany()
            .HasForeignKey(t => t.RequiredProcessRouteId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_ProcessRouteMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.RequiredFinishMasterId);
        builder.HasOne<FinishMaster>()
            .WithMany()
            .HasForeignKey(t => t.RequiredFinishMasterId)
            .HasConstraintName("FK_TechnicalFeasibilityReview_FinishMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.NewCustomProfileRequired)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.NewCustomDieRequired)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.Remarks)
            .HasMaxLength(2000);

        builder.Property(t => t.ReportDocumentPath)
            .HasMaxLength(500);

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(t => t.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.CreatedBy).IsRequired();
        builder.Property(t => t.CreatedOn).IsRequired();

        builder.HasIndex(t => new { t.BranchId, t.ReviewNo }, "UQ_TechnicalFeasibilityReview_Branch_ReviewNo")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
