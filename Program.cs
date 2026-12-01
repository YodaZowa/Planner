using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Planner.Auth;
using Planner.Components;
using Planner.Data;
using Planner.Features;

var configureUser = args is ["--configure-user"];
var builder = WebApplication.CreateBuilder(configureUser ? [] : args);

var connectionString = builder.Configuration.GetConnectionString("Planner");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("Configurează întâi ConnectionStrings:Planner. Vezi README.md.");
    return 1;
}

builder.Services.AddDbContextFactory<PlannerDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<PlannerWorkspace>();
builder.Services.AddScoped<WorkspaceDocuments>();
builder.Services.AddScoped<WorkspaceMeetings>();
builder.Services.AddScoped<LocalAccounts>();
builder.Services.AddScoped<IPasswordHasher<PlannerUser>, PasswordHasher<PlannerUser>>();

var securePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.Cookie.Name = "Planner.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = securePolicy;
    });
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = securePolicy);
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddProblemDetails();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1)
        }));
});

await using var app = builder.Build();
if (configureUser)
{
    await using var scope = app.Services.CreateAsyncScope();
    return await InitialAccount.RunAsync(scope.ServiceProvider.GetRequiredService<LocalAccounts>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapAccountEndpoints();
app.MapAttachmentDownloads();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await app.RunAsync();
return 0;
