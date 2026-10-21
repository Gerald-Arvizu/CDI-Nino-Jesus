using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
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

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer",
                document
            )] = []
        });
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
    });


builder.Services.AddAuthorization();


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