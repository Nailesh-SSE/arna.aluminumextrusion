using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;

public class CreateSupplierCommand : IRequest<Result<int>>
{
    public CreateSupplierDto Dto { get; set; } = new();

    public CreateSupplierCommand() { }
    public CreateSupplierCommand(CreateSupplierDto dto) => Dto = dto;
}

public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateSupplierCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var exists = await _context.Supplier
            .AnyAsync(s => s.BranchId == request.Dto.BranchId &&
                           s.SupplierCode.ToLower() == request.Dto.SupplierCode.Trim().ToLower() &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A supplier with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.Supplier
        {
            BranchId = request.Dto.BranchId,
            SupplierCode = request.Dto.SupplierCode.Trim().ToUpper(),
            SupplierName = request.Dto.SupplierName.Trim(),
            ContactPerson = request.Dto.ContactPerson?.Trim(),
            Email = request.Dto.Email?.Trim(),
            Phone = request.Dto.Phone?.Trim(),
            Address = request.Dto.Address?.Trim(),
            GstNumber = request.Dto.GstNumber?.Trim().ToUpperInvariant(),
            PanNumber = request.Dto.PanNumber?.Trim().ToUpperInvariant(),
            PaymentTerms = request.Dto.PaymentTerms?.Trim(),
            Remarks = request.Dto.Remarks?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Supplier.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.Supplier,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.Supplier,
            entity.Id, entity.SupplierCode, null, entity.Remarks,
            entity.BranchId, null, entity.CreatedBy,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result<int>.Success(entity.Id, "Supplier created successfully.");
    }
}

