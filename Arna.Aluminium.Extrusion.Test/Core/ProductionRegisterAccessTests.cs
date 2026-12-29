using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Core.ProductionRegisters;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Domain.Enums;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core;

public sealed class ProductionRegisterAccessTests
{
    [Theory]
    [InlineData(701, true, "[1]", true)]
    [InlineData(999, true, "[1]", false)]
    [InlineData(701, false, "[1]", false)]
    [InlineData(701, true, "[2]", false)]
    public async Task ReceiptQueue_RequiresMembershipAndPermission_AndShowsOnlyOutstandingAssignedWork(
        int authenticatedUser, bool grantReceipt, string assignedPlants, bool expectedAccess)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.Company.Add(new Company { Id = 70 });
        var branch = await context.Branch.FindAsync(1);
        branch!.CompanyId = 70;
        context.Users.Add(new Users { Id = 701, IsLoginAllowed = true });
        context.Role.Add(new Role { Id = 72, BranchId = 1 });
        context.UsersInRole.Add(new UsersInRole { UserId = 701, RoleId = 72, BranchId = 1,
            CompanyId = 70, AccessScope = AccessScope.Plant, PlantIds = assignedPlants });
        context.Forms.Add(new Forms { Id = 73, FormUrl = "/production/registers/8" });
        context.FormBusinessRules.Add(new FormBusinessRules { Id = 74, FormId = 73, RulesCode = "RECEIVE" });
        context.FormRulesPermission.Add(new FormRulesPermission { RoleId = 72, FormId = 73, FormRulesId = 74, IsAllowRules = grantReceipt });
        context.StatusMaster.Add(new Domain.Entities.Core.StatusMaster { Id = 75, BranchId = 1, StatusGroup = "WIP_TRANSFER", StatusCode = "DISPATCHED" });
        context.ProductionOperationOperator.Add(new ProductionOperationOperator { BranchId = 1, PlantId = 1, UserId = 701, ProductionOperationId = 901 });
        foreach (int operationId in new[] { 901, 902 })
            context.WIPTransfer.Add(new WIPTransfer { Id = operationId, CompanyId = 70, BranchId = 1, PlantId = 1,
                TransferNo = $"T-{operationId}", StatusId = 75, ToProductionOperationId = operationId, TransferQuantity = 600 });
        context.WIPTransferReceipt.Add(new WIPTransferReceipt { CompanyId = 70, BranchId = 1, PlantId = 1,
            WIPTransferId = 901, ReceivedQuantity = 500 });
        await context.SaveChangesAsync();

        var result = await new GetMyTransferReceiptsHandler(context, new SelectedContext())
            .Handle(new GetMyTransferReceiptsQuery(authenticatedUser, 0), CancellationToken.None);
        Assert.Equal(expectedAccess, result.IsSuccess);
        if (!expectedAccess) { Assert.Null(result.Data); return; }
        var task = Assert.Single(result.Data!);
        Assert.Equal(901, task.TransferId);
        Assert.Equal(100m, task.OutstandingQuantity);
    }

    private sealed class SelectedContext : ICurrentUserService
    {
        public int UserId => 701;
        public int CompanyId => 70;
        public int BranchId => 1;
        public int PlantId => 1;
        public int RoleId => 72;
        public bool IsGlobal => false;
        public bool IsCompanyScoped => false;
        public IReadOnlyList<int> AllowedBranchIds => [1];
        public IReadOnlyList<int> AllowedPlantIds => [1];
    }
}
