using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class JobCardOperationConfiguration : IEntityTypeConfiguration<JobCardOperation>
{
    public void Configure(EntityTypeBuilder<JobCardOperation> builder)
    {
        builder.ToTable("JobCardOperation");
        builder.HasKey(e => e.Id).HasName("PK_JobCardOperation");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.JobCardId).IsRequired();
        builder.HasOne<JobCard>().WithMany().HasForeignKey(e => e.JobCardId).HasConstraintName("FK_JobCardOperation_JobCard").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_JobCardOperation_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_JobCardOperation_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.JobCardId, e.ProductionOperationId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_JobCardOperation_JobCardId_OperationId");
    }
}
