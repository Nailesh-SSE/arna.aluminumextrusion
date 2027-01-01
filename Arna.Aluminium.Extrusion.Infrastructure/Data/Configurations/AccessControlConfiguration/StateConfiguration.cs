using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class StateConfiguration : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> builder)
    {
        builder.ToTable("State");

        builder.HasKey(s => s.Id)
            .HasName("PK_State");

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

                builder.Property(s => s.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(s => s.CompanyId)
            .HasConstraintName("FK_State_Company")
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(s => s.BranchId)
            .IsRequired(false);

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(s => s.BranchId)
            .HasConstraintName("FK_State_Branch")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.Property(s => s.CountryCode)
            .IsRequired()
            .HasMaxLength(2)
            .HasDefaultValue("IN");

        builder.Property(s => s.StateCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(s => s.StateName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(s => s.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(s => s.CreatedOn)
            .IsRequired();

        builder.Property(s => s.UpdatedBy);

        builder.Property(s => s.UpdatedOn);

        // Unique index: BranchId + StateCode (ignoring soft-deleted)
        builder.HasIndex(s => new { s.BranchId, s.StateCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
