using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;

public class UpdateSupplierCommand : IRequest<Result>
{
    public UpdateSupplierDto Dto { get; set; } = new();

    public UpdateSupplierCommand() { }
    public UpdateSupplierCommand(UpdateSupplierDto dto) => Dto = dto;
}

public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateSupplierCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Supplier
            .FirstOrDefaultAsync(s => s.Id == request.Dto.Id && !s.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Supplier not found.");

        var exists = await _context.Supplier
            .AnyAsync(s => s.Id != request.Dto.Id &&
                           s.BranchId == request.Dto.BranchId &&
                           s.SupplierCode.ToLower() == request.Dto.SupplierCode.Trim().ToLower() &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another supplier with this code already exists for the branch.");

        var previousRemark = entity.Remarks;
        entity.BranchId = request.Dto.BranchId;
        entity.SupplierCode = request.Dto.SupplierCode.Trim().ToUpper();
        entity.SupplierName = request.Dto.SupplierName.Trim();
        entity.ContactPerson = request.Dto.ContactPerson?.Trim();
        entity.Email = request.Dto.Email?.Trim();
        entity.Phone = request.Dto.Phone?.Trim();
        entity.Address = request.Dto.Address?.Trim();
        entity.GstNumber = request.Dto.GstNumber?.Trim().ToUpperInvariant();
        entity.PanNumber = request.Dto.PanNumber?.Trim().ToUpperInvariant();
        entity.PaymentTerms = request.Dto.PaymentTerms?.Trim();
        entity.Remarks = request.Dto.Remarks?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.Supplier,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.Supplier,
            entity.Id, entity.SupplierCode, previousRemark, entity.Remarks,
            entity.BranchId, null, entity.UpdatedBy ?? 1,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result.Success("Supplier updated successfully.");
    }
}

