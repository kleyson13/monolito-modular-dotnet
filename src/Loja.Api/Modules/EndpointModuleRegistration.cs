namespace Loja.Api.Modules;

internal static class EndpointModuleRegistration
{
    public static IEndpointRouteBuilder MapEndpointModules(this IEndpointRouteBuilder routes)
    {
        var modules = typeof(EndpointModuleRegistration).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false } && typeof(IEndpointModule).IsAssignableFrom(type))
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(type => (IEndpointModule)Activator.CreateInstance(type)!);

        foreach (var module in modules)
        {
            module.MapEndpoints(routes);
        }

        return routes;
    }
}
