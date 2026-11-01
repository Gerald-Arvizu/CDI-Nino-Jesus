using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using System.Security.Claims;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


// ==========================================
// SERVICIOS DE LA API
// ==========================================

builder.Services.AddEndpointsApiExplorer();


// ==========================================
// SWAGGER
// ==========================================

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description =
            "Ingrese el token JWT obtenido mediante /api/Auth/login."
    });

    options.OperationFilter<JwtSecurityOperationFilter>();
});


// ==========================================
// CONTROLADORES
// ==========================================

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });


// ==========================================
// CONTEXTO PRINCIPAL
// ==========================================

builder.Services.AddDbContext<CdiNinoJesusContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "ConexionPostgreSQL"
        )
    ));
builder.Services.AddScoped<API_CDI_NINO_JESUS.Services.RegistroIntegralMatriculaService>();


// ==========================================
// CONTEXTO DE PERSONAL
// ==========================================

builder.Services.AddDbContext<CdiPersonalContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "ConexionPostgreSQL"
        )
    ));


// ==========================================
// CONFIGURACIÓN JWT
// ==========================================

var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "La clave JWT no está configurada."
    );
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)
                    ),

                ValidateIssuer = false,

                ValidateAudience = false,

                ValidateLifetime = true,

                ClockSkew = TimeSpan.Zero
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdValue, out var userId))
                {
                    context.Fail("El token no identifica una cuenta válida.");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<CdiNinoJesusContext>();
                var user = await db.Usuarios.AsNoTracking()
                    .Include(u => u.IdRolNavigation).ThenInclude(r => r.IdPermisos)
                    .Include(u => u.UsuarioPermisos).ThenInclude(up => up.Permiso)
                    .FirstOrDefaultAsync(u => u.IdUsuario == userId && u.Activo);
                if (user is null)
                {
                    context.Fail("La cuenta no existe o está inactiva.");
                    return;
                }

                var identity = context.Principal?.Identity as ClaimsIdentity;
                if (identity is null)
                {
                    context.Fail("No se pudo validar la identidad del token.");
                    return;
                }

                foreach (var oldClaim in identity.FindAll(ApiPermissions.ClaimType).ToList()) identity.RemoveClaim(oldClaim);
                foreach (var oldRole in identity.FindAll(ClaimTypes.Role).ToList()) identity.RemoveClaim(oldRole);
                identity.AddClaim(new Claim(ClaimTypes.Role, user.IdRolNavigation.NombreRol));

                var permissions = user.IdRolNavigation.IdPermisos.Select(p => p.NombrePermiso).ToHashSet(StringComparer.Ordinal);
                foreach (var direct in user.UsuarioPermisos)
                {
                    if (direct.Permitido) permissions.Add(direct.Permiso.NombrePermiso);
                    else permissions.Remove(direct.Permiso.NombrePermiso);
                }
                foreach (var permission in permissions) identity.AddClaim(new Claim(ApiPermissions.ClaimType, permission));
            }
        };
    });


builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    foreach (var permission in ApiPermissions.All)
    {
        options.AddPolicy(permission, policy =>
        {
            policy
                .RequireAuthenticatedUser()
                .RequireClaim(ApiPermissions.ClaimType, permission);
        });
    }
});


// ==========================================
// CONSTRUIR APLICACIÓN
// ==========================================

var app = builder.Build();


// ==========================================
// SWAGGER
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// ==========================================
// HTTPS
// ==========================================

app.UseHttpsRedirection();


// ==========================================
// AUTENTICACIÓN
// ==========================================

app.UseAuthentication();


// ==========================================
// AUTORIZACIÓN
// ==========================================

app.UseAuthorization();


// ==========================================
// CONTROLADORES
// ==========================================

app.MapControllers();


// ==========================================
// EJECUTAR
// ==========================================

app.Run();

public sealed class JwtSecurityOperationFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var allowsAnonymous =
            context.MethodInfo
                .GetCustomAttributes(inherit: true)
                .OfType<IAllowAnonymous>()
                .Any()
            || context.MethodInfo.DeclaringType?
                .GetCustomAttributes(inherit: true)
                .OfType<IAllowAnonymous>()
                .Any() == true;

        if (allowsAnonymous)
        {
            return;
        }

        operation.Security ??= [];
        operation.Security.Add(
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(
                    "Bearer",
                    context.Document
                )] = []
            }
        );
    }
}
