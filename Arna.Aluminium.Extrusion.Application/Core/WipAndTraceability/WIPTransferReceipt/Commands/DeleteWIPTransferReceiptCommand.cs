using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;

public record DeleteWIPTransferReceiptCommand(int Id, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class DeleteWIPTransferReceiptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteWIPTransferReceiptCommand, Result<int>>
{
    public Task<Result<int>> Handle(DeleteWIPTransferReceiptCommand request, CancellationToken ct)
    {
        _ = context;
        return Task.FromResult(Result<int>.Failure(
            "WIPTransferReceipt is a posted movement document and cannot be deleted. Post a reversal receipt instead."));
    }
}
