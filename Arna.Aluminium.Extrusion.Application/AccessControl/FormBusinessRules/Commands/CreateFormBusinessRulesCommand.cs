using AccessControlFormBusinessRules = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.FormBusinessRules;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;

public class CreateFormBusinessRulesCommand : IRequest<Result<int>>
{
    public CreateFormBusinessRulesDto Dto { get; set; } = new();
}

public class CreateFormBusinessRulesCommandHandler : IRequestHandler<CreateFormBusinessRulesCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateFormBusinessRulesCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateFormBusinessRulesCommand request, CancellationToken cancellationToken)
    {
        var entity = new AccessControlFormBusinessRules
        {
            FormId = request.Dto.FormId,
            Rules = request.Dto.Rules?.Trim() ?? string.Empty,
            RulesCode = request.Dto.RulesCode?.Trim() ?? string.Empty,
            RulesValue = request.Dto.RulesValue,
            IsActive = request.Dto.IsActive,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.FormBusinessRules.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Business Rule created successfully.");
    }
}
