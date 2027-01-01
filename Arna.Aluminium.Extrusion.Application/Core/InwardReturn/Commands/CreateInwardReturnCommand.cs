using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;

public record CreateInwardReturnCommand(CreateInwardReturnDto Dto) : IRequest<Result<InwardReturnDto>>;

public class CreateInwardReturnCommandValidator : AbstractValidator<CreateInwardReturnCommand>
{
    public CreateInwardReturnCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.SupplierId).GreaterThan(0);
        RuleFor(x => x.Dto.ReturnNo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Dto.Items).NotEmpty().WithMessage("At least one return item is required.");
    }
}

public class CreateInwardReturnCommandHandler : IRequestHandler<CreateInwardReturnCommand, Result<InwardReturnDto>>
{
    private readonly IApplicationDbContext _context;

    public CreateInwardReturnCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<InwardReturnDto>> Handle(CreateInwardReturnCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var returnNo = dto.ReturnNo.Trim();

        var exists = await _context.InwardReturn
            .AnyAsync(r => r.BranchId == dto.BranchId && r.ReturnNo == returnNo && !r.IsDelete, cancellationToken);
        if (exists)
            return Result<InwardReturnDto>.Failure($"Inward Return number '{returnNo}' already exists.");

        var plantValid = await _context.Plant.AsNoTracking()
            .AnyAsync(p => p.Id == dto.PlantId && p.BranchId == dto.BranchId && !p.IsDelete, cancellationToken);
        if (!plantValid)
            return Result<InwardReturnDto>.Failure("Invalid plant for the selected branch.");

        var supplierValid = await _context.Supplier.AsNoTracking()
            .AnyAsync(s => s.Id == dto.SupplierId && s.BranchId == dto.BranchId && !s.IsDelete, cancellationToken);
        if (!supplierValid)
            return Result<InwardReturnDto>.Failure("Invalid supplier for the selected branch.");

        var draftStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == dto.BranchId && s.StatusGroup == "INWARD_RETURN" && s.StatusCode == "DRAFT" && !s.IsDelete, cancellationToken);
        if (draftStatus == null)
            return Result<InwardReturnDto>.Failure("INWARD_RETURN / DRAFT status not found.");

        var now = DateTime.UtcNow;
        var actor = dto.CreatedBy > 0 ? dto.CreatedBy : 1;

        var entity = new Domain.Entities.Core.InwardReturn
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ReturnNo = returnNo,
            ReturnType = string.IsNullOrWhiteSpace(dto.ReturnType) ? "MATERIAL_RETURN" : dto.ReturnType.Trim(),
            QualityCheckId = dto.QualityCheckId,
            SupplierId = dto.SupplierId,
            ReturnDate = dto.ReturnDate,
            VehicleNumber = dto.VehicleNumber?.Trim(),
            GatePassNo = dto.GatePassNo?.Trim(),
            StatusId = draftStatus.Id,
            Remarks = dto.Remarks?.Trim(),
            IsActive = true,
            CreatedBy = actor,
            CreatedOn = now,
            UpdatedBy = actor,
            UpdatedOn = now
        };

        _context.InwardReturn.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        int idx = 1;
        foreach (var itemDto in dto.Items)
        {
            _context.InwardReturnItem.Add(new InwardReturnItem
            {
                InwardReturnId = entity.Id,
                LineNo = itemDto.LineNo > 0 ? itemDto.LineNo : idx,
                QualityCheckItemId = itemDto.QualityCheckItemId,
                RawMaterialLotId = itemDto.RawMaterialLotId,
                ReturnQuantity = itemDto.ReturnQuantity,
                ReturnWeightKg = itemDto.ReturnWeightKg,
                ReasonCodeId = itemDto.ReasonCodeId,
                Remarks = itemDto.Remarks?.Trim(),
                IsActive = true,
                CreatedBy = actor,
                CreatedOn = now,
                UpdatedBy = actor,
                UpdatedOn = now
            });
            idx++;
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.InwardReturn,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.InwardReturn,
            entity.Id, entity.ReturnNo, null, entity.Remarks,
            entity.BranchId, entity.PlantId, actor,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection, cancellationToken);

        var resultDto = await new Queries.GetInwardReturnByIdQueryHandler(_context)
            .Handle(new Queries.GetInwardReturnByIdQuery(entity.Id, entity.BranchId), cancellationToken);

        return Result<InwardReturnDto>.Success(resultDto!, $"Inward Return {entity.ReturnNo} created.");
    }
}
