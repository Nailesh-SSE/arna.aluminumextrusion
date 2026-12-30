using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class QualityCheckConfiguration : IEntityTypeConfiguration<QualityCheck>
{
    public void Configure(EntityTypeBuilder<QualityCheck> builder)
    {
        builder.ToTable("InwardQualityCheck");

        builder.HasKey(q => q.Id).HasName("PK_QualityCheck");
        builder.Property(q => q.Id).ValueGeneratedOnAdd();

                builder.Property(q => q.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(q => q.CompanyId)
            .HasConstraintName("FK_QualityCheck_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(q => q.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(q => q.BranchId)
            .HasConstraintName("FK_QualityCheck_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(q => q.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(q => q.PlantId)
            .HasConstraintName("FK_QualityCheck_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(q => q.CheckNo).IsRequired().HasMaxLength(50);
        builder.Property(q => q.CheckType).IsRequired().HasMaxLength(30);

        builder.Property(q => q.GoodsReceiptId);
        builder.HasOne<GoodsReceipt>()
            .WithMany()
            .HasForeignKey(q => q.GoodsReceiptId)
            .HasConstraintName("FK_QualityCheck_GoodsReceipt")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(q => q.DiePreparationId);
        builder.HasOne<DiePreparation>()
            .WithMany()
            .HasForeignKey(q => q.DiePreparationId)
            .HasConstraintName("FK_QualityCheck_DiePreparation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(q => q.InspectorUserId);
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(q => q.InspectorUserId)
            .HasConstraintName("FK_QualityCheck_InspectorUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(q => q.CheckDate).IsRequired();
        builder.Property(q => q.InspectedDate);

        builder.Property(q => q.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(q => q.StatusId)
            .HasConstraintName("FK_QualityCheck_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(q => q.IsConditionalApproval).IsRequired().HasDefaultValue(false);
        builder.Property(q => q.CertificateNo).HasMaxLength(100);
        builder.Property(q => q.AttachmentData).HasColumnType("nvarchar(max)");
        builder.Property(q => q.Remarks).HasMaxLength(2000);

        builder.Property(q => q.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(q => q.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(q => q.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(q => q.CreatedOn).IsRequired();
        builder.Property(q => q.UpdatedBy);
        builder.Property(q => q.UpdatedOn);

        builder.HasIndex(q => new { q.BranchId, q.CheckNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_QualityCheck_Branch_CheckNo");

        builder.HasIndex(q => new { q.BranchId, q.PlantId, q.StatusId, q.CheckType })
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("IX_QualityCheck_Scope_Status");
    }
}
