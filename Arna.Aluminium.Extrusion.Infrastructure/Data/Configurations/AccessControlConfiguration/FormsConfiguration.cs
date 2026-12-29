using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.AccessControlConfiguration;

public class FormsConfiguration : IEntityTypeConfiguration<Forms>
{
    public void Configure(EntityTypeBuilder<Forms> builder)
    {
        builder.ToTable("Forms");

        builder.HasKey(f => f.Id)
            .HasName("PK_Forms");

        builder.Property(f => f.Id)
            .ValueGeneratedOnAdd();

        builder.Property(f => f.FormCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(f => f.FormCode)
            .IsUnique()
            .HasFilter("[IsDelete] = 0");

        builder.Property(f => f.FormName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(f => f.ParentId)
            .IsRequired(false);

        builder.Property(f => f.FormUrl)
            .HasMaxLength(200);

        builder.Property(f => f.MenuIconClass)
            .HasMaxLength(100);

        builder.Property(f => f.ShowInMenu)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(f => f.IsAddEdit)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(f => f.IsView)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(f => f.DisplayIndex)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(f => f.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(f => f.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(f => f.CreatedBy)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(f => f.CreatedOn)
            .IsRequired();

        builder.Property(f => f.UpdatedBy);

        builder.Property(f => f.UpdatedOn);
    }
}
