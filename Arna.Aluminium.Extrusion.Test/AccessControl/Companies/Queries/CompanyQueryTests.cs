using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Companies.Queries;

public class CompanyQueryTests
{
    private static CreateCompanyDto CreateDto(string code, bool isActive = true) => new()
    {
        CompanyCode = code, CompanyName = $"Co {code}", Description = "Desc", Address1 = "Addr",
        City = "Ahmedabad", Country = "India", Pincode = "382445",
        ContactPerson = "CP", PhoneNo = "9876543210", Email = $"{code.ToLowerInvariant()}@test.com",
        IsActive = isActive
    };

    [Fact]
    public async Task GetAllCompanies_ShouldReturnAllAndFilterByCompanyId()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var c1 = await new CreateCompanyCommandHandler(ctx).Handle(new CreateCompanyCommand(CreateDto("CO-Q1")), CancellationToken.None);
        var c2 = await new CreateCompanyCommandHandler(ctx).Handle(new CreateCompanyCommand(CreateDto("CO-Q2")), CancellationToken.None);

        var all = await new GetAllCompaniesQueryHandler(ctx).Handle(new GetAllCompaniesQuery(), CancellationToken.None);
        Assert.Contains(all, x => x.Id == c1.Data);
        Assert.Contains(all, x => x.Id == c2.Data);

        var filtered = await new GetAllCompaniesQueryHandler(ctx).Handle(new GetAllCompaniesQuery(c1.Data), CancellationToken.None);
        Assert.Single(filtered);
        Assert.Equal(c1.Data, filtered[0].Id);
    }

    [Fact]
    public async Task GetAllCompanies_ShouldExcludeSoftDeleted_AndIncludeInactive()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var inact = await new CreateCompanyCommandHandler(ctx).Handle(new CreateCompanyCommand(CreateDto("CO-INACT", false)), CancellationToken.None);
        var del = await new CreateCompanyCommandHandler(ctx).Handle(new CreateCompanyCommand(CreateDto("CO-DEL", true)), CancellationToken.None);
        await new DeleteCompanyCommandHandler(ctx).Handle(new DeleteCompanyCommand(del.Data, 1), CancellationToken.None);

        var list = await new GetAllCompaniesQueryHandler(ctx).Handle(new GetAllCompaniesQuery(), CancellationToken.None);
        Assert.Contains(list, x => x.Id == inact.Data && !x.IsActive);
        Assert.DoesNotContain(list, x => x.Id == del.Data);
    }

    [Fact]
    public async Task GetCompanyById_PositiveAndMissing()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var created = await new CreateCompanyCommandHandler(ctx).Handle(new CreateCompanyCommand(CreateDto("CO-BYID")), CancellationToken.None);

        var found = await new GetCompanyByIdQueryHandler(ctx).Handle(new GetCompanyByIdQuery(created.Data), CancellationToken.None);
        Assert.NotNull(found);
        Assert.Equal("CO-BYID", found!.CompanyCode);

        var missing = await new GetCompanyByIdQueryHandler(ctx).Handle(new GetCompanyByIdQuery(999999), CancellationToken.None);
        Assert.Null(missing);
    }
}
