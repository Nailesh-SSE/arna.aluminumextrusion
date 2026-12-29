using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.EntityFrameworkCore;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using CompanyEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public static class DownstreamTestDb
{
    public const int Company1Id = 10;
    public const int Company2Id = 20;
    public const int Branch1Id = 1;
    public const int Branch2Id = 2;
    public const int InactiveBranchId = 3;
    public const int Plant1Id = 1;
    public const int Plant2Id = 2;
    public const int InactivePlantId = 3;
    public const int User1Id = 1;
    public const int User2Id = 2;

    public static ApplicationDbContext Create(string prefix = "M8_13")
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid():N}")
            .Options;

        var ctx = new ApplicationDbContext(opts);

        ctx.Company.AddRange(
            new CompanyEntity { Id = Company1Id, CompanyCode = "CO1", CompanyName = "Company 1", IsActive = true, IsDelete = false },
            new CompanyEntity { Id = Company2Id, CompanyCode = "CO2", CompanyName = "Company 2", IsActive = true, IsDelete = false });

        ctx.Branch.AddRange(
            new BranchEntity { Id = Branch1Id, CompanyId = Company1Id, Name = "Branch 1", IsActive = true, IsDelete = false },
            new BranchEntity { Id = Branch2Id, CompanyId = Company2Id, Name = "Branch 2", IsActive = true, IsDelete = false },
            new BranchEntity { Id = InactiveBranchId, CompanyId = Company1Id, Name = "Inactive Branch", IsActive = false, IsDelete = false });

        ctx.Plant.AddRange(
            new PlantEntity { Id = Plant1Id, BranchId = Branch1Id, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false },
            new PlantEntity { Id = Plant2Id, BranchId = Branch2Id, PlantCode = "P2", PlantName = "Plant 2", IsActive = true, IsDelete = false },
            new PlantEntity { Id = InactivePlantId, BranchId = Branch1Id, PlantCode = "P3", PlantName = "Inactive Plant", IsActive = false, IsDelete = false });

        ctx.SaveChanges();
        return ctx;
    }
}
