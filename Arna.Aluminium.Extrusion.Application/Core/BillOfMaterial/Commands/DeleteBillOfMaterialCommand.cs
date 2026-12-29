using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Commands;

public record DeleteBillOfMaterialCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteBillOfMaterialCommandHandler : IRequestHandler<DeleteBillOfMaterialCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteBillOfMaterialCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteBillOfMaterialCommand request, CancellationToken cancellationToken)
    {
        var bom = await _context.BillOfMaterial
            .FirstOrDefaultAsync(b => b.Id == request.Id && (request.BranchId <= 0 || b.BranchId == request.BranchId) && !b.IsDelete, cancellationToken);

        if (bom == null)
            return Result.Failure("Bill of Material not found.");

        var isReferencedInTechReview = await _context.TechnicalFeasibilityReview
            .AnyAsync(r => r.RequiredBOMId == request.Id && !r.IsDelete, cancellationToken);

        if (isReferencedInTechReview)
            return Result.Failure("Cannot delete BOM because it has been approved in technical feasibility reviews.");

        bom.IsDelete = true;
        bom.IsActive = false;
        bom.UpdatedOn = DateTime.Now;

        var items = await _context.BillOfMaterialItem
            .Where(i => i.BillOfMaterialId == bom.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.IsDelete = true;
            item.IsActive = false;
            item.UpdatedOn = DateTime.Now;
        }

        var dies = await _context.BOMDieAssignment
            .Where(d => d.BillOfMaterialId == bom.Id && !d.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var die in dies)
        {
            die.IsDelete = true;
            die.IsActive = false;
            die.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Bill of Material deleted successfully.");
    }
}
