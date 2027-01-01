using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;

public class CreateStatusMasterCommand : IRequest<Result<int>>
{
    public CreateStatusMasterDto Dto { get; set; } = new();

    public CreateStatusMasterCommand() { }
    public CreateStatusMasterCommand(CreateStatusMasterDto dto) => Dto = dto;
}

public class CreateStatusMasterCommandHandler : IRequestHandler<CreateStatusMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService? _statusLookupService;

    public CreateStatusMasterCommandHandler(IApplicationDbContext context, IStatusLookupService? statusLookupService = null)
    {
        _context = context;
        _statusLookupService = statusLookupService;
    }

    public async Task<Result<int>> Handle(CreateStatusMasterCommand request, CancellationToken cancellationToken)
    {
        int? targetBranchId = request.Dto.BranchId > 0 ? request.Dto.BranchId : null;
        var exists = await _context.StatusMaster
            .AnyAsync(s => s.BranchId == targetBranchId &&
                           s.StatusGroup.ToLower() == request.Dto.StatusGroup.Trim().ToLower() &&
                           s.StatusCode.ToLower() == request.Dto.StatusCode.Trim().ToLower() &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Status with this code already exists for this group and branch.");

        var entity = new Domain.Entities.Core.StatusMaster
        {
            BranchId = targetBranchId,
            StatusCode = request.Dto.StatusCode.Trim().ToUpper(),
            StatusName = request.Dto.StatusName.Trim(),
            StatusGroup = request.Dto.StatusGroup.Trim().ToUpper(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.StatusMaster.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        _statusLookupService?.InvalidateCache();
        return Result<int>.Success(entity.Id, "Status created successfully.");
    }
}
