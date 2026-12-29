using Arna.Aluminium.Extrusion.Application.Core.Category.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Category.Queries;

public class CategoryQueryTests
{
    [Fact]
    public async Task GetAllCategoriesQuery_ShouldReturnCategoriesWithParentNames()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var parent = new Domain.Entities.Core.Category
        {
            BranchId = 1,
            CategoryCode = "PARENT-Q",
            CategoryName = "Parent Category",
            IsActive = true,
            IsDelete = false
        };
        context.Category.Add(parent);
        await context.SaveChangesAsync();

        var child = new Domain.Entities.Core.Category
        {
            BranchId = 1,
            CategoryCode = "CHILD-Q",
            CategoryName = "Child Category",
            ParentId = parent.Id,
            IsActive = true,
            IsDelete = false
        };
        context.Category.Add(child);
        await context.SaveChangesAsync();

        var handler = new GetAllCategoriesQueryHandler(context);
        var result = await handler.Handle(new GetAllCategoriesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        var childDto = result.Find(c => c.CategoryCode == "CHILD-Q");
        Assert.NotNull(childDto);
        Assert.Equal("Parent Category", childDto.ParentCategoryName);
    }

    [Fact]
    public async Task GetAllCategoriesQuery_ShouldFilterByBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.Category.AddRange(
            new Domain.Entities.Core.Category { BranchId = 1, CategoryCode = "C1", CategoryName = "Cat 1", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.Category { BranchId = 2, CategoryCode = "C2", CategoryName = "Cat 2", IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllCategoriesQueryHandler(context);
        var result = await handler.Handle(new GetAllCategoriesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, c => Assert.Equal(1, c.BranchId));
    }

    [Fact]
    public async Task GetCategoryByIdQuery_WhenFound_ShouldReturnCategoryDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var category = new Domain.Entities.Core.Category
        {
            BranchId = 1,
            CategoryCode = "CAT-BY-ID",
            CategoryName = "Direct Query Category",
            IsActive = true,
            IsDelete = false
        };
        context.Category.Add(category);
        await context.SaveChangesAsync();

        var handler = new GetCategoryByIdQueryHandler(context);
        var result = await handler.Handle(new GetCategoryByIdQuery(category.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(category.Id, result.Id);
        Assert.Equal("CAT-BY-ID", result.CategoryCode);
        Assert.Equal("Direct Query Category", result.CategoryName);
    }

    [Fact]
    public async Task GetCategoryByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deletedCat = new Domain.Entities.Core.Category
        {
            BranchId = 1,
            CategoryCode = "DEL-CAT",
            CategoryName = "Deleted Category",
            IsActive = true,
            IsDelete = true
        };
        context.Category.Add(deletedCat);
        await context.SaveChangesAsync();

        var handler = new GetCategoryByIdQueryHandler(context);
        var resultNotFound = await handler.Handle(new GetCategoryByIdQuery(9999), CancellationToken.None);
        var resultDeleted = await handler.Handle(new GetCategoryByIdQuery(deletedCat.Id), CancellationToken.None);

        Assert.Null(resultNotFound);
        Assert.Null(resultDeleted);
    }
}
