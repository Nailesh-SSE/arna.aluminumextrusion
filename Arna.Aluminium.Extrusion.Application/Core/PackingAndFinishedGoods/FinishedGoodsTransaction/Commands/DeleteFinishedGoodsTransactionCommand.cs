using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;

public record DeleteFinishedGoodsTransactionCommand(int Id, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class DeleteFinishedGoodsTransactionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteFinishedGoodsTransactionCommand, Result<int>>
{
    public Task<Result<int>> Handle(DeleteFinishedGoodsTransactionCommand request, CancellationToken ct)
    {
        _ = context;
        return Task.FromResult(Result<int>.Failure(
            "FinishedGoodsTransaction is an immutable ledger entry and cannot be deleted. Post a reversal transaction instead."));
    }
}
