using FisioTrackWeb.Application;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Infrastructure;
using FisioTrackWeb.Infrastructure.Data;
using FisioTrackWeb.Infrastructure.Hubs;
using FisioTrackWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FisioTrack API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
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

// Layers Configuration
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PoliticaReact", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://fisiotrack-frontend.vercel.app"
            )
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/Hub/NotificacionesHub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSignalR();

var app = builder.Build();

// Apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FisioTrackDbContext>();
    
    // Wait for database to be ready
    var maxRetries = 30;
    var retryCount = 0;
    while (retryCount < maxRetries)
    {
        try
        {
            dbContext.Database.Migrate();
            
            // Seed data for Tipos de Cita if empty
            if (!await dbContext.TiposCitas.AnyAsync())
            {
                dbContext.TiposCitas.AddRange(
                    new TipoCita
                    {
                        Nombre = "Diagnóstico",
                        Descripcion = "Cita inicial de diagnóstico del paciente",
                        DuracionMinutos = 60,
                        ColorHex = "#FF9800",
                        RequiereDiagnostico = false,
                        EsActivo = true
                    },
                    new TipoCita
                    {
                        Nombre = "Sesión",
                        Descripcion = "Sesión de tratamiento fisioterapéutico",
                        DuracionMinutos = 45,
                        ColorHex = "#4CAF50",
                        RequiereDiagnostico = true,
                        EsActivo = true
                    }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed Roles if empty
            if (!await dbContext.Roles.AnyAsync())
            {
                dbContext.Roles.AddRange(
                    new Rol { NombreRol = "Administrador" },
                    new Rol { NombreRol = "Paciente" },
                    new Rol { NombreRol = "Fisioterapeuta" },
                    new Rol { NombreRol = "Recepcionista" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed TipoDocumentoPersona if empty
            if (!await dbContext.TipoDocumentoPersonas.AnyAsync())
            {
                dbContext.TipoDocumentoPersonas.AddRange(
                    new TipoDocumentoPersona { TipoDocumento = "CC (Cédula de Ciudadanía)" },
                    new TipoDocumentoPersona { TipoDocumento = "CE (Cédula de Extranjería)" },
                    new TipoDocumentoPersona { TipoDocumento = "Pasaporte" },
                    new TipoDocumentoPersona { TipoDocumento = "TI (Tarjeta de Identidad)" },
                    new TipoDocumentoPersona { TipoDocumento = "PEP (Permiso Especial de Permanencia)" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed Estado_Civil if empty
            if (!await dbContext.Estado_Civiles.AnyAsync())
            {
                dbContext.Estado_Civiles.AddRange(
                    new Estado_Civil { EstadoCivil = "Soltero" },
                    new Estado_Civil { EstadoCivil = "Casado" },
                    new Estado_Civil { EstadoCivil = "Divorciado" },
                    new Estado_Civil { EstadoCivil = "Viudo" },
                    new Estado_Civil { EstadoCivil = "Unión Libre" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed Genero if empty
            if (!await dbContext.Generos.AnyAsync())
            {
                dbContext.Generos.AddRange(
                    new Genero { Nombre_Genero = "Masculino" },
                    new Genero { Nombre_Genero = "Femenino" },
                    new Genero { Nombre_Genero = "Otro" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed TipoDeSangre if empty
            if (!await dbContext.TiposDeSangre.AnyAsync())
            {
                dbContext.TiposDeSangre.AddRange(
                    new TipoDeSangre { NombreTipo = "A+" },
                    new TipoDeSangre { NombreTipo = "A-" },
                    new TipoDeSangre { NombreTipo = "B+" },
                    new TipoDeSangre { NombreTipo = "B-" },
                    new TipoDeSangre { NombreTipo = "O+" },
                    new TipoDeSangre { NombreTipo = "O-" },
                    new TipoDeSangre { NombreTipo = "AB+" },
                    new TipoDeSangre { NombreTipo = "AB-" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed Estado_Citas if empty
            if (!await dbContext.EstadosCitas.AnyAsync())
            {
                dbContext.EstadosCitas.AddRange(
                    new Estado_Citas { NombreEstado = "Pendiente" },
                    new Estado_Citas { NombreEstado = "Confirmada" },
                    new Estado_Citas { NombreEstado = "Cancelada" },
                    new Estado_Citas { NombreEstado = "Completada" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed Estado_PlanTratamiento if empty
            if (!await dbContext.EstadosPlanTratamiento.AnyAsync())
            {
                dbContext.EstadosPlanTratamiento.AddRange(
                    new Estado_PlanTratamiento { NombreEstadoTratamientos = "Activo", Descripcion = "Plan de tratamiento en ejecución" },
                    new Estado_PlanTratamiento { NombreEstadoTratamientos = "Completado", Descripcion = "Plan de tratamiento finalizado" },
                    new Estado_PlanTratamiento { NombreEstadoTratamientos = "Cancelado", Descripcion = "Plan de tratamiento cancelado" },
                    new Estado_PlanTratamiento { NombreEstadoTratamientos = "En Evaluación", Descripcion = "Plan de tratamiento en fase de evaluación" }
                );
                await dbContext.SaveChangesAsync();
            }

            // Seed Admin user if no admin exists
            if (!await dbContext.Usuarios.AnyAsync(u => u.Email == "Admin@gmail.com"))
            {
                var adminRole = await dbContext.Roles.FirstOrDefaultAsync(r => r.NombreRol == "Administrador");
                if (adminRole != null)
                {
                    var adminPersona = new Administrador
                    {
                        Numero_Documento = "0000000000",
                        Primer_Nombre = "Admin",
                        Segundo_Nombre = "",
                        Primer_Apellido = "FisioTrack",
                        Segundo_Apellido = "",
                        CorreoElectronico = "Admin@gmail.com",
                        Telefono = "0000000000",
                        FechaCreacion = DateTime.UtcNow
                    };
                    dbContext.Administradores.Add(adminPersona);
                    await dbContext.SaveChangesAsync();

                    var adminUser = new Usuario
                    {
                        Email = "Admin@gmail.com",
                        HashsContraseña = BCrypt.Net.BCrypt.HashPassword("Admin123"),
                        RolId = adminRole.Id,
                        PersonaId = adminPersona.Id,
                        Activo = true
                    };
                    dbContext.Usuarios.Add(adminUser);
                    await dbContext.SaveChangesAsync();
                }
            }

            break;
        }
        catch (Exception)
        {
            retryCount++;
            Console.WriteLine($"Database not ready. Retrying ({retryCount}/{maxRetries})...");
            Thread.Sleep(2000);
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI();

// Comment out HTTPS redirection for development
app.UseHttpsRedirection();

app.UseCors("PoliticaReact");

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        if (!context.Response.Headers.ContainsKey("Access-Control-Allow-Origin"))
        {
            context.Response.Headers["Access-Control-Allow-Origin"] = "https://fisiotrack-frontend.vercel.app";
            context.Response.Headers["Access-Control-Allow-Credentials"] = "true";
        }
        var innerMessage = ex.InnerException?.Message;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Ocurrió un error interno en el servidor.",
            detail = ex.Message,
            innerDetail = innerMessage
        });
    }
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificacionesHub>("/Hub/NotificacionesHub");

app.Run();
