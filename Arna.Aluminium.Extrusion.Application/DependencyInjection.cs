using Arna.Aluminium.Extrusion.Application.Common.Behaviors;
using Arna.Aluminium.Extrusion.Application.Common.Remarks;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Arna.Aluminium.Extrusion.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddValidatorsFromAssembly(assembly);

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ToolingBehavior<,>));
        });

        services.AddScoped<IDieLifecycleWorkflowService, DieLifecycleWorkflowService>();
        services.AddScoped<IMaterialWorkflowService, MaterialWorkflowService>();
        services.AddScoped<IWorkflowGuardService, WorkflowGuardService>();
        services.AddScoped<IRemarkEntityResolver, RemarkEntityResolver>();
        services.AddScoped<IEntityRemarkLogger, EntityRemarkLogger>();

        return services;
    }
}
