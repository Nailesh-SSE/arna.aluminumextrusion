using AccessControlState = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.State;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;

public class CreateStateCommand : IRequest<Result<int>>
{
    public CreateStateDto Dto { get; set; } = new();

    public CreateStateCommand() { }
    public CreateStateCommand(CreateStateDto dto) => Dto = dto;
}

public class CreateStateCommandHandler : IRequestHandler<CreateStateCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateStateCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateStateCommand request, CancellationToken cancellationToken)
    {
        int? targetBranchId = request.Dto.BranchId > 0 ? request.Dto.BranchId : null;
        var exists = await _context.State
            .AnyAsync(s => s.BranchId == targetBranchId &&
                           s.StateCode.ToLower() == request.Dto.StateCode.Trim().ToLower() &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A State with this code already exists for the branch.");

        var entity = new AccessControlState
        {
            BranchId = targetBranchId,
            CountryCode = string.IsNullOrWhiteSpace(request.Dto.CountryCode) ? "IN" : request.Dto.CountryCode.Trim().ToUpper(),
            StateCode = request.Dto.StateCode.Trim(),
            StateName = request.Dto.StateName.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.State.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "State created successfully.");
    }
}
