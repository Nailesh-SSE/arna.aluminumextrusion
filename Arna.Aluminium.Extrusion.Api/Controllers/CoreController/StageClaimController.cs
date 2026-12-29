using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/stageclaim")]
public class StageClaimController : ControllerBase
{
    private readonly ISender _sender;
    public StageClaimController(ISender sender) => _sender = sender;

    [HttpPost("claim")]
    public async Task<ActionResult<Result>> Claim([FromBody] ClaimStageTaskDto dto)
    {
        int userId = Request.ResolveUserId(dto.UserId);
        var result = await _sender.Send(new ClaimStageTaskCommand(dto.StageType, dto.RecordId, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("release")]
    public async Task<ActionResult<Result>> Release([FromBody] ClaimStageTaskDto dto)
    {
        int userId = Request.ResolveUserId(dto.UserId);
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        bool allowOverride = !filterByUserId.HasValue;
        var result = await _sender.Send(new ReleaseStageTaskClaimCommand(dto.StageType, dto.RecordId, userId, allowOverride));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
