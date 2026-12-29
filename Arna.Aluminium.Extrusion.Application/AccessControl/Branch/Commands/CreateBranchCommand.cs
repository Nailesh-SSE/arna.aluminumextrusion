using AccessControlBranch = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;

public class CreateBranchCommand : IRequest<Result<int>>
{
    public CreateBranchDto Dto { get; set; } = new();
}

public class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IBranchDefaultSeeder? _branchDefaultSeeder;

    public CreateBranchCommandHandler(IApplicationDbContext context, IBranchDefaultSeeder? branchDefaultSeeder = null)
    {
        _context = context;
        _branchDefaultSeeder = branchDefaultSeeder;
    }

    public async Task<Result<int>> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var branch = new AccessControlBranch
        {
            Name = dto.Name.Trim(),
            Email = dto.Email?.Trim() ?? string.Empty,
            PhoneNo = dto.PhoneNo?.Trim() ?? string.Empty,
            Address1 = dto.Address1?.Trim() ?? string.Empty,
            Address2 = dto.Address2?.Trim() ?? string.Empty,
            StateId = dto.StateId,
            City = dto.City?.Trim() ?? string.Empty,
            Pincode = dto.Pincode?.Trim() ?? string.Empty,
            GSTNo = dto.GSTNo?.Trim().ToUpperInvariant() ?? string.Empty,
            Logo = dto.Logo ?? string.Empty,
            CompanyId = dto.CompanyId > 0 ? dto.CompanyId : null,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = dto.CreatedBy > 0 ? dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = dto.CreatedBy > 0 ? dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Branch.Add(branch);
        await _context.SaveChangesAsync(cancellationToken);

        // Automatically seed industry standard Units of Measure (KG, MT, Meter, PCS, etc.)
        if (_branchDefaultSeeder != null)
        {
            await _branchDefaultSeeder.SeedStandardUomsForBranchAsync(branch.Id, cancellationToken);
        }

        return Result<int>.Success(branch.Id, "Branch created successfully.");
    }
}
