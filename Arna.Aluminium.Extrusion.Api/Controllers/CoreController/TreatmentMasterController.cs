using Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/treatmentmaster")]
public class TreatmentMasterController : ControllerBase
{
    private readonly ISender _sender;

    public TreatmentMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<TreatmentMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllTreatmentsQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TreatmentMasterDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetTreatmentByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateTreatmentMasterDto dto)
    {
        var result = await _sender.Send(new CreateTreatmentMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateTreatmentMasterDto dto)
    {
        var result = await _sender.Send(new UpdateTreatmentMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteTreatmentMasterCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
