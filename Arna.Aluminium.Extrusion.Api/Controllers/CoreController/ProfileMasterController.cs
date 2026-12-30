using Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/profilemaster")]
public class ProfileMasterController : ControllerBase
{
    private readonly ISender _sender;

    public ProfileMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ProfileMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllProfilesQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProfileMasterDto>> GetById(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetProfileByIdQuery(id, effBranchId));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProfileMasterDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreateProfileMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateProfileMasterDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdateProfileMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new DeleteProfileMasterCommand(id, effBranchId, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
