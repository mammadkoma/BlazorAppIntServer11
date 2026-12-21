namespace BlazorAppIntServer11.Services;

public class UserService(IDbContextFactory<AppDbContext> contextFactory, IPasswordHasher<User> passwordHasher)
{
    public async Task<Guid> RegisterAsync(RegisterModel model)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var email = model.Email.Trim().ToLowerInvariant();
        var emailExists = await context.Users.AnyAsync(x => x.Email == email);
        if (emailExists)
            return Guid.Empty;
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = model.FullName.Trim(),
            Email = email,
            IsAdmin = false
        };
        user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        context.Users.Add(user);
        await context.SaveChangesAsync();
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
