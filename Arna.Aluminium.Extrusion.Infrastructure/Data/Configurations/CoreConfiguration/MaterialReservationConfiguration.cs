using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MaterialReservationConfiguration : IEntityTypeConfiguration<MaterialReservation>
{
    public void Configure(EntityTypeBuilder<MaterialReservation> builder)
    {
        builder.ToTable("MaterialReservation");

        builder.HasKey(r => r.Id).HasName("PK_MaterialReservation");
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

                builder.Property(r => r.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(r => r.CompanyId)
            .HasConstraintName("FK_MaterialReservation_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(r => r.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(r => r.BranchId)
            .HasConstraintName("FK_MaterialReservation_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .HasConstraintName("FK_MaterialReservation_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.MaterialRequestItemId).IsRequired();
        builder.HasOne<MaterialRequestItem>()
            .WithMany()
            .HasForeignKey(r => r.MaterialRequestItemId)
            .HasConstraintName("FK_MaterialReservation_MaterialRequestItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.RawMaterialLotId);
        builder.HasOne<RawMaterialLot>()
            .WithMany()
            .HasForeignKey(r => r.RawMaterialLotId)
            .HasConstraintName("FK_MaterialReservation_RawMaterialLot")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.WarehouseId).IsRequired();
        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(r => r.WarehouseId)
            .HasConstraintName("FK_MaterialReservation_Warehouse")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ReservedQuantity).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(r => r.ReservedWeightKg).HasColumnType("decimal(18,6)");

        builder.Property(r => r.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(r => r.StatusId)
            .HasConstraintName("FK_MaterialReservation_Status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(r => r.CreatedBy).IsRequired();
        builder.Property(r => r.CreatedOn).IsRequired();
    }
}

