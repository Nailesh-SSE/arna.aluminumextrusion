using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MachineConfiguration : IEntityTypeConfiguration<Machine>
{
    public void Configure(EntityTypeBuilder<Machine> builder)
    {
        builder.ToTable("Machine");

        builder.HasKey(m => m.Id).HasName("PK_Machine");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

                builder.Property(m => m.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(m => m.CompanyId)
            .HasConstraintName("FK_Machine_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(m => m.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(m => m.BranchId)
            .HasConstraintName("FK_Machine_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(m => m.PlantId)
            .HasConstraintName("FK_Machine_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.MachineTypeId).IsRequired();
        builder.HasOne<MachineType>()
            .WithMany()
            .HasForeignKey(m => m.MachineTypeId)
            .HasConstraintName("FK_Machine_MachineType")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.MachineCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.MachineName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.ImageUrl)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(m => m.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(m => m.StatusId)
            .HasConstraintName("FK_Machine_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(m => m.CreatedOn).IsRequired();
        builder.Property(m => m.UpdatedBy);
        builder.Property(m => m.UpdatedOn);

        builder.HasIndex(m => new { m.PlantId, m.MachineCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
