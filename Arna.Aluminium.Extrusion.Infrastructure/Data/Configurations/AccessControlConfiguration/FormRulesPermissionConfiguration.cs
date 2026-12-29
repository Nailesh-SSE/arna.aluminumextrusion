using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class FormRulesPermissionConfiguration : IEntityTypeConfiguration<FormRulesPermission>
{
    public void Configure(EntityTypeBuilder<FormRulesPermission> builder)
    {
        builder.ToTable("FormRulesPermission");

        builder.HasKey(frp => frp.Id)
            .HasName("PK_FormRulesPermission");

        builder.Property(frp => frp.Id)
            .ValueGeneratedOnAdd();

        builder.Property(frp => frp.FormRulesId)
            .IsRequired();

        builder.HasOne<FormBusinessRules>()
            .WithMany()
            .HasForeignKey(frp => frp.FormRulesId)
            .HasConstraintName("FK_FormRulesPermission_FormBusinessRules")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(frp => frp.FormId)
            .IsRequired();

        builder.HasOne<Forms>()
            .WithMany()
            .HasForeignKey(frp => frp.FormId)
            .HasConstraintName("FK_FormRulesPermission_Forms")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(frp => frp.RoleId)
            .IsRequired();

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(frp => frp.RoleId)
            .HasConstraintName("FK_FormRulesPermission_Role")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(frp => frp.IsAllowRules)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(frp => frp.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(frp => frp.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(frp => frp.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(frp => frp.CreatedOn)
            .IsRequired();

        builder.Property(frp => frp.UpdatedBy);

        builder.Property(frp => frp.UpdatedOn);
    }
}
