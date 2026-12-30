using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MachineTypeConfiguration : IEntityTypeConfiguration<MachineType>
{
    public void Configure(EntityTypeBuilder<MachineType> builder)
    {
        builder.ToTable("MachineType");

        builder.HasKey(m => m.Id).HasName("PK_MachineType");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

                builder.Property(m => m.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(m => m.CompanyId)
            .HasConstraintName("FK_MachineType_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(m => m.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(m => m.BranchId)
            .HasConstraintName("FK_MachineType_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.MachineTypeCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(m => m.MachineTypeName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Description)
            .HasMaxLength(500);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(m => m.CreatedOn).IsRequired();
        builder.Property(m => m.UpdatedBy);
        builder.Property(m => m.UpdatedOn);

        builder.HasIndex(m => new { m.BranchId, m.MachineTypeCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
