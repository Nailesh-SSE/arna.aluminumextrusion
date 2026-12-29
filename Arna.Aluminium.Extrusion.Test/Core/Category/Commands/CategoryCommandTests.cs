using Arna.Aluminium.Extrusion.Application.Core.Category.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.Category.Commands;

public class CategoryCommandTests
{
    [Fact]
    public async Task CreateCategory_RootCategory_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCategoryCommandHandler(context);

        var dto = new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "RAW-MAT",
            CategoryName = "Raw Materials",
            CategoryImage = "/images/raw.png",
            ParentId = null,
            IsActive = true
        };

        var result = await handler.Handle(new CreateCategoryCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.Category.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("RAW-MAT", saved.CategoryCode);
        Assert.Null(saved.ParentId);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateCategory_WithValidParentInSameBranch_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCategoryCommandHandler(context);

        var rootRes = await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "ROOT",
            CategoryName = "Root Category"
        }), CancellationToken.None);

        var childRes = await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CHILD",
            CategoryName = "Child Subcategory",
            ParentId = rootRes.Data
        }), CancellationToken.None);

        Assert.True(childRes.IsSuccess);
        var child = await context.Category.FindAsync(childRes.Data);
        Assert.NotNull(child);
        Assert.Equal(rootRes.Data, child.ParentId);
    }

    [Fact]
    public async Task CreateCategory_WithNonExistentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCategoryCommandHandler(context);

        var result = await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 9999,
            CategoryCode = "CAT-NO-COMP",
            CategoryName = "No Branch Cat"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected branch does not exist", result.Message);
    }

    [Fact]
    public async Task CreateCategory_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCategoryCommandHandler(context);

        await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "DUP-CAT",
            CategoryName = "First"
        }), CancellationToken.None);

        var result = await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "DUP-CAT",
            CategoryName = "Duplicate"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task CreateCategory_WithNonExistentParent_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCategoryCommandHandler(context);

        var result = await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "ORPHAN",
            CategoryName = "Orphan Category",
            ParentId = 9999
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("parent category does not exist", result.Message);
    }

    [Fact]
    public async Task CreateCategory_WithParentInDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        // Create parent in Branch 2
        var comp2Parent = new Domain.Entities.Core.Category
        {
            BranchId = 2,
            CategoryCode = "COMP2-PARENT",
            CategoryName = "Branch 2 Parent",
            IsActive = true,
            IsDelete = false
        };
        context.Category.Add(comp2Parent);
        await context.SaveChangesAsync();

        var handler = new CreateCategoryCommandHandler(context);
        var result = await handler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1, // Branch 1
            CategoryCode = "CROSS-COMP",
            CategoryName = "Cross Branch Child",
            ParentId = comp2Parent.Id // Belongs to Branch 2
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("same branch", result.Message);
    }

    [Fact]
    public async Task UpdateCategory_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);
        var res = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "HARDWARE",
            CategoryName = "Hardware"
        }), CancellationToken.None);

        var updateHandler = new UpdateCategoryCommandHandler(context);
        var updateRes = await updateHandler.Handle(new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = res.Data,
            BranchId = 1,
            CategoryCode = "HARDWARE-V2",
            CategoryName = "Hardware & Accessories",
            CategoryImage = "/img/hw.png",
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.Category.FindAsync(res.Data);
        Assert.NotNull(updated);
        Assert.Equal("HARDWARE-V2", updated.CategoryCode);
        Assert.Equal("Hardware & Accessories", updated.CategoryName);
    }

    [Fact]
    public async Task UpdateCategory_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateCategoryCommandHandler(context);

        var result = await updateHandler.Handle(new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = 9999,
            BranchId = 1,
            CategoryCode = "NON-EXIST",
            CategoryName = "None"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Category not found", result.Message);
    }

    [Fact]
    public async Task UpdateCategory_SelfParenting_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);
        var res = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "SELF-P",
            CategoryName = "Self Parent Category"
        }), CancellationToken.None);

        var updateHandler = new UpdateCategoryCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = res.Data,
            BranchId = 1,
            CategoryCode = "SELF-P",
            CategoryName = "Self Parent Category",
            ParentId = res.Data // Self as parent!
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("its own parent", result.Message);
    }

    [Fact]
    public async Task UpdateCategory_CircularReference_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);

        // A is parent of B
        var resA = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CAT-A",
            CategoryName = "Category A"
        }), CancellationToken.None);

        var resB = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CAT-B",
            CategoryName = "Category B",
            ParentId = resA.Data
        }), CancellationToken.None);

        // Making B the parent of A should trigger cycle detection!
        var updateHandler = new UpdateCategoryCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = resA.Data,
            BranchId = 1,
            CategoryCode = "CAT-A",
            CategoryName = "Category A",
            ParentId = resB.Data
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("cycle", result.Message);
    }

    [Fact]
    public async Task DeleteCategory_WhenHasChildren_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);

        var parentRes = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "P-CAT",
            CategoryName = "Parent Category"
        }), CancellationToken.None);

        await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "C-CAT",
            CategoryName = "Child Category",
            ParentId = parentRes.Data
        }), CancellationToken.None);

        var deleteHandler = new DeleteCategoryCommandHandler(context);
        var result = await deleteHandler.Handle(new DeleteCategoryCommand(parentRes.Data), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("child categories", result.Message);
    }

    [Fact]
    public async Task DeleteCategory_WhenHasItemsAssigned_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);

        var catRes = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CAT-WITH-ITEMS",
            CategoryName = "Category With Items"
        }), CancellationToken.None);

        context.ItemMaster.Add(new ItemMasterEntity
        {
            BranchId = 1,
            ItemCode = "ITEM-LINKED",
            ItemName = "Linked Item",
            CategoryId = catRes.Data,
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteCategoryCommandHandler(context);
        var result = await deleteHandler.Handle(new DeleteCategoryCommand(catRes.Data), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("active Items are assigned to it", result.Message);
    }

    [Fact]
    public async Task DeleteCategory_WhenLeafAndUnused_ShouldSoftDeleteSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);

        var catRes = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CAT-LEAF",
            CategoryName = "Leaf Category"
        }), CancellationToken.None);

        var deleteHandler = new DeleteCategoryCommandHandler(context);
        var result = await deleteHandler.Handle(new DeleteCategoryCommand(catRes.Data), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.Category.FindAsync(catRes.Data);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }

    [Fact]
    public async Task UpdateCategory_WithDuplicateCodeOfAnotherCategory_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);

        var res1 = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CAT-CODE-1",
            CategoryName = "Category 1"
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CAT-CODE-2",
            CategoryName = "Category 2"
        }), CancellationToken.None);

        var updateHandler = new UpdateCategoryCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = res2.Data,
            BranchId = 1,
            CategoryCode = "CAT-CODE-1", // Duplicate!
            CategoryName = "Category 2 Renamed"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateCategory_WithParentInDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateCategoryCommandHandler(context);

        var childRes = await createHandler.Handle(new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "CHILD-CAT",
            CategoryName = "Child Cat"
        }), CancellationToken.None);

        var comp2Parent = new Domain.Entities.Core.Category
        {
            BranchId = 2,
            CategoryCode = "COMP2-P",
            CategoryName = "Branch 2 Parent",
            IsActive = true,
            IsDelete = false
        };
        context.Category.Add(comp2Parent);
        await context.SaveChangesAsync();

        var updateHandler = new UpdateCategoryCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = childRes.Data,
            BranchId = 1,
            CategoryCode = "CHILD-CAT",
            CategoryName = "Child Cat",
            ParentId = comp2Parent.Id // Different branch
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("same branch", result.Message);
    }
}
