using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MachineProcessMappingConfiguration : IEntityTypeConfiguration<MachineProcessMapping>
{
    public void Configure(EntityTypeBuilder<MachineProcessMapping> builder)
    {
        builder.ToTable("MachineProcessMapping");

        builder.HasKey(m => m.Id).HasName("PK_MachineProcessMapping");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

                builder.Property(m => m.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(m => m.CompanyId)
            .HasConstraintName("FK_MachineProcessMapping_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(m => m.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(m => m.BranchId)
            .HasConstraintName("FK_MachineProcessMapping_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.MachineId).IsRequired();
        builder.HasOne<Machine>()
            .WithMany()
            .HasForeignKey(m => m.MachineId)
            .HasConstraintName("FK_MachineProcessMapping_Machine")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.ProcessId).IsRequired();
        builder.HasOne<ProcessMaster>()
            .WithMany()
            .HasForeignKey(m => m.ProcessId)
            .HasConstraintName("FK_MachineProcessMapping_Process")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IsDefaultProcess).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(m => m.CreatedOn).IsRequired();
        builder.Property(m => m.UpdatedBy);
        builder.Property(m => m.UpdatedOn);

        builder.HasIndex(m => new { m.MachineId, m.ProcessId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
