using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;

public record DeleteCompanyCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteCompanyCommandHandler : IRequestHandler<DeleteCompanyCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteCompanyCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Company
            .FirstOrDefaultAsync(h => h.Id == request.Id && !h.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Company not found.");

        bool hasLinkedBranches = await _context.Branch.AsNoTracking()
            .AnyAsync(c => c.CompanyId == request.Id && !c.IsDelete, cancellationToken);
        if (hasLinkedBranches)
            return Result.Failure("Cannot delete Company while active branches are linked to it. Reassign or remove linked branches first.");

        bool hasLinkedUsers = await _context.Users.AsNoTracking()
            .AnyAsync(u => u.CompanyId == request.Id && !u.IsDelete, cancellationToken);
        if (hasLinkedUsers)
            return Result.Failure("Cannot delete Company while users are assigned to it. Reassign those users first.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Company deleted successfully.");
    }
}
