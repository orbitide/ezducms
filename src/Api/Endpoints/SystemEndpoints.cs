using EzduCms.Framework.Modules;

namespace EzduCms.Api.Endpoints;

public static class SystemEndpoints
{
    public static IEndpointRouteBuilder MapSystemEndpoints(
        this IEndpointRouteBuilder endpoints,
        IReadOnlyCollection<IModule> modules)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        ArgumentNullException.ThrowIfNull(modules);

        endpoints.MapGet("/api/v1/system/status", () =>
                TypedResults.Ok(new SystemStatusResponse(
                    "ezducms-api",
                    "healthy",
                    modules.Select(module => module.Name).Order().ToArray())))
            .WithName("GetSystemStatus")
            .WithTags("System")
            .Produces<SystemStatusResponse>();

        return endpoints;
    }
}

public sealed record SystemStatusResponse(
    string Service,
    string Status,
    IReadOnlyCollection<string> Modules);
