using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Queries;

public record GetFinishByIdQuery(int Id) : IRequest<FinishMasterDto?>;

public class GetFinishByIdQueryHandler : IRequestHandler<GetFinishByIdQuery, FinishMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetFinishByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FinishMasterDto?> Handle(GetFinishByIdQuery request, CancellationToken cancellationToken)
    {
        var finish = await (from f in _context.FinishMaster.AsNoTracking()
                            join comp in _context.Branch.AsNoTracking() on f.BranchId equals comp.Id into compGroup
                            from comp in compGroup.DefaultIfEmpty()
                            join pl in _context.Plant.AsNoTracking() on f.PlantId equals pl.Id into plGroup
                            from pl in plGroup.DefaultIfEmpty()
                            where f.Id == request.Id && !f.IsDelete && f.IsActive
                            select new FinishMasterDto
                            {
                                Id = f.Id,
                                BranchId = f.BranchId,
                                BranchName = comp != null ? comp.Name : string.Empty,
                                PlantId = f.PlantId,
                                PlantName = pl != null ? pl.PlantName : string.Empty,
                                FinishCode = f.FinishCode,
                                FinishName = f.FinishName,
                                FinishCategory = f.FinishCategory,
                                Description = f.Description,
                                IsActive = f.IsActive,
                                CreatedBy = f.CreatedBy,
                                CreatedOn = f.CreatedOn,
                                UpdatedBy = f.UpdatedBy,
                                UpdatedOn = f.UpdatedOn
                            }).FirstOrDefaultAsync(cancellationToken);

        if (finish == null)
            return null;

        var steps = await (from s in _context.FinishTreatmentMapping.AsNoTracking()
                           join t in _context.TreatmentMaster.AsNoTracking() on s.TreatmentMasterId equals t.Id into tGroup
                           from t in tGroup.DefaultIfEmpty()
                           where s.FinishMasterId == finish.Id && !s.IsDelete && s.IsActive
                           orderby s.SequenceNo ascending
                           select new FinishTreatmentMappingDto
                           {
                               Id = s.Id,
                               FinishMasterId = s.FinishMasterId,
                               SequenceNo = s.SequenceNo,
                               TreatmentMasterId = s.TreatmentMasterId,
                               TreatmentCode = t != null ? t.TreatmentCode : string.Empty,
                               TreatmentName = t != null ? t.TreatmentName : string.Empty,
                               StepDescription = s.StepDescription,
                               IsActive = s.IsActive,
                               CreatedBy = s.CreatedBy,
                               CreatedOn = s.CreatedOn,
                               UpdatedBy = s.UpdatedBy,
                               UpdatedOn = s.UpdatedOn
                           }).ToListAsync(cancellationToken);

        finish.TreatmentSteps = steps;
        finish.TreatmentStepCount = steps.Count;

        return finish;
    }
}
