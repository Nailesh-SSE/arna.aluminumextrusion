using Arna.Aluminium.Extrusion.Application.Core.Temper.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Temper.Queries;

public class TemperQueryTests
{
    [Fact]
    public async Task GetAllTempersQuery_ShouldReturnActiveTempers()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.Temper.AddRange(
            new Domain.Entities.Core.Temper { BranchId = 1, TemperCode = "T6", TemperName = "T6 Temper", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.Temper { BranchId = 1, TemperCode = "DEL-T", TemperName = "Deleted", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllTempersQueryHandler(context);
        var result = await handler.Handle(new GetAllTempersQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, t => t.TemperCode == "T6");
        Assert.DoesNotContain(result, t => t.TemperCode == "DEL-T");
    }

    [Fact]
    public async Task GetAllTempersQuery_ShouldFilterByBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.Temper.AddRange(
            new Domain.Entities.Core.Temper { BranchId = 1, TemperCode = "T1", TemperName = "T 1", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.Temper { BranchId = 2, TemperCode = "T2", TemperName = "T 2", IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllTempersQueryHandler(context);
        var result = await handler.Handle(new GetAllTempersQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, t => Assert.Equal(1, t.BranchId));
    }

    [Fact]
    public async Task GetTemperByIdQuery_WhenFound_ShouldReturnTemperDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var entity = new Domain.Entities.Core.Temper
        {
            BranchId = 1,
            TemperCode = "T6-DIRECT",
            TemperName = "Direct Temper",
            TemperType = "Thermal",
            Description = "Standard temper description",
            IsActive = true,
            IsDelete = false
        };
        context.Temper.Add(entity);
        await context.SaveChangesAsync();

        var handler = new GetTemperByIdQueryHandler(context);
        var result = await handler.Handle(new GetTemperByIdQuery(entity.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(entity.Id, result.Id);
        Assert.Equal("T6-DIRECT", result.TemperCode);
        Assert.Equal("Direct Temper", result.TemperName);
    }

    [Fact]
    public async Task GetTemperByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deleted = new Domain.Entities.Core.Temper
        {
            BranchId = 1,
            TemperCode = "T-DEL-Q",
            TemperName = "Deleted",
            IsActive = true,
            IsDelete = true
        };
        context.Temper.Add(deleted);
        await context.SaveChangesAsync();

        var handler = new GetTemperByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetTemperByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetTemperByIdQuery(deleted.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }
}
