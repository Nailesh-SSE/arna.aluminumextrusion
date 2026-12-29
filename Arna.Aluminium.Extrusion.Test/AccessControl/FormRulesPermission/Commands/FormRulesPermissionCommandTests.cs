using Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.FormRulesPermission.Commands;

public class FormRulesPermissionCommandTests
{
    [Fact]
    public async Task SaveFormPermission_WithValidMatrix_ShouldPersistPermissions()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new SaveFormPermissionCommandHandler(context);

        var dto = new SaveFormPermissionDto
        {
            RoleId = 2,
            SessionId = 1,
            FormRules = new Dictionary<string, Dictionary<string, bool>>
            {
                {
                    "1", // Form 1: ROUTE
                    new Dictionary<string, bool>
                    {
                        { "1", true }, // Rule 1: VIEW
                        { "2", true }  // Rule 2: ADD
                    }
                }
            }
        };

        var result = await handler.Handle(new SaveFormPermissionCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var permissions = await context.FormRulesPermission
            .Where(p => p.RoleId == 2 && p.FormId == 1 && !p.IsDelete)
            .ToListAsync();

        Assert.Equal(2, permissions.Count);
        Assert.All(permissions, p => Assert.True(p.IsAllowRules));
    }

    [Fact]
    public async Task SaveFormPermission_WhenTogglingExistingPermissionToFalse_ShouldUpdateIsAllowRules()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new SaveFormPermissionCommandHandler(context);

        // Role 1 already has Rule 1 allowed in seed data. Revoke it by setting to false.
        var dto = new SaveFormPermissionDto
        {
            RoleId = 1,
            SessionId = 1,
            FormRules = new Dictionary<string, Dictionary<string, bool>>
            {
                {
                    "1", // Form 1: ROUTE
                    new Dictionary<string, bool>
                    {
                        { "1", false } // Revoke VIEW permission
                    }
                }
            }
        };

        var result = await handler.Handle(new SaveFormPermissionCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var perm = await context.FormRulesPermission
            .FirstOrDefaultAsync(p => p.RoleId == 1 && p.FormId == 1 && p.FormRulesId == 1);

        Assert.NotNull(perm);
        Assert.False(perm.IsAllowRules);
    }

    [Fact]
    public async Task SaveFormPermission_WhenPassingFormCodeAndRuleCode_ShouldResolveAndPersist()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new SaveFormPermissionCommandHandler(context);

        // Use FormCode "ROUTE" and RulesCode "ADD" instead of numeric IDs
        var dto = new SaveFormPermissionDto
        {
            RoleId = 2,
            SessionId = 1,
            FormRules = new Dictionary<string, Dictionary<string, bool>>
            {
                {
                    "ROUTE",
                    new Dictionary<string, bool>
                    {
                        { "ADD", true }
                    }
                }
            }
        };

        var result = await handler.Handle(new SaveFormPermissionCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var perm = await context.FormRulesPermission
            .FirstOrDefaultAsync(p => p.RoleId == 2 && p.FormId == 1 && p.FormRulesId == 2);

        Assert.NotNull(perm);
        Assert.True(perm.IsAllowRules);
    }
}
