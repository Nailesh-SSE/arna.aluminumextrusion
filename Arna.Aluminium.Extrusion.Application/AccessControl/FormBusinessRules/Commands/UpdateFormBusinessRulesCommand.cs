using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;

public class UpdateFormBusinessRulesCommand : IRequest<Result>
{
    public UpdateFormBusinessRulesDto Dto { get; set; } = new();
}

public class UpdateFormBusinessRulesCommandHandler : IRequestHandler<UpdateFormBusinessRulesCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateFormBusinessRulesCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateFormBusinessRulesCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.FormBusinessRules.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null)
            return Result.Failure("Business Rule not found.");

        entity.FormId = request.Dto.FormId;
        entity.Rules = request.Dto.Rules?.Trim() ?? string.Empty;
        entity.RulesCode = request.Dto.RulesCode?.Trim() ?? string.Empty;
        entity.RulesValue = request.Dto.RulesValue;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Business Rule updated successfully.");
    }
}
