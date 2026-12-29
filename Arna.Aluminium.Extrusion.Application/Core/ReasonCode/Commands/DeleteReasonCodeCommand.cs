using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;

public record DeleteReasonCodeCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteReasonCodeCommandHandler : IRequestHandler<DeleteReasonCodeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteReasonCodeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteReasonCodeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ReasonCode
            .FirstOrDefaultAsync(r => r.Id == request.Id && !r.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Reason Code not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Reason Code deleted successfully.");
    }
}
