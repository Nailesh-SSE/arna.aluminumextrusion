using Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Machine.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/machine")]
public class MachineController : ControllerBase
{
    private readonly ISender _sender;

    public MachineController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<MachineDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId) = Request.ResolveScope(branchId, plantId);
        var result = await _sender.Send(new GetAllMachinesQuery(effBranchId, effPlantId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MachineDto>> GetById(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetMachineByIdQuery(id, effBranchId));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-plant/{plantId:int}")]
    public async Task<ActionResult<List<MachineDto>>> GetByPlant(int plantId)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(0, plantId);
        var result = await _sender.Send(new GetMachinesByPlantQuery(effPlantId, effBranchId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateMachineDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0 && dto.PlantId <= 0) dto.PlantId = effPlantId;
        var result = await _sender.Send(new CreateMachineCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateMachineDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0 && dto.PlantId <= 0) dto.PlantId = effPlantId;
        var result = await _sender.Send(new UpdateMachineCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteMachineCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("upload-image")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<Result<string>>> UploadImage(IFormFile file, [FromServices] Arna.Aluminium.Extrusion.Api.Services.IFileStorageService fileStorage)
    {
        var result = await fileStorage.SaveImageAsync(file, "machine");
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
