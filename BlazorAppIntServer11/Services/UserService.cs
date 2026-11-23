namespace BlazorAppIntServer11.Services;

public class UserService(IDbContextFactory<AppDbContext> contextFactory, IPasswordHasher<User> passwordHasher)
{
    public async Task<Guid> RegisterAsync(RegisterModel model)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var email = model.Email.Trim().ToLowerInvariant();
        var emailExists = await context.Users.AnyAsync(x => x.Email == email);
        //if (emailExists)
        //    throw new AppException("این ایمیل قبلا ثبت نام شده است");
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
}
