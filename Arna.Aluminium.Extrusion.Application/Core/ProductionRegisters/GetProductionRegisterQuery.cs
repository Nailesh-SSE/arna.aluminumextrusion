using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRegisters;

public record GetProductionRegisterQuery(int Module, int BeforeId, int AuthenticatedUserId)
    : IRequest<Result<List<ProductionRegisterDto>>>;

public sealed class GetProductionRegisterHandler(IApplicationDbContext context, ICurrentUserService user)
    : IRequestHandler<GetProductionRegisterQuery, Result<List<ProductionRegisterDto>>>
{
    public async Task<Result<List<ProductionRegisterDto>>> Handle(GetProductionRegisterQuery request, CancellationToken cancellationToken)
    {
        if (!await new ProductionAccess(context, user).AllowsAsync(request.AuthenticatedUserId, request.Module, "VIEW", cancellationToken))
            return Result<List<ProductionRegisterDto>>.Failure("Access denied for this production register.");

        IQueryable<ProductionRegisterDto>? records = request.Module switch
        {
            8 => context.WIPBatch.AsNoTracking()
                .Where(row => row.CompanyId == user.CompanyId && row.BranchId == user.BranchId && row.PlantId == user.PlantId && !row.IsDelete)
                .Where(row => row.Id < request.BeforeId).OrderByDescending(row => row.Id)
                .Select(row => new ProductionRegisterDto(row.Id, row.WIPBatchNo, row.StatusId, row.IsActive, row.CreatedOn)),
            9 => context.AgeingPlan.AsNoTracking()
                .Where(row => row.CompanyId == user.CompanyId && row.BranchId == user.BranchId && row.PlantId == user.PlantId && !row.IsDelete)
                .Where(row => row.Id < request.BeforeId).OrderByDescending(row => row.Id)
                .Select(row => new ProductionRegisterDto(row.Id, row.PlanNo, row.StatusId, row.IsActive, row.CreatedOn)),
            10 => context.QualityPlan.AsNoTracking()
                .Where(row => row.CompanyId == user.CompanyId && row.BranchId == user.BranchId && row.PlantId == user.PlantId && !row.IsDelete)
                .Where(row => row.Id < request.BeforeId).OrderByDescending(row => row.Id)
                .Select(row => new ProductionRegisterDto(row.Id, row.QualityPlanCode, row.StatusId, row.IsActive, row.CreatedOn)),
            11 => context.SurfaceTreatmentOrder.AsNoTracking()
                .Where(row => row.CompanyId == user.CompanyId && row.BranchId == user.BranchId && row.PlantId == user.PlantId && !row.IsDelete)
                .Where(row => row.Id < request.BeforeId).OrderByDescending(row => row.Id)
                .Select(row => new ProductionRegisterDto(row.Id, row.OrderNo, row.StatusId, row.IsActive, row.CreatedOn)),
            12 => context.PackingOrder.AsNoTracking()
                .Where(row => row.CompanyId == user.CompanyId && row.BranchId == user.BranchId && row.PlantId == user.PlantId && !row.IsDelete)
                .Where(row => row.Id < request.BeforeId).OrderByDescending(row => row.Id)
                .Select(row => new ProductionRegisterDto(row.Id, row.PackingOrderNo, row.StatusId, row.IsActive, row.CreatedOn)),
            13 => context.MeltingBatch.AsNoTracking()
                .Where(row => row.CompanyId == user.CompanyId && row.BranchId == user.BranchId && row.PlantId == user.PlantId && !row.IsDelete)
                .Where(row => row.Id < request.BeforeId).OrderByDescending(row => row.Id)
                .Select(row => new ProductionRegisterDto(row.Id, row.HeatNo, row.StatusId, row.IsActive, row.CreatedOn)),
            _ => null
        };
        if (records == null) return Result<List<ProductionRegisterDto>>.Failure("Unknown production register.");
        return Result<List<ProductionRegisterDto>>.Success(await records.Take(50).ToListAsync(cancellationToken));
    }
}
