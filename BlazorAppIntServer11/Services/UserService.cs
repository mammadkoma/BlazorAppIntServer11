using System.Security.Claims;

namespace BlazorAppIntServer11.Services;

public class UserService(IDbContextFactory<AppDbContext> contextFactory, IPasswordHasher<User> passwordHasher)
{
    public async Task<Guid> Register(RegisterModel vm)
    {
        await using var dbContext = await contextFactory.CreateDbContextAsync();
        if (await dbContext.Users.AnyAsync(x => x.Email == vm.Email))
            throw new AppException("این ایمیل قبلاً ثبت شده است");
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = vm.FullName.Trim(),
            Email = vm.Email.Trim().ToLowerInvariant(),
            IsAdmin = vm.Email.Trim().ToLowerInvariant() == "komaei@live.com" ? true : false
        };
        user.PasswordHash = passwordHasher.HashPassword(user, vm.Password);
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        return user.Id;
    }

    public async Task<ClaimsPrincipal> Login(LoginModel vm)
    {
        await using var dbContext = await contextFactory.CreateDbContextAsync();
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == vm.Email.Trim().ToLower());
        if (user is null)
            throw new AppException("ایمیل یا رمز عبور اشتباه است");
        var passwordVerificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, vm.Password);
        if (passwordVerificationResult == PasswordVerificationResult.Failed)
            throw new AppException("ایمیل یا رمز عبور اشتباه است");
        if (passwordVerificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, vm.Password);
            await dbContext.SaveChangesAsync();
        }
        var claims = new List<Claim>
        {
            new(Constants.UserIdClaim, user.Id.ToString()),
            new(Constants.FullNameClaim, user.FullName),
            new(Constants.EmailClaim, user.Email),
            new(Constants.RoleClaim, user.IsAdmin ? Constants.AdminRole : Constants.UserRole)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, Constants.FullNameClaim, Constants.RoleClaim);
        var principal = new ClaimsPrincipal(identity);
        return principal;
    }
}
