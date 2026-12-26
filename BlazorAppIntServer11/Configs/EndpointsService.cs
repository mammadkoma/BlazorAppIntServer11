using Microsoft.AspNetCore.Antiforgery;

namespace BlazorAppIntServer11.Configs;

public static class EndpointsService
{
    public static void MapAppEndpoints(this WebApplication app)
    {
        app.MapPost("/endpoint/login", async (HttpContext context, UserService userService, IAntiforgery antiforgery) =>
        {
            await antiforgery.ValidateRequestAsync(context);
            var form = await context.Request.ReadFormAsync();
            var claimsPrincipalResult = await userService.Login(new LoginModel { Email = form["Email"].ToString().Trim().ToLower(), Password = form["Password"].ToString() });
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipalResult);
            return Results.LocalRedirect("/");
        });
    }
}