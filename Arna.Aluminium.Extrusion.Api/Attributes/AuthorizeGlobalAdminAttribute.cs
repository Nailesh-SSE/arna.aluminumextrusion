using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Arna.Aluminium.Extrusion.Api.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeGlobalAdminAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var sender = context.HttpContext.RequestServices.GetRequiredService<ISender>();

        if (int.TryParse(context.HttpContext.Request.Headers["X-User-Id"].FirstOrDefault(), out int userId) && userId > 0)
        {
            if (await sender.Send(new CheckGlobalAdminAccessQuery(userId)))
            {
                await next();
                return;
            }
        }

        context.Result = new ObjectResult(Result.Failure("Access denied. This resource is strictly reserved for Global Administrators."))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}
