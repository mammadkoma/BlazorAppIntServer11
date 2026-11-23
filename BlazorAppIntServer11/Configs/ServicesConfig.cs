namespace BlazorAppIntServer11.Configs;

public static class ServicesConfig
{
    public static IServiceCollection RegisterServices(this IServiceCollection serviceCollection)
    {
        var appServices = typeof(Program).Assembly.GetTypes().Where(x => x.Name.EndsWith("Service") && x.IsClass && !x.IsAbstract);
        foreach (var appService in appServices)
            serviceCollection.AddScoped(appService);
        return serviceCollection;
    }
}