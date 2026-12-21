namespace BlazorAppIntServer11.Pages.User;

public partial class Login(HttpContext context, UserService userService)
{
    [SupplyParameterFromQuery(Name = "error")]
    private string? Error { get; set; }

    private async Task<IResult> Submit()
    {
        var form = await context.Request.ReadFormAsync();
        var user = await userService.AuthenticateAsync(form["Email"].ToString(), form["Password"].ToString());
        if (user is null)
            return Results.Redirect("/Login?error=1");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.IsAdmin ? Constants.AdminRole : Constants.UserRole)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return Results.Redirect("/");
    }
}