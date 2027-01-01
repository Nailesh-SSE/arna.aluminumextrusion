using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController, Route("api/tooling-recovery"), Authorize(AuthenticationSchemes = "ProductionSession")]
public sealed class ToolingRecoveryController(IApplicationDbContext context) : ControllerBase
{
    private int Actor => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    [HttpGet("{stage}/{id:int}")]
    public async Task<ActionResult<Result<string>>> Check(string stage, int id, CancellationToken ct)
    {
        var (row, decision) = await new ToolingRecovery(context).Load(stage, id, Actor, Request.ResolveRoleId(), ct);
        if (row == null) return Ok(Result<string>.Failure("You need edit permission for this stage and plant."));
        if (decision?.RecoveredUtc != null || (decision == null && row is not DieTrial { RecoveryToken: null, RecoveryHistory: null }))
            return Ok(Result<string>.Failure("No recoverable decision is available."));
        return Ok(Result<string>.Success(ToolingRecovery.Stamp(row, decision)));
    }

    public record Input(string Stamp, bool Restart, string Reason);
    [HttpPost("{stage}/{id:int}")]
    public async Task<ActionResult<Result>> Recover(string stage, int id, Input input, CancellationToken ct) =>
        Ok(await new ToolingRecovery(context).Apply(stage, id, input.Stamp, input.Restart, input.Reason, Actor, Request.ResolveRoleId(), ct));
}
