using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Infrastructure.Data;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;

namespace Arna.Aluminium.Extrusion.Infrastructure.Services;

public sealed class BranchDefaultSeeder : IBranchDefaultSeeder
{
    private readonly ApplicationDbContext _context;

    public BranchDefaultSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task SeedStandardUomsForBranchAsync(int branchId, CancellationToken cancellationToken = default)
        => DatabaseSeeder.SeedStandardUomsForBranchAsync(_context, branchId);
}
