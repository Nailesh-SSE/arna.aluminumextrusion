using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;

public record DeleteWIPTransactionCommand(int Id, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class DeleteWIPTransactionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteWIPTransactionCommand, Result<int>>
{
    public Task<Result<int>> Handle(DeleteWIPTransactionCommand request, CancellationToken ct)
    {
        _ = context;
        return Task.FromResult(Result<int>.Failure(
            "WIPTransaction is an immutable ledger entry and cannot be deleted. Post a reversal transaction instead."));
    }
}
