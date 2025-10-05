using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SportGoApi.Data;
using Backend.Data; // ✅ Importante: para AnalisisDbContext
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// 🔹 CONFIGURACIÓN DE SERVICIOS
// ============================================

// Controladores
builder.Services.AddControllers();

// 🔸 CORS: permitir peticiones desde el frontend (React o Vite)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")  // URL del frontend
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // habilita cookies o auth cross-domain
    });
});

// ============================================
// 🔸 CONEXIONES A BASES DE DATOS
// ============================================

// 1️⃣ Conexión principal: Sistema de autenticación
var sportGoConnection = builder.Configuration.GetConnectionString("SportGoDB");
builder.Services.AddDbContext<SportGoDbContext>(options =>
    options.UseMySql(sportGoConnection, ServerVersion.AutoDetect(sportGoConnection), mySqlOptions =>
    {
        mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
    })
    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
);

// 2️⃣ Conexión secundaria: Sistema de análisis léxico
var analisisConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AnalisisDbContext>(options =>
    options.UseMySql(analisisConnection, ServerVersion.AutoDetect(analisisConnection))
);

// ============================================
// 🔸 CONFIGURACIÓN DE JWT
// ============================================
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// ============================================
// 🔸 SWAGGER (Documentación + JWT)
// ============================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SportGo API",
        Version = "v1",
        Description = "API de autenticación y análisis léxico (integrado)"
    });

    // 🔐 Autenticación JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingrese el token JWT con el prefijo 'Bearer'. Ejemplo: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// ============================================
// 🔹 CONSTRUCCIÓN DEL PIPELINE
// ============================================

var app = builder.Build();

// Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SportGo API v1");
    });
}

app.UseHttpsRedirection();

// 🔸 Activar CORS antes de los controladores
app.UseCors("AllowFrontend");

// 🔸 Autenticación + autorización
app.UseAuthentication();
app.UseAuthorization();

// 🔸 Mapear controladores
app.MapControllers();

// ============================================
// 🔹 EJECUCIÓN
// ============================================

app.Run();
