using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;

public class CreateReasonCodeCommand : IRequest<Result<int>>
{
    public CreateReasonCodeDto Dto { get; set; } = new();

    public CreateReasonCodeCommand() { }
    public CreateReasonCodeCommand(CreateReasonCodeDto dto) => Dto = dto;
}

public class CreateReasonCodeCommandHandler : IRequestHandler<CreateReasonCodeCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateReasonCodeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateReasonCodeCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.ReasonCode
            .AnyAsync(r => r.BranchId == request.Dto.BranchId &&
                           r.ReasonType.ToLower() == request.Dto.ReasonType.Trim().ToLower() &&
                           r.Code.ToLower() == request.Dto.ReasonCode.Trim().ToLower() &&
                           !r.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Reason Code with this code already exists for this type and branch.");

        var entity = new Domain.Entities.Core.ReasonCode
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId > 0 ? request.Dto.PlantId : null,
            ReasonType = request.Dto.ReasonType.Trim().ToUpper(),
            Code = request.Dto.ReasonCode.Trim().ToUpper(),
            ReasonName = request.Dto.ReasonName.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.ReasonCode.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Reason Code created successfully.");
    }
}
