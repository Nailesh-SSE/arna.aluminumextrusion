using Arna.Aluminium.Extrusion.Infrastructure.Data;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl;

public class DatabaseSeederLiveTests
{
    [Fact]
    public async Task ExecuteLiveSeeder_SeedsStandardFormRulesAndCleansNonStandardRules()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer($@"Server=(localdb)\MSSQLLocalDB;Database=Arna_Test_Seeder_{Guid.NewGuid():N};Integrated Security=True;TrustServerCertificate=True;")
            .Options;

        using var context = new ApplicationDbContext(options);
        try
        {
            await DatabaseSeeder.SeedAsync(context);

            // Verify non-standard custom rules were cleaned up and none exist
            var allowedStandardRules = new[] { "VIEW", "ADD", "EDIT", "DELETE", "SHOWINMENU", "EXPORT", "APPROVE_REJECT", "RELEASE", "POST" };
            var receiptFormId = await context.Forms.Where(form => form.FormUrl == "/production/registers/8").Select(form => form.Id).SingleAsync();
            Assert.True(await context.FormBusinessRules.AnyAsync(rule => rule.FormId == receiptFormId && rule.RulesCode == "RECEIVE"));
            var nonStandardRules = await context.FormBusinessRules
                .Where(r => !allowedStandardRules.Contains(r.RulesCode) && !(r.FormId == receiptFormId && r.RulesCode == "RECEIVE"))
                .ToListAsync();

            Assert.Empty(nonStandardRules);

            // Verify standard rules exist for the newly seeded modules
            var standardRules = await context.FormBusinessRules
                .Where(r => allowedStandardRules.Contains(r.RulesCode))
                .ToListAsync();

            Assert.NotEmpty(standardRules);

            // Verify permissions exist for standard rules
            var permCount = await context.FormRulesPermission.CountAsync();
            Assert.True(permCount > 0);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync();
        }
    }
}
