using Arna.Aluminium.Extrusion.Application.Core.Supplier.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using SupplierEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Supplier;

namespace Arna.Aluminium.Extrusion.Test.Core.SupplierTests.Queries;

public class SupplierQueryTests
{
    [Fact]
    public async Task GetAllSuppliers_ShouldOnlyReturnActiveAndNonDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.Supplier.AddRange(
            new SupplierEntity { BranchId = 1, SupplierCode = "SUP-ACT-1", SupplierName = "Active 1", IsActive = true, IsDelete = false },
            new SupplierEntity { BranchId = 1, SupplierCode = "SUP-INACT", SupplierName = "Inactive", IsActive = false, IsDelete = false },
            new SupplierEntity { BranchId = 1, SupplierCode = "SUP-DEL", SupplierName = "Deleted", IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllSuppliersQueryHandler(context);
        var result = await handler.Handle(new GetAllSuppliersQuery(1), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("SUP-ACT-1", result[0].SupplierCode);
    }

    [Fact]
    public async Task GetSupplierById_WhenActive_ReturnsSupplier()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var supplier = new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-BYID-1",
            SupplierName = "Search Me",
            IsActive = true,
            IsDelete = false
        };
        context.Supplier.Add(supplier);
        await context.SaveChangesAsync();

        var handler = new GetSupplierByIdQueryHandler(context);
        var result = await handler.Handle(new GetSupplierByIdQuery(supplier.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("SUP-BYID-1", result.SupplierCode);
    }

    [Fact]
    public async Task GetSupplierById_WhenDeleted_ReturnsNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var supplier = new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-DEL-2",
            SupplierName = "Ghost Supplier",
            IsActive = false,
            IsDelete = true
        };
        context.Supplier.Add(supplier);
        await context.SaveChangesAsync();

        var handler = new GetSupplierByIdQueryHandler(context);
        var result = await handler.Handle(new GetSupplierByIdQuery(supplier.Id), CancellationToken.None);

        Assert.Null(result);
    }
}

