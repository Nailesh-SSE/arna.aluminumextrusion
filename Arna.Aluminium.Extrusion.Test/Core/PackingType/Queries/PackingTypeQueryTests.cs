using Arna.Aluminium.Extrusion.Application.Core.PackingType.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingType.Queries;

public class PackingTypeQueryTests
{
    [Fact]
    public async Task GetAllPackingTypesQuery_ShouldReturnActivePackingTypes()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.PackingType.AddRange(
            new Domain.Entities.Core.PackingType { BranchId = 1, PackingTypeCode = "PKG-BOX", PackingTypeName = "Box Packing", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.PackingType { BranchId = 1, PackingTypeCode = "PKG-DEL", PackingTypeName = "Deleted Packing", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllPackingTypesQueryHandler(context);
        var result = await handler.Handle(new GetAllPackingTypesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, p => p.PackingTypeCode == "PKG-BOX");
        Assert.DoesNotContain(result, p => p.PackingTypeCode == "PKG-DEL");
    }

    [Fact]
    public async Task GetAllPackingTypesQuery_ShouldFilterByBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.PackingType.AddRange(
            new Domain.Entities.Core.PackingType { BranchId = 1, PackingTypeCode = "P1", PackingTypeName = "P 1", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.PackingType { BranchId = 2, PackingTypeCode = "P2", PackingTypeName = "P 2", IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllPackingTypesQueryHandler(context);
        var result = await handler.Handle(new GetAllPackingTypesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, p => Assert.Equal(1, p.BranchId));
    }

    [Fact]
    public async Task GetPackingTypeByIdQuery_WhenFound_ShouldReturnPackingTypeDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var entity = new Domain.Entities.Core.PackingType
        {
            BranchId = 1,
            PackingTypeCode = "PKG-BY-ID",
            PackingTypeName = "Direct Query Packing",
            Description = "Standard pallet packaging",
            IsActive = true,
            IsDelete = false
        };
        context.PackingType.Add(entity);
        await context.SaveChangesAsync();

        var handler = new GetPackingTypeByIdQueryHandler(context);
        var result = await handler.Handle(new GetPackingTypeByIdQuery(entity.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(entity.Id, result.Id);
        Assert.Equal("PKG-BY-ID", result.PackingTypeCode);
        Assert.Equal("Direct Query Packing", result.PackingTypeName);
    }

    [Fact]
    public async Task GetPackingTypeByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deleted = new Domain.Entities.Core.PackingType
        {
            BranchId = 1,
            PackingTypeCode = "PKG-DEL-Q",
            PackingTypeName = "Deleted",
            IsActive = true,
            IsDelete = true
        };
        context.PackingType.Add(deleted);
        await context.SaveChangesAsync();

        var handler = new GetPackingTypeByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetPackingTypeByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetPackingTypeByIdQuery(deleted.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }
}
