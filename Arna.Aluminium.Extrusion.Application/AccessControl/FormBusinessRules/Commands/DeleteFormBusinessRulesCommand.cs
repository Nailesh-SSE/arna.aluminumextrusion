using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;

public class DeleteFormBusinessRulesCommand : IRequest<Result>
{
    public int Id { get; set; }

    public DeleteFormBusinessRulesCommand() { }
    public DeleteFormBusinessRulesCommand(int id) => Id = id;
}

public class DeleteFormBusinessRulesCommandHandler : IRequestHandler<DeleteFormBusinessRulesCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteFormBusinessRulesCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteFormBusinessRulesCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.FormBusinessRules.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Business Rule not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = entity.UpdatedBy > 0 ? entity.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Business Rule deleted successfully.");
    }
}
