namespace BlazorAppIntServer11.Configs;

public static class DatabaseConfig
{
    public static IServiceCollection AddDataBase(this IServiceCollection serviceCollection, string connectionString)
    {
        serviceCollection.AddDbContextFactory<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
        return serviceCollection;
    }
}