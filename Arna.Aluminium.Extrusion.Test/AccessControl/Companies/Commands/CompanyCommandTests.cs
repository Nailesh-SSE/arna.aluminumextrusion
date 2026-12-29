using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Companies.Commands;

public class CompanyCommandTests
{
    private static CreateCompanyDto ValidCreateDto(string code = "COMP-T1", bool isActive = true) => new()
    {
        CompanyCode = code,
        CompanyName = $"Test Company {code}",
        Description = "Unit test company",
        Address1 = "Plot 1",
        City = "Ahmedabad",
        Country = "India",
        Pincode = "382445",
        ContactPerson = "Test User",
        PhoneNo = "9876543210",
        Email = $"{code.ToLowerInvariant()}@test.com",
        IsActive = isActive
    };

    [Fact]
    public async Task CreateCompany_WithValidData_ShouldSucceedAndPersist()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new CreateCompanyCommandHandler(ctx).Handle(
            new CreateCompanyCommand(ValidCreateDto("COMP-101")), CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.True(res.Data > 0);
        var saved = await ctx.Company.FindAsync(res.Data);
        Assert.NotNull(saved);
        Assert.Equal("COMP-101", saved!.CompanyCode);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateCompany_WithDuplicateCode_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var handler = new CreateCompanyCommandHandler(ctx);
        Assert.True((await handler.Handle(new CreateCompanyCommand(ValidCreateDto("COMP-DUP")), CancellationToken.None)).IsSuccess);
        var dup = await handler.Handle(new CreateCompanyCommand(ValidCreateDto("COMP-DUP")), CancellationToken.None);
        Assert.False(dup.IsSuccess);
    }

    [Fact]
    public async Task UpdateCompany_DeactivateThenReactivate_ShouldPersist()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var created = await new CreateCompanyCommandHandler(ctx).Handle(
            new CreateCompanyCommand(ValidCreateDto("COMP-ACT")), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var deact = await new UpdateCompanyCommandHandler(ctx).Handle(new UpdateCompanyCommand(new UpdateCompanyDto
        {
            Id = created.Data, CompanyCode = "COMP-ACT", CompanyName = "Deactivated Co",
            Description = "Desc", Address1 = "Addr", City = "Ahmedabad",
            Country = "India", Pincode = "382445", ContactPerson = "CP", PhoneNo = "9876543210",
            Email = "comp@test.com", IsActive = false
        }), CancellationToken.None);
        Assert.True(deact.IsSuccess);
        Assert.False((await ctx.Company.FindAsync(created.Data))!.IsActive);

        var react = await new UpdateCompanyCommandHandler(ctx).Handle(new UpdateCompanyCommand(new UpdateCompanyDto
        {
            Id = created.Data, CompanyCode = "COMP-ACT", CompanyName = "Reactivated Co",
            Description = "Desc", Address1 = "Addr", City = "Ahmedabad",
            Country = "India", Pincode = "382445", ContactPerson = "CP", PhoneNo = "9876543210",
            Email = "comp@test.com", IsActive = true
        }), CancellationToken.None);
        Assert.True(react.IsSuccess);
        Assert.True((await ctx.Company.FindAsync(created.Data))!.IsActive);
    }

    [Fact]
    public async Task UpdateCompany_WhenNotFound_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new UpdateCompanyCommandHandler(ctx).Handle(new UpdateCompanyCommand(new UpdateCompanyDto
        {
            Id = 999999, CompanyCode = "MISSING", CompanyName = "Missing",
            Description = "Desc", Address1 = "Addr", City = "City",
            Country = "India", Pincode = "382445", ContactPerson = "CP", PhoneNo = "9876543210",
            Email = "m@test.com", IsActive = true
        }), CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteCompany_ShouldSoftDelete_AndRejectMissing()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var created = await new CreateCompanyCommandHandler(ctx).Handle(
            new CreateCompanyCommand(ValidCreateDto("COMP-DEL")), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var del = await new DeleteCompanyCommandHandler(ctx).Handle(new DeleteCompanyCommand(created.Data, 1), CancellationToken.None);
        Assert.True(del.IsSuccess);
        Assert.True((await ctx.Company.FindAsync(created.Data))!.IsDelete);

        var missing = await new DeleteCompanyCommandHandler(ctx).Handle(new DeleteCompanyCommand(999999, 1), CancellationToken.None);
        Assert.False(missing.IsSuccess);
    }
}
