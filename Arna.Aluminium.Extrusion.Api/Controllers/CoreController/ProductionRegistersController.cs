using Arna.Aluminium.Extrusion.Application.Core.ProductionRegisters;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/production-registers")]
public sealed class ProductionRegistersController(ISender sender) : ControllerBase
{
    [HttpGet("{module:int}")]
    public async Task<ActionResult<Result<List<ProductionRegisterDto>>>> List(int module, CancellationToken cancellationToken,
        [FromQuery] int beforeId = int.MaxValue)
    {
        var result = await sender.Send(new GetProductionRegisterQuery(module, beforeId, int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value)), cancellationToken);
        return result.IsSuccess ? Ok(result) : StatusCode(403, result);
    }
    [HttpGet("my-work/transfer-receipts")]
    public async Task<ActionResult<Result<List<TransferReceiptTaskDto>>>> MyTransferReceipts(
        CancellationToken cancellationToken, [FromQuery] int afterId = 0)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await sender.Send(new GetMyTransferReceiptsQuery(userId, afterId), cancellationToken);
        return result.IsSuccess ? Ok(result) : StatusCode(403, result);
    }
}
