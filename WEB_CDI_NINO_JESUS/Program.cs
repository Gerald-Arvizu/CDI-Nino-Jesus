using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.Authorization;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

var builder = WebApplication.CreateBuilder(args);

// Todas las acciones MVC requieren una sesión, salvo las marcadas AllowAnonymous.
var authenticatedUsersPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter(authenticatedUsersPolicy));
});

builder.Services.AddAuthorization(options =>
{
    foreach (var permission in WebPermissions.All)
    {
        options.AddPolicy(permission, policy =>
        {
            policy
                .RequireAuthenticatedUser()
                .RequireClaim(WebPermissions.ClaimType, permission);
        });
    }

    options.AddPolicy(WebPermissions.PersonalAccess, policy =>
    {
        policy
            .RequireAuthenticatedUser()
            .RequireAssertion(context =>
                context.User.HasAnyPermission(WebPermissions.PersonalSections));
    });
});

// Mantener claves propias de esta aplicación para cookies y antiforgery.
// El almacén dedicado evita claves antiguas de otros procesos o perfiles.
var dataProtection = builder.Services
    .AddDataProtection()
    .SetApplicationName("WEB_CDI_NINO_JESUS");

if (OperatingSystem.IsWindows())
{
    var keyDirectory = builder.Configuration["DataProtection:KeyDirectory"];
    if (string.IsNullOrWhiteSpace(keyDirectory))
    {
        keyDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CDI-Nino-Jesus",
            "WEB_CDI_NINO_JESUS",
            "DataProtection-Keys");
    }

    dataProtection
        .PersistKeysToFileSystem(new DirectoryInfo(keyDirectory))
        .ProtectKeysWithDpapi();
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ApiBearerTokenHandler>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".CDI.NinoJesus.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;
    });

// HttpClient para comunicarse con la API
builder.Services.AddHttpClient("API", client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? "https://cdi-nino-jesus.onrender.com";
    client.BaseAddress = new Uri(baseUrl.EndsWith('/') ? baseUrl : $"{baseUrl}/");
}).AddHttpMessageHandler<ApiBearerTokenHandler>();

var app = builder.Build();

// Configuración del entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.CacheControl = "no-store, no-cache, max-age=0";
            context.Response.Headers.Pragma = "no-cache";
            context.Response.Headers.Expires = "0";
            return Task.CompletedTask;
        });
    }

    await next();
});

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
