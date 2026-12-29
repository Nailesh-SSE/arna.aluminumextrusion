using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;

public record DeleteBatchGenealogyCommand(int Id, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class DeleteBatchGenealogyCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteBatchGenealogyCommand, Result<int>>
{
    public Task<Result<int>> Handle(DeleteBatchGenealogyCommand request, CancellationToken ct)
    {
        _ = context;
        return Task.FromResult(Result<int>.Failure(
            "BatchGenealogy is immutable traceability history and cannot be deleted."));
    }
}
