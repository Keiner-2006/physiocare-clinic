# Plan de Migración: Arquitectura Hexagonal para FisioTrackWeb

## 📋 Resumen Ejecutivo

Este documento establece el plan de migración para transformar el backend de FisioTrackWeb desde su arquitectura actual (monolítica MVC) hacia una **Arquitectura Hexagonal (Puertos y Adaptadores)** inspirada en el proyecto Ferretería.

### Arquitectura Actual (FisioTrackWeb)
```
FisioTrackWeb/
├── Controllers/     (Lógica de negocio mezclada con HTTP)
├── Data/           (DbContext)
├── Model/          (Entidades + Extensiones)
├── Services/       (Email)
└── JWT/            (Autenticación)
```

### Arquitectura Objetivo (Hexagonal)
```
FisioTrackWeb.sln
├── FisioTrackWeb.Domain/           (Entidades, Puertos/Interfaces)
├── FisioTrackWeb.Application/      (Casos de Uso, DTOs, Mapeos)
├── FisioTrackWeb.Infrastructure/   (Repositorios, DbContext, Servicios)
└── FisioTrackWeb.Api/              (Controllers, Program.cs)
```

---

## 🎯 Objetivos de la Migración

1. **Desacoplar** la lógica de negocio de los controladores
2. **Separar responsabilidades** en capas bien definidas
3. **Facilitar testing** unitario y de integración
4. **Mejorar mantenibilidad** del código
5. **Permitir cambio de infraestructura** sin afectar dominio

---

## 📦 Fase 1: Creación de la Estructura de Proyectos

### 1.1 Crear nueva solución y proyectos

```bash
# Crear solución vacía
dotnet new sln -n FisioTrackWeb

# Crear proyectos por capa
dotnet new classlib -n FisioTrackWeb.Domain -f net8.0
dotnet new classlib -n FisioTrackWeb.Application -f net8.0
dotnet new classlib -n FisioTrackWeb.Infrastructure -f net8.0
dotnet new webapi -n FisioTrackWeb.Api -f net8.0

# Agregar proyectos a la solución
dotnet sln add FisioTrackWeb.Domain/FisioTrackWeb.Domain.csproj
dotnet sln add FisioTrackWeb.Application/FisioTrackWeb.Application.csproj
dotnet sln add FisioTrackWeb.Infrastructure/FisioTrackWeb.Infrastructure.csproj
dotnet sln add FisioTrackWeb.Api/FisioTrackWeb.Api.csproj
```

### 1.2 Definir referencias entre proyectos

```mermaid
graph LR
    API[API] --> Application
    Application --> Domain
    Infrastructure --> Domain
    API --> Infrastructure
    API --> Domain
    Application --> Infrastructure
```

```xml
<!-- FisioTrackWeb.Application.csproj -->
<ItemGroup>
  <ProjectReference Include="..\FisioTrackWeb.Domain\FisioTrackWeb.Domain.csproj" />
</ItemGroup>

<!-- FisioTrackWeb.Infrastructure.csproj -->
<ItemGroup>
  <ProjectReference Include="..\FisioTrackWeb.Domain\FisioTrackWeb.Domain.csproj" />
  <ProjectReference Include="..\FisioTrackWeb.Application\FisioTrackWeb.Application.csproj" />
</ItemGroup>

<!-- FisioTrackWeb.Api.csproj -->
<ItemGroup>
  <ProjectReference Include="..\FisioTrackWeb.Domain\FisioTrackWeb.Domain.csproj" />
  <ProjectReference Include="..\FisioTrackWeb.Application\FisioTrackWeb.Application.csproj" />
  <ProjectReference Include="..\FisioTrackWeb.Infrastructure\FisioTrackWeb.Infrastructure.csproj" />
</ItemGroup>
```

---

## 🏛️ Fase 2: Capa Domain (Núcleo)

### 2.1 Entidades del Dominio

**Entidades a migrar desde `Model/` actual:**

