using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Prueba.Plataforma.Back.Datos.Context;
using Prueba.Plataforma.Back.Service.Implementaciones.Operacion;
using Prueba.Plataforma.Back.Service.Implementaciones.Seguridad;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Seguridad;
using Prueba.Plataforma.Back.Service.Mappings;
using Prueba.Plataforma.Back.Service.Security;

var builder = WebApplication.CreateBuilder(args);

// BLOQUE 1 � Base de datos
builder.Services.AddDbContext<PruebaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BD_prueba")));

// BLOQUE 2 � AutoMapper
builder.Services.AddAutoMapper(typeof(SeguridadProfile), typeof(OperacionProfile));

// BLOQUE 3 � Servicios de negocio
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEquipoService, EquipoService>();
builder.Services.AddScoped<IPartidoService, PartidoService>();
builder.Services.AddScoped<IGolService, GolService>();
builder.Services.AddScoped<ITablaPosicionesService, TablaPosicionesService>();

var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtExpiredHours = builder.Configuration["Jwt:ExpiredHours"] ?? "8";

builder.Services.AddSingleton<IJwtAuthenticationService>(
    new JwtAuthenticationService(jwtKey, jwtExpiredHours));

// BLOQUE 4 � Autenticaci�n JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization();

// BLOQUE 5 � CORS
const string corsPolicy = "PruebaFrontend";

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// BLOQUE 6 � Controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingresa el token con el prefijo: Bearer {tu_token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Pipeline de middlewares (orden importa)
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors(corsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

