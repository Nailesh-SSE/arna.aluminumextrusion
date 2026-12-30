using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class JobCardConfiguration : IEntityTypeConfiguration<JobCard>
{
    public void Configure(EntityTypeBuilder<JobCard> builder)
    {
        builder.ToTable("JobCard");
        builder.HasKey(e => e.Id).HasName("PK_JobCard");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_JobCard_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_JobCard_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_JobCard_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOrderId).IsRequired();
        builder.HasOne<ProductionOrder>().WithMany().HasForeignKey(e => e.ProductionOrderId).HasConstraintName("FK_JobCard_ProductionOrder").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.JobCardNo).IsRequired().HasMaxLength(40);

        builder.Property(e => e.AssignedUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.AssignedUserId).HasConstraintName("FK_JobCard_AssignedUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.SupervisorUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.SupervisorUserId).HasConstraintName("FK_JobCard_SupervisorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.TeamHeadUserId);
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.TeamHeadUserId).HasConstraintName("FK_JobCard_TeamHeadUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_JobCard_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.BranchId, e.JobCardNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_JobCard_Branch_JobCardNo");
    }
}