| Entidad | Descripción |
|---------|-------------|
| `Usuario` | Usuario del sistema |
| `Persona` | Datos personales (base para Paciente/Terapeuta) |
| `Paciente` | Datos específicos del paciente |
| `Terapeuta` | Datos específicos del terapeuta |
| `Cita` | Citas médicas |
| `Horario_Disponibilidad` | Horarios disponibles |
| `PlanTratamiento` | Planes de tratamiento |
| `Sesion` | Sesiones de terapia |
| `Sesion_Recursos` | Recursos utilizados en sesiones |
| `RecursoTerapia` | Catálogo de recursos |
| `DocumentosClinicosPaciente` | Documentos clínicos |
| `Historial_Estatico_Paciente` | Historial clínico estático |
| `Historial_Alergias` | Alergias del paciente |
| `Alergia` | Catálogo de alergias |
| `TipoDeSangre` | Catálogo de tipos de sangre |
| `Terapeuta_Especialidad` | Especialidades por terapeuta |
| `Especialidad` | Catálogo de especialidades |
| `Estado_Citas` | Estados de citas |
| `Estado_PlanTratamiento` | Estados de planes |
| `TiposTerapia` | Tipos de terapia |
| `TipoDocumentoPersona` | Tipos de documento |
| `Genero` | Géneros |
| `Estado_Civil` | Estados civiles |
| `Rol` | Roles de usuario |
| `TiposDocumentoClinico` | Tipos de documentos clínicos |
| `TerapiaEspecialidad` | Relación terapia-especialidad |

### 2.2 Interfaces (Puertos)

Crear carpetas: `Interfaces/Repositories` y `Interfaces/Services`

**Puertos de Repositorio:**

```csharp
// Interfaces de ejemplo
public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario?> GetByUsernameAsync(string username);
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task<Usuario> CreateAsync(Usuario usuario);
    Task<Usuario> UpdateAsync(Usuario usuario);
    Task<bool> DeleteAsync(int id);
}

public interface ICitaRepository
{
    Task<IEnumerable<Cita>> GetAllAsync();
    Task<Cita?> GetByIdAsync(int id);
    Task<IEnumerable<Cita>> GetByPacienteIdAsync(int pacienteId);
    Task<IEnumerable<Cita>> GetByTerapeutaIdAsync(int terapeutaId);
    Task<Cita> CreateAsync(Cita cita);
    Task<Cita> UpdateAsync(Cita cita);
    Task<bool> DeleteAsync(int id);
}

// ... crear interfaces para cada entidad
```

**Puertos de Servicios:**

```csharp
public interface IJwtTokenGenerator
{
    string GenerateToken(Usuario usuario);
}

public interface IEmailService
{
    void SendAppointmentEmail(string to, int citaId, string pacienteNombre, DateTime fecha, string? notas);
}
```

### 2.3 Clases Base y Comunes

Crear carpeta `Common/`:

```csharp
// Result.cs - Patrón Result para manejo de errores
public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    
    protected Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }
    
    public static Result Success() => new(true, null);
    public static Result Failure(string error) => new(false, error);
}

public class Result<T> : Result
{
    public T? Value { get; }
    
    protected Result(T? value, bool isSuccess, string? error) 
        : base(isSuccess, error)
    {
        Value = value;
    }
    
    public static Result<T> Success(T value) => new(value, true, null);
    public new static Result<T> Failure(string error) => new(default, false, error);
}
```

---

## 📋 Fase 3: Capa Application (Casos de Uso)

### 3.1 DTOs

Crear carpeta `DTOs/` con subcarpetas por dominio:

```
DTOs/
├── Citas/
│   ├── CitaDto.cs
│   ├── CreateCitaDto.cs
│   └── UpdateCitaDto.cs
├── Pacientes/
├── Terapeutas/
├── Usuarios/
└── common/
```

**Ejemplo de DTO:**

```csharp
public class CitaDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int TerapeutaId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime? FechaHoraFin { get; set; }
    public int EstadoCitaId { get; set; }
    public string? Notas { get; set; }
    public string? MotivoCancelacion { get; set; }
}
```

### 3.2 Mapeos (AutoMapper)

Crear carpeta `Mappings/`:

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Cita, CitaDto>().ReverseMap();
        CreateMap<Paciente, PacienteDto>().ReverseMap();
        // ... más mapeos
    }
}
```

### 3.3 Casos de Uso (Use Cases)

Crear carpeta `UseCases/` con subcarpetas por entidad:

```
UseCases/
├── Citas/
│   ├── GetAllCitasUseCase.cs
│   ├── GetCitaByIdUseCase.cs
│   ├── CreateCitaUseCase.cs
│   ├── UpdateCitaUseCase.cs
│   ├── DeleteCitaUseCase.cs
│   ├── GetCitasByPacienteUseCase.cs
│   └── ConfirmarCitaUseCase.cs
└── ...
```

**Ejemplo de Use Case:**

```csharp
public class GetAllCitasUseCase
{
    private readonly ICitaRepository _citaRepository;
    
