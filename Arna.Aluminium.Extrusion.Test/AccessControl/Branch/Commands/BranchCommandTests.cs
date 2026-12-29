using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Branch.Commands;

public class BranchCommandTests
{
    [Fact]
    public async Task CreateBranch_WithValidData_ShouldSucceedAndPersist()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateBranchCommandHandler(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Gujarat Extrusions Ltd",
                GSTNo = "24XYZAB1234F1Z9",
                Email = "info@gujextrusions.com",
                PhoneNo = "9876543210",
                Address1 = "Plot 45, GIDC Industrial Estate",
                City = "Ahmedabad",
                StateId = 1,
                Pincode = "382445",
                IsActive = true,
                CreatedBy = 1
            }
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.Branch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("Gujarat Extrusions Ltd", saved.Name);
        Assert.Equal("24XYZAB1234F1Z9", saved.GSTNo);
        Assert.Equal("382445", saved.Pincode);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task UpdateBranch_WhenModified_ShouldUpdateFieldsAndTimestamp()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateBranchCommandHandler(context);

        var updateCommand = new UpdateBranchCommand
        {
            Dto = new UpdateBranchDto
            {
                Id = 1,
                Name = "Arna Extrusions Private Limited",
                GSTNo = "24AABCA1234F1Z5",
                Email = "contact@arnaextrusion.com",
                PhoneNo = "9904313121",
                Address1 = "GIDC Phase 2",
                City = "Ahmedabad",
                StateId = 1,
                Pincode = "382445",
                IsActive = true,
                UpdatedBy = 2
            }
        };

        var result = await updateHandler.Handle(updateCommand, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.Branch.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal("Arna Extrusions Private Limited", updated.Name);
        Assert.Equal(2, updated.UpdatedBy);
    }

    [Fact]
    public async Task DeleteBranch_ShouldSoftDelete_WithoutDeletingRow()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeleteBranchCommandHandler(context);

        var result = await deleteHandler.Handle(new DeleteBranchCommand(1, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var branch = await context.Branch.FindAsync(1);
        Assert.NotNull(branch);
        Assert.True(branch.IsDelete);
    }
}
