using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.State.Queries;

public record GetStateByIdQuery(int Id) : IRequest<StateDto?>;

public class GetStateByIdQueryHandler : IRequestHandler<GetStateByIdQuery, StateDto?>
{
    private readonly IApplicationDbContext _context;

    public GetStateByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<StateDto?> Handle(GetStateByIdQuery request, CancellationToken cancellationToken)
    {
        var s = await (from state in _context.State.AsNoTracking()
                       join c in _context.Branch.AsNoTracking() on state.BranchId equals c.Id into compGroup
                       from c in compGroup.DefaultIfEmpty()
                       where state.Id == request.Id && !state.IsDelete && state.IsActive
                       select new StateDto
                       {
                           Id = state.Id,
                           BranchId = state.BranchId ?? 0,
                           BranchName = c != null ? c.Name : "Global",
                           StateCode = state.StateCode,
                           StateName = state.StateName,
                           IsActive = state.IsActive,
                           CreatedBy = state.CreatedBy,
                           CreatedOn = state.CreatedOn,
                           UpdatedBy = state.UpdatedBy,
                           UpdatedOn = state.UpdatedOn
                       }).FirstOrDefaultAsync(cancellationToken);

        return s;
    }
}