    public GetAllCitasUseCase(ICitaRepository citaRepository)
    {
        _citaRepository = citaRepository;
    }
    
    public async Task<IEnumerable<CitaDto>> ExecuteAsync()
    {
        var citas = await _citaRepository.GetAllAsync();
        // Mapear a DTOs si es necesario
        return citas.Select(c => new CitaDto 
        {
            Id = c.Id,
            PacienteId = c.PacienteId,
            // ...
        });
    }
}
```

### 3.4 Configuración de Dependency Injection

Crear `DependencyInjection.cs`:

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));
        
        // Registrar use cases
        services.AddScoped<GetAllCitasUseCase>();
        services.AddScoped<CreateCitaUseCase>();
        // ... más use cases
        
        return services;
    }
}
```

---

## 🔧 Fase 4: Capa Infrastructure (Adaptadores)

### 4.1 DbContext

Migrar `ConeccionContext` a `Data/FisioTrackDbContext.cs`:

```csharp
public class FisioTrackDbContext : DbContext
{
    public FisioTrackDbContext(DbContextOptions<FisioTrackDbContext> options) 
        : base(options) { }
    
    public DbSet<Usuario> Usuarios { get; set; }
    // ... todas las entidades
}
```

### 4.2 Repositorios

Crear carpeta `Repositories/`:

```
Repositories/
├── UsuarioRepository.cs
├── CitaRepository.cs
└── ...
```

**Ejemplo:**

```csharp
public class CitaRepository : ICitaRepository
{
    private readonly FisioTrackDbContext _context;
    
    public CitaRepository(FisioTrackDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Cita>> GetAllAsync()
    {
        return await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Terapeuta)
            .Include(c => c.EstadoCita)
            .ToListAsync();
    }
    
    // ... más métodos
}
```

### 4.3 Servicios

Migrar servicios existentes a `Services/`:

```csharp
public class JwtTokenGenerator : IJwtTokenGenerator
{
    public string GenerateToken(Usuario usuario)
    {
        // Implementación existente
    }
}

public class EmailService : IEmailService
{
    public void SendAppointmentEmail(...)
    {
        // Implementación existente
    }
}
```

### 4.4 SignalR Hub

Migrar `Hub/NotificacionesHub.cs`:

```csharp
public class NotificacionesHub : Hub
{
    public async Task EnviarNotificacion(string mensaje)
    {
        await Clients.All.SendAsync("Notificaciones", mensaje);
    }
}
```

### 4.5 Configuración de DI

