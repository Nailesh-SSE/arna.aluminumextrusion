using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class FormBusinessRulesConfiguration : IEntityTypeConfiguration<FormBusinessRules>
{
    public void Configure(EntityTypeBuilder<FormBusinessRules> builder)
    {
        builder.ToTable("FormBusinessRules");

        builder.HasKey(fbr => fbr.Id)
            .HasName("PK_FormBusinessRules");

        builder.Property(fbr => fbr.Id)
            .ValueGeneratedOnAdd();

        builder.Property(fbr => fbr.FormId)
            .IsRequired();

        builder.HasOne<Forms>()
            .WithMany()
            .HasForeignKey(fbr => fbr.FormId)
            .HasConstraintName("FK_FormBusinessRules_Forms")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(fbr => fbr.Rules)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(fbr => fbr.RulesCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(fbr => fbr.RulesValue)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(fbr => fbr.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(fbr => fbr.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(fbr => fbr.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(fbr => fbr.CreatedOn)
            .IsRequired();

        builder.Property(fbr => fbr.UpdatedBy);

        builder.Property(fbr => fbr.UpdatedOn);
    }
}
