using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branch");

        builder.HasKey(c => c.Id)
            .HasName("PK_Branch");

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Email)
            .HasMaxLength(254);

        builder.Property(c => c.PhoneNo)
            .HasMaxLength(30);

        builder.Property(c => c.Address1)
            .HasMaxLength(250);

        builder.Property(c => c.Address2)
            .HasMaxLength(250);

        builder.Property(c => c.StateId);

        builder.HasOne<State>()
            .WithMany()
            .HasForeignKey(c => c.StateId)
            .HasConstraintName("FK_Branch_State")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.City)
            .HasMaxLength(100);

        builder.Property(c => c.Pincode)
            .HasMaxLength(15);

        builder.Property(c => c.GSTNo)
            .HasMaxLength(50);

        builder.Property(c => c.Logo)
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.CompanyId);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(c => c.CompanyId)
            .HasConstraintName("FK_Branch_Company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.CompanyId, c.IsDelete, c.IsActive });

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(c => c.CreatedOn)
            .IsRequired();

        builder.Property(c => c.UpdatedBy);

        builder.Property(c => c.UpdatedOn);
    }
}
