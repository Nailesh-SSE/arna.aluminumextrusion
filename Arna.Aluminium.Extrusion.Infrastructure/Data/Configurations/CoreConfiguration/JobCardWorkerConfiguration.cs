using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class JobCardWorkerConfiguration : IEntityTypeConfiguration<JobCardWorker>
{
    public void Configure(EntityTypeBuilder<JobCardWorker> builder)
    {
        builder.ToTable("JobCardWorker");
        builder.HasKey(e => e.Id).HasName("PK_JobCardWorker");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_JobCardWorker_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_JobCardWorker_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_JobCardWorker_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.JobCardId).IsRequired();
        builder.HasOne<JobCard>().WithMany().HasForeignKey(e => e.JobCardId).HasConstraintName("FK_JobCardWorker_JobCard").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId);
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_JobCardWorker_ProductionOperation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.UserId).IsRequired();
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.UserId).HasConstraintName("FK_JobCardWorker_User").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RoleType).IsRequired().HasMaxLength(30).HasDefaultValue("WORKER");
        builder.Property(e => e.AssignedByUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.AssignedByUserId).HasConstraintName("FK_JobCardWorker_AssignedByUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.JobCardId, e.UserId, e.ProductionOperationId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_JobCardWorker_JobCard_User_Op");
    }
}
