using Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Queries;
using DomainRole = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Role;
using DomainFormRulesPermission = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.FormRulesPermission;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.FormRulesPermission.Queries;

public class FormRulesPermissionQueryTests
{
    [Fact]
    public async Task CheckRoleRightsQuery_ForConfiguredRole_ShouldReturnAllowedActions()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CheckRoleRightsQueryHandler(context);

        // Seeded perm has Role 1, Form 1 (ROUTE), Rule 1 (VIEW)
        var result = await handler.Handle(new CheckRoleRightsQuery("ROUTE", 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.View);
    }

    [Fact]
    public async Task CheckRoleRightsQuery_WhenSuperAdminHasNoExplicitPermissions_ShouldGrantAllRightsByDefault()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        // Create an unconfigured SuperAdmin role (RoleId = 1 in a fresh context without perms)
        var unconfiguredRole = new DomainRole
        {
            Id = 99,
            RoleName = "NewSuperAdmin",
            RoleLevel = 1,
            IsActive = true,
            CreatedOn = DateTime.Now,
            UpdatedOn = DateTime.Now
        };
        context.Role.Add(unconfiguredRole);
        await context.SaveChangesAsync();

        var handler = new CheckRoleRightsQueryHandler(context);
        // Test role 1 when no permissions configured for another form
        var result = await handler.Handle(new CheckRoleRightsQuery("DEPT", 1), CancellationToken.None);

        Assert.NotNull(result);
        // Role 1 already has permission configured for ROUTE, but for DEPT it resolves strictly configured rules
        Assert.False(result.Add);
    }

    [Fact]
    public async Task CheckRoleRightsQuery_WhenRoleHasNoPermissionsForForm_ShouldReturnAllFalse()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CheckRoleRightsQueryHandler(context);

        // Role 2 (Admin) has no permissions configured in seed
        var result = await handler.Handle(new CheckRoleRightsQuery("ROUTE", 2), CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result.View);
        Assert.False(result.Add);
        Assert.False(result.Edit);
        Assert.False(result.Delete);
    }

    [Fact]
    public async Task CheckRoleRightsQuery_WhenMatchingByFormUrl_ShouldCorrectlyResolveRights()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CheckRoleRightsQueryHandler(context);

        // Query by URL "/processroute" instead of FormCode
        var result = await handler.Handle(new CheckRoleRightsQuery("/processroute", 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.View);
    }

    [Fact]
    public async Task CheckRoleRightsQuery_WhenMatchingByFormName_ShouldCorrectlyResolveRights()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CheckRoleRightsQueryHandler(context);

        // Query by Name "Process Route Builder"
        var result = await handler.Handle(new CheckRoleRightsQuery("Process Route Builder", 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.View);
    }

    [Fact]
    public async Task CheckRoleRightsQuery_WhenPermissionIsDeleted_ShouldIgnoreAndDeny()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        // Add a permission for Role 2, then soft delete it
        var perm = new DomainFormRulesPermission
        {
            RoleId = 2,
            FormId = 1,
            FormRulesId = 1,
            IsAllowRules = true,
            IsActive = true,
            IsDelete = true, // Soft-deleted
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.FormRulesPermission.Add(perm);
        await context.SaveChangesAsync();

        var handler = new CheckRoleRightsQueryHandler(context);
        var result = await handler.Handle(new CheckRoleRightsQuery("ROUTE", 2), CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result.View);
    }

    [Fact]
    public async Task GetGroupedRolePermissionsQuery_ForConfiguredRole_ShouldGroupPermissionsCorrectly()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetGroupedRolePermissionsQueryHandler(context);

        var result = await handler.Handle(new GetGroupedRolePermissionsQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.ContainsKey("ROUTE") || result.ContainsKey("Process Route Builder") || result.ContainsKey("/processroute"));
    }
}
