using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;

public class UpdateBranchCommand : IRequest<Result>
{
    public UpdateBranchDto Dto { get; set; } = new();
}

public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateBranchCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Branch.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Branch not found.");

        entity.Name = request.Dto.Name.Trim();
        entity.Email = request.Dto.Email?.Trim() ?? string.Empty;
        entity.PhoneNo = request.Dto.PhoneNo?.Trim() ?? string.Empty;
        entity.Address1 = request.Dto.Address1?.Trim() ?? string.Empty;
        entity.Address2 = request.Dto.Address2?.Trim() ?? string.Empty;
        entity.StateId = request.Dto.StateId;
        entity.City = request.Dto.City?.Trim() ?? string.Empty;
        entity.Pincode = request.Dto.Pincode?.Trim() ?? string.Empty;
        entity.GSTNo = request.Dto.GSTNo?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(request.Dto.Logo))
            entity.Logo = request.Dto.Logo;
        entity.CompanyId = request.Dto.CompanyId > 0 ? request.Dto.CompanyId : null;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Branch updated successfully.");
    }
}
