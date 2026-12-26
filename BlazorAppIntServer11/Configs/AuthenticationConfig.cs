namespace BlazorAppIntServer11.Configs;

public static class AuthenticationConfig
{
    public static IServiceCollection AddCookieAuthentication(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Login";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(2);
                options.Cookie.Name = "BlazorAppIntServer11.Cookie.Name";
                options.AccessDeniedPath = "/AccessDenied";
            });
        return serviceCollection;
    }
}