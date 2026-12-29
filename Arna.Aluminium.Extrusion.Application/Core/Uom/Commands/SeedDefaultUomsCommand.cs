using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public record SeedDefaultUomsCommand(int BranchId, int UserId = 1) : IRequest<Result>;

public class SeedDefaultUomsCommandHandler : IRequestHandler<SeedDefaultUomsCommand, Result>
{
    private readonly IBranchDefaultSeeder _branchDefaultSeeder;

    public SeedDefaultUomsCommandHandler(IBranchDefaultSeeder branchDefaultSeeder) => _branchDefaultSeeder = branchDefaultSeeder;

    public async Task<Result> Handle(SeedDefaultUomsCommand request, CancellationToken cancellationToken)
    {
        if (request.BranchId <= 0)
        {
            return Result.Failure("Valid branch ID is required to populate standard units.");
        }

        await _branchDefaultSeeder.SeedStandardUomsForBranchAsync(request.BranchId, cancellationToken);
        return Result.Success("Standard factory units populated successfully.");
    }
}
