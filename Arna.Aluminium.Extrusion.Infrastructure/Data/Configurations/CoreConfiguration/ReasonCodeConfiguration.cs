using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ReasonCodeConfiguration : IEntityTypeConfiguration<ReasonCode>
{
    public void Configure(EntityTypeBuilder<ReasonCode> builder)
    {
        builder.ToTable("ReasonCode");

        builder.HasKey(r => r.Id).HasName("PK_ReasonCode");
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

                builder.Property(r => r.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(r => r.CompanyId)
            .HasConstraintName("FK_ReasonCode_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(r => r.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(r => r.BranchId)
            .HasConstraintName("FK_ReasonCode_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.PlantId);
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .HasConstraintName("FK_ReasonCode_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ReasonType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.Code)
            .HasColumnName("ReasonCode")
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(r => r.ReasonName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Description)
            .HasMaxLength(500);

        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(r => r.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(r => r.CreatedOn).IsRequired();
        builder.Property(r => r.UpdatedBy);
        builder.Property(r => r.UpdatedOn);

        builder.HasIndex(r => new { r.BranchId, r.PlantId, r.Code })
            .HasFilter("[IsDelete] = 0");
    }
}
