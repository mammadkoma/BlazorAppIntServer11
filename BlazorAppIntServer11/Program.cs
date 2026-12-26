var builder = WebApplication.CreateBuilder(args);
// Services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDataBase(builder.Configuration.GetConnectionString("CS")!); // Db
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddCookieAuthentication(); // Authentication
builder.Services.AddAuthorization();
builder.Services.AddMudBlazor(); // MudBlazor
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>(); // Password Hasher
builder.Services.RegisterServices(); // Services
builder.Host.ConfigureHostOptions(options => options.ShutdownTimeout = TimeSpan.FromSeconds(30)); // Circuit
builder.Services.Configure<ShutdownCircuitOptions>(options => options.ShutdownTimeout = TimeSpan.FromSeconds(10));
builder.Services.AddSingleton<CircuitShutdownService>();
builder.Services.TryAddEnumerable(ServiceDescriptor.Scoped<CircuitHandler, ShutdownCircuitHandler>());
var app = builder.Build();
// HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts(); // The default HSTS value is 30 days https://aka.ms/aspnetcore-hsts.
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();