namespace BlazorAppIntServer11.Services;

public class UserService(IDbContextFactory<AppDbContext> contextFactory, IPasswordHasher<User> passwordHasher)
{
    public async Task<Guid> RegisterAsync(RegisterModel vm)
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

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return null;

        await using var context = await contextFactory.CreateDbContextAsync();
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await context.Users.SingleOrDefaultAsync(x => x.Email == normalizedEmail);
        if (user is null)
            return null;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