Crear `DependencyInjection.cs`:

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FisioTrackDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        
        services.AddScoped<ICitaRepository, CitaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        // ... más repositorios
        
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IEmailService, EmailService>();
        
        services.AddSignalR();
        
        return services;
    }
}
```

---

## 🌐 Fase 5: Capa API (Puntos de Entrada)

### 5.1 Controllers

Refactorizar controladores para usar Use Cases:

```csharp
[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly GetAllCitasUseCase _getAllCitasUseCase;
    private readonly CreateCitaUseCase _createCitaUseCase;
    
    public CitasController(
        GetAllCitasUseCase getAllCitasUseCase,
        CreateCitaUseCase createCitaUseCase)
    {
        _getAllCitasUseCase = getAllCitasUseCase;
        _createCitaUseCase = createCitaUseCase;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CitaDto>>> GetCitas()
    {
        var citas = await _getAllCitasUseCase.ExecuteAsync();
        return Ok(citas);
    }
    
    [HttpPost]
    public async Task<ActionResult<CitaDto>> PostCita(CreateCitaDto dto)
    {
        var cita = await _createCitaUseCase.ExecuteAsync(dto);
        return CreatedAtAction("GetCita", new { id = cita.Id }, cita);
    }
}
```

### 5.2 Program.cs

Configurar la aplicación:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Capa Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Capa Application
builder.Services.AddApplication();

// JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        // Configuración JWT
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// SignalR Hub
app.MapHub<NotificacionesHub>("/notificaciones");

app.Run();
```

### 5.3 Archivos de Configuración

Migrar:
- `appsettings.json` → `FisioTrackWeb.Api/appsettings.json`
- `appsettings.Development.json` → `FisioTrackWeb.Api/appsettings.Development.json`
- `Program.cs` original → Eliminar o archivar

---

## 📝 Fase 6: Migración de Entidades

### 6.1 Entidades con relaciones complejas

Las entidades existentes en `Model/` necesitan ser revisadas y posiblemente divididas:

**Persona como clase base:**
- La clase `Persona` parece tener datos que comparten `Paciente` y `Terapeuta`
- Considerar si usar herencia o composición

**Entidades con extensiones:**
- Las extensiones en `Model/Extensiones/` contienen lógica de negocio
- Esta lógica debe moverse a la capa Application (Use Cases)

### 6.2 Catálogos (Entities sin ID propio)

Los catálogos como `Estado_Citas`, `Genero`, `TipoDeSangre`, etc.:
- Pueden quedarse en Domain como entidades simples
- O pueden implementarse como Value Objects

---

## 🔄 Fase 7: Migración Incremental (Recomendada)

### Estrategia de Migración

Dada la complejidad, se recomienda migrar entidad por entidad:

1. **Crear estructura de proyectos** (Fase 1)
2. **Migrar una entidad** (ej. Citas):
   - Domain: Entidad + Interfaz
   - Application: DTOs + Use Cases
   - Infrastructure: Repository + DbContext
   - API: Controller refactorizado
3. **Repetir** para cada entidad
4. **Eliminar** código antiguo gradualmente

### Orden Sugerido de Migración

1. **Usuario** - Entidad base para autenticación
2. **Cita** - Caso de uso principal
3. **Paciente/Terapeuta** - Entidades relacionadas
4. **Horario_Disponibilidad** - Funcionalidad de agenda
5. **PlanTratamiento/Sesion** - Flujo terapéutico
6. **DocumentosClinicos** - Funcionalidad adicional
7. **Catálogos** - Estados, tipos, etc.

---

## 🧪 Fase 8: Testing

### Estructura de Proyectos de Test

```
FisioTrackWeb.Tests/
├── FisioTrackWeb.Domain.Tests/
├── FisioTrackWeb.Application.Tests/
├── FisioTrackWeb.Infrastructure.Tests/
└── FisioTrackWeb.Api.Tests/
```

### Ejemplos de Tests

```csharp
public class CreateCitaUseCaseTests
{
    [Fact]
    public async Task Execute_WithValidData_ReturnsCreatedCita()
    {
        // Arrange
        var mockRepo = new Mock<ICitaRepository>();
        mockRepo.Setup(r => r.CreateAsync(It.IsAny<Cita>()))
            .ReturnsAsync((Cita c) => c);
            
        var useCase = new CreateCitaUseCase(mockRepo.Object);
        
        // Act
        var result = await useCase.ExecuteAsync(new CreateCitaDto { ... });
        
        // Assert
        Assert.True(result.IsSuccess);
    }
}
```

---

## ✅ Checklist de Migración

- [ ] Crear solución y proyectos
- [ ] Configurar referencias entre proyectos
- [ ] Agregar paquetes NuGet necesarios
- [ ] Migrar entidades a Domain
- [ ] Crear interfaces de repositorio
- [ ] Migrar/crear servicios de dominio
- [ ] Crear DTOs en Application
- [ ] Configurar AutoMapper
- [ ] Crear Use Cases
- [ ] Migrar DbContext a Infrastructure
- [ ] Implementar Repositories
- [ ] Migrar servicios existentes
- [ ] Migrar SignalR Hub
- [ ] Configurar Program.cs en API
- [ ] Refactorizar Controllers
- [ ] Probar endpoints
- [ ] Eliminar código antiguo
- [ ] Agregar tests

---

## 📚 Paquetes NuGet Requeridos

### Domain
- (Sin dependencias externas recomendadas)

### Application
- AutoMapper
- FluentValidation (opcional)
- MediatR (opcional, como en Ferretería)

### Infrastructure
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- BCrypt.Net-Next

### API
- Microsoft.AspNetCore.Authentication.JwtBearer
- Microsoft.AspNetCore.SignalR.Core
- Swashbuckle.AspNetCore

---

## 📌 Notas Adicionales

1. **Versionado**: El proyecto Ferretería usa .NET 9, FisioTrackWeb usa .NET 8 - mantener esta diferencia
2. **Migraciones de DB**: Las migraciones existentes pueden necesitar ajustes después del refactoring
3. **Autenticación**: Mantener el esquema JWT existente
4. **SignalR**: Integrar con la nueva arquitectura mediante eventos o directamente en Use Cases
