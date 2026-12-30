using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class InwardReturnConfiguration : IEntityTypeConfiguration<InwardReturn>
{
    public void Configure(EntityTypeBuilder<InwardReturn> builder)
    {
        builder.ToTable("InwardReturn");

        builder.HasKey(r => r.Id).HasName("PK_InwardReturn");
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

                builder.Property(r => r.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(r => r.CompanyId)
            .HasConstraintName("FK_InwardReturn_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(r => r.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(r => r.BranchId)
            .HasConstraintName("FK_InwardReturn_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .HasConstraintName("FK_InwardReturn_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ReturnNo).IsRequired().HasMaxLength(50);
        builder.Property(r => r.ReturnType).IsRequired().HasMaxLength(30);

        builder.Property(r => r.QualityCheckId);
        builder.HasOne<QualityCheck>()
            .WithMany()
            .HasForeignKey(r => r.QualityCheckId)
            .HasConstraintName("FK_InwardReturn_QualityCheck")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.SupplierId).IsRequired();
        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(r => r.SupplierId)
            .HasConstraintName("FK_InwardReturn_Supplier")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ReturnDate).IsRequired();
        builder.Property(r => r.DispatchedDate);
        builder.Property(r => r.VehicleNumber).HasMaxLength(30);
        builder.Property(r => r.GatePassNo).HasMaxLength(50);

        builder.Property(r => r.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(r => r.StatusId)
            .HasConstraintName("FK_InwardReturn_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ApprovedByUserId);
        builder.HasOne<Users>()
            .WithMany()
            .HasForeignKey(r => r.ApprovedByUserId)
            .HasConstraintName("FK_InwardReturn_ApprovedByUser")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.Remarks).HasMaxLength(1000);

        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(r => r.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(r => r.CreatedOn).IsRequired();
        builder.Property(r => r.UpdatedBy);
        builder.Property(r => r.UpdatedOn);

        builder.HasIndex(r => new { r.BranchId, r.ReturnNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_InwardReturn_Branch_ReturnNo");
    }
}
