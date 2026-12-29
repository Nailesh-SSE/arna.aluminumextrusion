using Arna.Aluminium.Extrusion.Api.Controllers.CoreController;
using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Api;

public class ProcessRouteApiControllerTests
{
    private class FakeSender : ISender
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is CreateProcessRouteMasterCommand cmd)
            {
                if (cmd.Dto.Steps == null || cmd.Dto.Steps.Count == 0)
                {
                    return Task.FromResult((TResponse)(object)Result<int>.Failure("At least one operation step required."));
                }
                return Task.FromResult((TResponse)(object)Result<int>.Success(101, "Route created successfully."));
            }

            if (request is UpdateProcessRouteMasterCommand uCmd)
            {
                if (uCmd.Dto.Id <= 0)
                {
                    return Task.FromResult((TResponse)(object)Result.Failure("Invalid route ID."));
                }
                return Task.FromResult((TResponse)(object)Result.Success("Route updated successfully."));
            }

            if (request is DeleteProcessRouteMasterCommand dCmd)
            {
                return Task.FromResult((TResponse)(object)Result.Success("Route deleted."));
            }

            if (request is GetProcessRouteMasterByIdQuery qById)
            {
                if (qById.Id == 999)
                {
                    return Task.FromResult((TResponse)(object)null!);
                }
                var dto = new ProcessRouteMasterDto
                {
                    Id = qById.Id,
                    RouteCode = "RT-API-01",
                    RouteName = "API Test Route",
                    Steps = new List<ProcessRouteStepDto>
                    {
                        new() { SequenceNo = 10, ProcessName = "Extrusion" }
                    }
                };
                return Task.FromResult((TResponse)(object)dto);
            }

            if (request is GetAllProcessRouteMastersQuery)
            {
                var list = new List<ProcessRouteMasterDto>
                {
                    new() { Id = 1, RouteCode = "RT-01", RouteName = "Route 1", StepCount = 3 }
                };
                return Task.FromResult((TResponse)(object)list);
            }

            return Task.FromResult(default(TResponse)!);
        }

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
        {
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task Controller_Create_WhenValid_ReturnsOkWithSuccessResult()
    {
        var sender = new FakeSender();
        var controller = new ProcessRouteMasterController(sender);

        var dto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-API-TEST",
            RouteName = "API Test Route",
            Steps = new List<CreateProcessRouteStepDto> { new() { SequenceNo = 10, ProcessId = 1 } }
        };

        var actionResult = await controller.Create(dto);
        var okResult = actionResult.Result as OkObjectResult;

        Assert.NotNull(okResult);
        Assert.Equal(200, okResult.StatusCode);

        var res = okResult.Value as Result<int>;
        Assert.NotNull(res);
        Assert.True(res.IsSuccess);
        Assert.Equal(101, res.Data);
    }

    [Fact]
    public async Task Controller_Create_WhenZeroSteps_ReturnsBadRequestWithFailure()
    {
        var sender = new FakeSender();
        var controller = new ProcessRouteMasterController(sender);

        var dto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-API-EMPTY",
            RouteName = "API Empty Route",
            Steps = new List<CreateProcessRouteStepDto>()
        };

        var actionResult = await controller.Create(dto);
        var badRequestResult = actionResult.Result as BadRequestObjectResult;

        Assert.NotNull(badRequestResult);
        Assert.Equal(400, badRequestResult.StatusCode);

        var res = badRequestResult.Value as Result<int>;
        Assert.NotNull(res);
        Assert.False(res.IsSuccess);
        Assert.Contains("At least one operation step required", res.Message);
    }

    [Fact]
    public async Task Controller_GetById_WhenNotFound_ReturnsNotFound()
    {
        var sender = new FakeSender();
        var controller = new ProcessRouteMasterController(sender);

        var actionResult = await controller.GetById(999);
        var notFoundResult = actionResult.Result as NotFoundResult;

        Assert.NotNull(notFoundResult);
        Assert.Equal(404, notFoundResult.StatusCode);
    }

    [Fact]
    public void HttpRequestScopeExtensions_WhenGlobalAdmin_ResolvesQueryOverrides()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Is-Global"] = "true";
        httpContext.Request.Headers["X-Branch-Id"] = "1";
        httpContext.Request.Headers["X-Plant-Id"] = "1";

        // Query requests Branch 2, Plant 2
        var (comp, plant) = httpContext.Request.ResolveScope(queryBranchId: 2, queryPlantId: 2);

        Assert.Equal(2, comp);
        Assert.Equal(2, plant);
    }

    [Fact]
    public void HttpRequestScopeExtensions_WhenPlantUser_PinsToUserHeaders()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Is-Global"] = "false";
        httpContext.Request.Headers["X-Branch-Id"] = "1";
        httpContext.Request.Headers["X-Plant-Id"] = "1";

        // User attempts to tamper by querying Branch 99
        var (comp, plant) = httpContext.Request.ResolveScope(queryBranchId: 99, queryPlantId: 0);

        // Non-global must be pinned to header BranchId = 1
        Assert.Equal(1, comp);
        Assert.Equal(1, plant);
    }
}
