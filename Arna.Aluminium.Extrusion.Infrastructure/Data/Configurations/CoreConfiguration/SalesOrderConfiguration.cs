using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class SalesOrderConfiguration : IEntityTypeConfiguration<SalesOrder>
{
    public void Configure(EntityTypeBuilder<SalesOrder> builder)
    {
        builder.ToTable("SalesOrder");

        builder.HasKey(o => o.Id).HasName("PK_SalesOrder");
        builder.Property(o => o.Id).ValueGeneratedOnAdd();

                builder.Property(o => o.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(o => o.CompanyId)
            .HasConstraintName("FK_SalesOrder_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(o => o.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(o => o.BranchId)
            .HasConstraintName("FK_SalesOrder_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(o => o.PlantId)
            .HasConstraintName("FK_SalesOrder_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.OrderNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.CustomerId).IsRequired();
        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .HasConstraintName("FK_SalesOrder_Customer")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.ShipToAddressId).IsRequired();
        builder.HasOne<CustomerDeliveryAddress>()
            .WithMany()
            .HasForeignKey(o => o.ShipToAddressId)
            .HasConstraintName("FK_SalesOrder_ShipToAddress")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.CustomerPONo)
            .HasMaxLength(100);

        builder.Property(o => o.OrderDate)
            .IsRequired();

        builder.Property(o => o.RequiredDeliveryDate);

        builder.Property(o => o.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(o => o.StatusId)
            .HasConstraintName("FK_SalesOrder_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.Remarks)
            .HasMaxLength(1000);

        builder.Property(o => o.CustomerPODate);
        builder.Property(o => o.PaymentTerms).HasMaxLength(100);
        builder.Property(o => o.DeliveryTerms).HasMaxLength(100);
        builder.Property(o => o.TolerancePercent).HasColumnType("decimal(5,2)");
        builder.Property(o => o.SubTotal).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(o => o.TaxAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(o => o.GrandTotal).HasColumnType("decimal(18,2)").HasDefaultValue(0);

        builder.Property(o => o.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(o => o.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(o => o.CreatedBy).IsRequired();
        builder.Property(o => o.CreatedOn).IsRequired();

        builder.HasIndex(o => new { o.BranchId, o.OrderNo }, "UQ_SalesOrder_Branch_OrderNo")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
