namespace Arna.Aluminium.Extrusion.Application.Common.Interfaces;

/// <summary>
/// Seeds default master data (e.g. standard UOMs) for a newly created or existing branch.
/// </summary>
public interface IBranchDefaultSeeder
{
    Task SeedStandardUomsForBranchAsync(int branchId, CancellationToken cancellationToken = default);
}
