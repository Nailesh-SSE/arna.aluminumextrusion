using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Customer.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/customer")]
public class CustomerController : ControllerBase
{
    private readonly ISender _sender;

    public CustomerController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<CustomerDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetAllCustomersQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetCustomerByIdQuery(id, effBranchId));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id:int}/addresses")]
    public async Task<ActionResult<List<CustomerDeliveryAddressDto>>> GetAddresses(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetCustomerDeliveryAddressesQuery(id, effBranchId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateCustomerDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreateCustomerCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateCustomerDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdateCustomerCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new DeleteCustomerCommand(id, effBranchId, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("address/create")]
    public async Task<ActionResult<Result<int>>> CreateAddress([FromBody] CreateCustomerDeliveryAddressDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreateCustomerDeliveryAddressCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("address/update")]
    public async Task<ActionResult<Result>> UpdateAddress([FromBody] UpdateCustomerDeliveryAddressDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdateCustomerDeliveryAddressCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("address/delete/{id:int}")]
    public async Task<ActionResult<Result>> DeleteAddress(int id)
    {
        var result = await _sender.Send(new DeleteCustomerDeliveryAddressCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
