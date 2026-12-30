using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/machineprocessmapping")]
public class MachineProcessMappingController : ControllerBase
{
    private readonly ISender _sender;

    public MachineProcessMappingController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<MachineProcessMappingDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int machineId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllMachineProcessMappingsQuery(effBranchId, machineId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MachineProcessMappingDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetMachineProcessMappingByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-machine/{machineId:int}")]
    public async Task<ActionResult<List<MachineProcessMappingDto>>> GetByMachine(int machineId)
    {
        var result = await _sender.Send(new GetMachineProcessMappingsByMachineQuery(machineId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateMachineProcessMappingDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateMachineProcessMappingCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateMachineProcessMappingDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateMachineProcessMappingCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteMachineProcessMappingCommand(id, Request.ResolveUserId(1)));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
