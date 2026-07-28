# Plan de Implementación Detallado - FisioTrackWeb

Este documento especifica exactamente qué modificar en cada capa del sistema (Modelos, DTOs, Repositorios, Casos de Uso, Controladores) para implementar las mejoras propuestas.

---

## FASE 1: Mejoras al Plan de Tratamiento

### 1.1 Modificar Entidad: PlanTratamiento

**Archivo:** `FisioTrackWeb.Domain/Entities/PlanTratamiento.cs`

```csharp
// AGREGAR estos campos después de EstadoPlanTratamientoId
public int FisioterapeutaResponsableId { get; set; }
public bool PermiteOtrosProfesionales { get; set; } = false;
public bool EsCasoComplejo { get; set; } = false;
public int? SesionesAntesReevaluacion { get; set; }

// MODIFICAR: cambiar FechaFin por FechaProyeccionFin
public DateTime FechaProyeccionFin { get; set; }  // Era FechaFin
public DateTime? FechaRealCierre { get; set; }    // NUEVO

// MODIFICAR: cambiar SesionesProgramadas
public int SesionesProgramadas { get; set; }
public int SesionesRealizadas { get; set; }       // NUEVO - se calcula automáticamente

// MODIFICAR: agregar campos de reevaluación
public DateTime? ProximaReevaluacion { get; set; }  // NUEVO
public bool RequiereReevaluacion { get; set; } = false; // NUEVO

// Eliminar FechaFinalizacion si no se usa, o renombrar
```

---

### 1.2 Modificar DTOs: PlanTratamiento

**Archivo:** `FisioTrackWeb.Application/DTOs/PlanesTratamiento/PlanTratamientoDtos.cs`

```csharp
public class PlanTratamientoDto
{
    // ... campos existentes ...
    
    // CAMPOS NUEVOS
    public int FisioterapeutaResponsableId { get; set; }
    public string? NombreFisioterapeutaResponsable { get; set; }  // Para mostrar en UI
    public bool PermiteOtrosProfesionales { get; set; }
    public bool EsCasoComplejo { get; set; }
    public int? SesionesAntesReevaluacion { get; set; }
    public int SesionesRealizadas { get; set; }
    public DateTime FechaProyeccionFin { get; set; }
    public DateTime? FechaRealCierre { get; set; }
    public DateTime? ProximaReevaluacion { get; set; }
    public bool RequiereReevaluacion { get; set; }
}

public class CreatePlanTratamientoDto
{
    // ... campos existentes ...
    
    // CAMPOS NUEVOS (el responsable se obtiene del usuario logueado)
    public bool PermiteOtrosProfesionales { get; set; } = false;
    public bool EsCasoComplejo { get; set; } = false;
    public int? SesionesAntesReevaluacion { get; set; }
}

public class UpdatePlanTratamientoDto
{
    public int Id { get; set; }
    public bool? PermiteOtrosProfesionales { get; set; }
    public bool? EsCasoComplejo { get; set; }
    public int? SesionesAntesReevaluacion { get; set; }
    public DateTime? FechaRealCierre { get; set; }
    public string? NotasCierre { get; set; }
}
```

---

### 1.3 Modificar Repository: PlanTratamiento

**Archivo:** `FisioTrackWeb.Domain/Ports/IRepositories/IPlanTratamientoRepository.cs`

```csharp
// AGREGAR método para obtener planes que requieren reevaluación
public interface IPlanTratamientoRepository : IRepository<PlanTratamiento>
{
    Task<IEnumerable<PlanTratamiento>> GetByPacienteIdAsync(int pacienteId);
    Task<IEnumerable<PlanTratamiento>> GetPlanesParaReevaluacionAsync();  // NUEVO
    Task<IEnumerable<PlanTratamiento>> GetByFisioterapeutaIdAsync(int fisioterapeutaId);  // NUEVO
}
```

**Archivo:** `FisioTrackWeb.Infrastructure/Repositories/PlanTratamientoRepository.cs`

```csharp
// IMPLEMENTAR los nuevos métodos
public async Task<IEnumerable<PlanTratamiento>> GetPlanesParaReevaluacionAsync()
{
    return await _context.PlanTratamientos
        .Where(p => p.RequiereReevaluacion && p.EstadoPlanTratamientoId == 1)  // 1 = Activo
        .Include(p => p.Paciente)
        .ToListAsync();
}

public async Task<IEnumerable<PlanTratamiento>> GetByFisioterapeutaIdAsync(int fisioterapeutaId)
{
    return await _context.PlanTratamientos
        .Where(p => p.FisioterapeutaResponsableId == fisioterapeutaId)
        .Include(p => p.Paciente)
        .ToListAsync();
}
```

---

### 1.4 Modificar UseCase: CreatePlanTratamientoUseCase

**Archivo:** `FisioTrackWeb.Application/UseCases/PlanesTratamiento/PlanTratamientoUseCases.cs`

```csharp
public async Task<PlanTratamientoDto> ExecuteAsync(CreatePlanTratamientoDto dto, int fisioterapeutaId)
{
    // ... validación existente ...
    
    var plan = _mapper.Map<PlanTratamiento>(dto);
    
    // NUEVO: Asignar el fisioterapeuta responsable desde el token
    plan.FisioterapeutaResponsableId = fisioterapeutaId;
    
    // NUEVO: Si es multidisciplinario, permitir otros profesionales
    plan.PermiteOtrosProfesionales = dto.PermiteOtrosProfesionales;
    plan.EsCasoComplejo = dto.EsCasoComplejo;
    plan.SesionesAntesReevaluacion = dto.SesionesAntesReevaluacion;
    
    // NUEVO: Calcular fecha de reevaluación
    if (dto.SesionesAntesReevaluacion.HasValue)
    {
        var semanasParaReevaluar = (dto.SesionesProgramadas / dto.FrecuenciaSemanal);
        plan.ProximaReevaluacion = plan.FechaInicio.AddWeeks(semanasParaReevaluar);
    }
    
    // ... resto de lógica ...
}
```

---

### 1.5 Agregar UseCase: ReevaluacionPlanUseCase

**Archivo:** `FisioTrackWeb.Application/UseCases/PlanesTratamiento/PlanTratamientoUseCases.cs`

```csharp
public class VerificarReevaluacionUseCase
{
    private readonly IPlanTratamientoRepository _planRepository;
    private readonly ISesionRepository _sesionRepository;
    
    public async Task ExecuteAsync()
    {
        var planesActivos = await _planRepository.GetAllAsync();
        
        foreach (var plan in planesActivos)
        {
            // Contar sesiones realizadas
            var sesiones = await _sesionRepository.GetByPlanTratamientoIdAsync(plan.Id);
            plan.SesionesRealizadas = sesiones.Count(s => s.Estado == EstadoSesion.Completada);
            
            // Verificar si requiere reevaluación
            if (plan.SesionesAntesReevaluacion.HasValue && 
                plan.SesionesRealizadas >= plan.SesionesAntesReevaluacion.Value)
            {
                plan.RequiereReevaluacion = true;
                await _planRepository.UpdateAsync(plan);
            }
        }
    }
}
```

---

### 1.6 Modificar Controlador: PlanesTratamientoController

**Archivo:** `FisioTrackWeb.Api/Controllers/PlanesTratamientoController.cs`

```csharp
[HttpPost]
public async Task<ActionResult<PlanTratamientoDto>> PostPlan(
    [FromBody] CreatePlanTratamientoDto dto,
    [FromServices] CreatePlanTratamientoUseCase useCase)  // Agregar fisioterapeuta del token
{
    var fisioterapeutaId = ObtenerFisioterapeutaIdDelToken();  // Obtener del JWT
    var created = await useCase.ExecuteAsync(dto, fisioterapeutaId);
    return Ok(created);
}

[HttpGet("reevaluacion")]
public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetPlanesParaReevaluacion()
{
    // Nuevo endpoint para ver planes que necesitan reevaluación
}

[HttpPut("{id}/reevaluacion")]
public async Task<ActionResult> MarcarReevaluado(int id, [FromBody] UpdatePlanTratamientoDto dto)
{
    // Cerrar ciclo de reevaluación
}

[HttpGet("fisioterapeuta/{id}")]
public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetPlanesPorFisioterapeuta(int id)
{
    // Nuevo: ver planes de un fisioterapeuta específico
}
```

---

## FASE 2: Mejoras a Sesión

### 2.1 Modificar Entidad: Sesion

**Archivo:** `FisioTrackWeb.Domain/Entities/Sesion.cs`

```csharp
// AGREGAR después de FechaHora
public DateTime? FechaHoraReal { get; set; }  // Fecha de ejecución real

// AGREGAR campos normativos (texto libre)
public string? CodigoProcedimiento { get; set; }   // CUPS
public string? CodigoDiagnostico { get; set; }      // CIE-10

// MODIFICAR: agregar estado detallado
public EstadoSesion Estado { get; set; } = EstadoSesion.Programada;

// AGREGAR campos de firma simple
public DateTime? FechaHoraAtencion { get; set; }  // Timestamp de cuando se marcó "completada"

// MODIFICAR: agregar evolución
public string? EvolucionPaciente { get; set; }

// AGREGAR motivo de inasistencia
public string? MotivoNoAsistencia { get; set; }
```

**Agregar enum:**

```csharp
public enum EstadoSesion
{
    Programada = 0,
    EnCurso = 1,
    Completada = 2,
    Cancelada = 3,
    NoAsistio = 4
}
```

---

### 2.2 Modificar DTOs: Sesion

**Archivo:** `FisioTrackWeb.Application/DTOs/Sesiones/SesionDtos.cs`

```csharp
public class SesionDto
{
    // ... campos existentes ...
    
    // CAMPOS NUEVOS
    public DateTime? FechaHoraReal { get; set; }
    public string? CodigoProcedimiento { get; set; }
    public string? CodigoDiagnostico { get; set; }
    public string Estado { get; set; }
    public DateTime? FechaHoraAtencion { get; set; }
    public string? EvolucionPaciente { get; set; }
    public string? MotivoNoAsistencia { get; set; }
}

public class CreateSesionDto
{
    // ... campos existentes ...
    
    // CAMPOS NUEVOS (opcionales)
    public string? CodigoProcedimiento { get; set; }
    public string? CodigoDiagnostico { get; set; }
}

public class UpdateSesionDto
{
    public int Id { get; set; }
    public string? NotasSesion { get; set; }
    public string? ProgresoRealizado { get; set; }
    public string? Recomendaciones { get; set; }
    public string? EvolucionPaciente { get; set; }
    public string? CodigoProcedimiento { get; set; }
    public string? CodigoDiagnostico { get; set; }
    public string? MotivoNoAsistencia { get; set; }
}

public class FinalizarSesionDto
{
    public int SesionId { get; set; }
    public bool Realizada { get; set; }
    public string? NotasSesion { get; set; }
    public string? ProgresoRealizado { get; set; }
    public string? Recomendaciones { get; set; }
    public string? EvolucionPaciente { get; set; }
    public string? CodigoProcedimiento { get; set; }
    public string? CodigoDiagnostico { get; set; }
}
```

---

### 2.3 Modificar Repository: Sesion

**Archivo:** `FisioTrackWeb.Domain/Ports/IRepositories/ISesionRepository.cs`

```csharp
public interface ISesionRepository : IRepository<Sesion>
{
    Task<IEnumerable<Sesion>> GetByPlanTratamientoIdAsync(int planId);
    Task<Sesion?> GetByCitaIdAsync(int citaId);
    bool IsSalaAvailable(int salaId, DateTime fecha);  // MODIFICAR para usar rangos
    bool IsFisioterapeutaAvailable(int fisioterapeutaId, DateTime fecha, int duracion);  // NUEVO
}
```

---

### 2.4 Modificar UseCase: CreateSesionUseCase

**Archivo:** `FisioTrackWeb.Application/UseCases/Sesiones/SesionUseCases.cs`

```csharp
public class CreateSesionUseCase
{
    private readonly ISesionRepository _sesionRepository;
    private readonly IPlanTratamientoRepository _planRepository;
    private readonly IFisioterapeutaRepository _fisioterapeutaRepository;
    
    public async Task<SesionDto> ExecuteAsync(CreateSesionDto dto, int fisioterapeutaId)
    {
        // 1. OBTENER EL PLAN
        var plan = await _planRepository.GetByIdAsync(dto.PlanTratamientoId);
        if (plan == null) throw new Exception("Plan de tratamiento no encontrado");
        
        // 2. VALIDAR MULTIDISCIPLINARIEDAD
        if (!plan.PermiteOtrosProfesionales && plan.FisioterapeutaResponsableId != fisioterapeutaId)
        {
            throw new Exception("Solo el fisioterapeuta responsable puede crear sesiones en este plan");
        }
        
        // 3. VALIDAR ESPECIALIDAD (si aplica)
        var fisioterapeuta = await _fisioterapeutaRepository.GetByIdAsync(fisioterapeutaId);
        if (fisioterapeuta != null && !TieneEspecialidad(fisioterapeuta, plan.TiposTerapiaId))
        {
            throw new Exception("El fisioterapeuta no tiene la especialidad requerida para este tipo de terapia");
        }
        
        // 4. VALIDAR DISPONIBILIDAD DE RECURSOS
        if (!ValidarRecursos(dto.FisioterapeutaId, dto.SalaId, dto.FechaHora, 60))
        {
            throw new Exception("Los recursos seleccionados no están disponibles");
        }
        
        // 5. CREAR SESIÓN
        var sesion = _mapper.Map<Sesion>(dto);
        sesion.TerapeutaId = fisioterapeutaId;  // Usar el que está creando
        sesion.Estado = EstadoSesion.Programada;
        
        // ... resto de lógica ...
    }
}
```

---

## FASE 3: Validación de Recursos

### 3.1 Agregar Servicio: ValidacionAgendaService

**Archivo:** `FisioTrackWeb.Application/Services/ValidacionAgendaService.cs`

```csharp
public interface IValidacionAgendaService
{
    Task<ResultadoValidacion> ValidarDisponibilidad(
        int fisioterapeutaId, 
        int salaId, 
        DateTime fechaHora, 
        int duracionMinutos);
}

public class ValidacionAgendaService : IValidacionAgendaService
{
    private readonly IFisioterapeutaRepository _fisioterapeutaRepo;
    private readonly ISalaRepository _salaRepo;
    private readonly ISesionRepository _sesionRepo;
    
    public async Task<ResultadoValidacion> ValidarDisponibilidad(
        int fisioterapeutaId, 
        int salaId, 
        DateTime fechaHora, 
        int duracionMinutos)
    {
        // 1. Validar fisioterapeuta
        var fisioterapeutaOcupado = await _sesionRepo.ExistsAsync(s => 
            s.TerapeutaId == fisioterapeutaId &&
            s.Estado == EstadoSesion.Programada &&
            s.FechaHora <= fechaHora.AddMinutes(duracionMinutos) &&
            s.FechaHora.AddMinutes(60) >= fechaHora);  // Assuming 60 min default
            
        if (fisioterapeutaOcupado)
            return ResultadoValidacion.Error("El fisioterapeuta no está disponible");
        
        // 2. Validar sala
        var sala = await _salaRepo.GetByIdAsync(salaId);
        if (sala == null)
            return ResultadoValidacion.Error("Sala no encontrada");
            
        if (sala.Estado != "Disponible")
            return ResultadoValidacion.Error("La sala no está disponible");
            
        // Verificar capacidad
        var citasEnSala = await _sesionRepo.CountAsync(s => 
            s.SalaId == salaId &&
            s.Estado == EstadoSesion.Programada &&
            s.FechaHora.Date == fechaHora.Date);
            
        if (citasEnSala >= sala.CapacidadMaxima)
            return ResultadoValidacion.Error("La sala ha alcanzado su capacidad máxima");
            
        return ResultadoValidacion.Ok();
    }
}
```

---

## FASE 4: Consentimientos (Simplificado)

### 4.1 Modificar Entidad: Paciente

**Archivo:** `FisioTrackWeb.Domain/Entities/Paciente.cs`

```csharp
// AGREGAR al final
public bool ConsentimientoTratamiento { get; set; } = false;
public bool ConsentimientoRIPS { get; set; } = false;
public bool ConsentimientoInteroperabilidad { get; set; } = false;
public DateTime? FechaConsentimientos { get; set; }
```

---

### 4.2 Modificar DTO: PacienteDto

**Archivo:** `FisioTrackWeb.Application/DTOs/Pacientes/PacienteDto.cs`

```csharp
// AGREGAR
public bool ConsentimientoTratamiento { get; set; }
public bool ConsentimientoRIPS { get; set; }
public bool ConsentimientoInteroperabilidad { get; set; }
public DateTime? FechaConsentimientos { get; set; }
```

---

## FASE 5: Log de Auditoría (Simplificado)

### 5.1 Nueva Entidad: LogAuditoria

**Archivo:** `FisioTrackWeb.Domain/Entities/LogAuditoria.cs`

```csharp
public class LogAuditoria
{
    public int Id { get; set; }
    public string Accion { get; set; }        // "CrearPlan", "CancelarSesion", "Pago", etc.
    public string Modulo { get; set; }         // "PlanTratamiento", "Sesion", "Pago"
    public int? RegistroId { get; set; }        // ID del registro afectado
    public int UsuarioId { get; set; }          // Quién hizo la acción
    public DateTime Fecha { get; set; }
    public string? Detalle { get; set; }       // Descripción breve
}
```

---

## FASE 4: Seguimiento de Diagnóstico (Presuntivo → Confirmado)

### Contexto
En la práctica clínica real, el diagnóstico evoluciona:
1. **Diagnóstico Presuntivo/Inicial**: Basado en síntomas y examen físico inicial
2. **Diagnóstico Confirmado**: Después de resultados de exámenes (radiografía, resonancia, laboratorios)

Ejemplo: "Dolor lumbar" (presuntivo) → "Hernia discal L4-L5" (confirmado con resonancia)

### 4.1 Nueva Entidad: Diagnostico

**Archivo:** `FisioTrackWeb.Domain/Entities/Diagnostico.cs`

```csharp
public class Diagnostico
{
    public int Id { get; set; }
    
    // Relación con el paciente y plan
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
    
    public int? PlanTratamientoId { get; set; }
    public PlanTratamiento? PlanTratamiento { get; set; }
    
    // Información del diagnóstico
    public int CitaId { get; set; }              // Cuándo se registró
    public Cita? Cita { get; set; }
    
    // Tipo de diagnóstico
    public TipoDiagnostico Tipo { get; set; }    // Presuntivo, Confirmado, Revision
    
    // Diagnóstico
    public string? DescripcionPresuntiva { get; set; }  // "Dolor lumbar inespecífico"
    public string? DescripcionConfirmada { get; set; }  // "Hernia discal L4-L5"
    public string? CodigoCIE10 { get; set; }           // Código CIE-10
    
    // Evidencia/Exámenes
    public string? Evidencia { get; set; }              // "Radiografía menunjukkan..."
    public string? TipoExamen { get; set; }            // "Radiografía", "Resonancia", "Laboratorio"
    public DateTime? FechaExamen { get; set; }
    public string? RutaDocumento { get; set; }         // Ruta del documento del examen
    
    // Seguimiento
    public bool EstaActivo { get; set; } = true;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public string? Observaciones { get; set; }
}

public enum TipoDiagnostico
{
    Presuntivo = 0,    // Diagnóstico inicial basado en síntomas
    Confirmado = 1,    // Diagnóstico confirmado con exámenes
    Revision = 2       // Revisión del diagnóstico
}
```

---

## FASE 5: Consentimientos (Simplificado)

### 5.1 Modificar Entidad: Paciente

**Archivo:** `FisioTrackWeb.Domain/Entities/Paciente.cs`

```csharp
// AGREGAR al final
public bool ConsentimientoTratamiento { get; set; } = false;
public bool ConsentimientoRIPS { get; set; } = false;
public bool ConsentimientoInteroperabilidad { get; set; } = false;
public DateTime? FechaConsentimientos { get; set; }
```

---

## FASE 6: Log de Auditoría (Simplificado)

### 6.1 Nueva Entidad: LogAuditoria

**Archivo:** `FisioTrackWeb.Domain/Entities/LogAuditoria.cs`

```csharp
public class LogAuditoria
{
    public int Id { get; set; }
    public string Accion { get; set; }        // "CrearPlan", "CancelarSesion", "Pago", etc.
    public string Modulo { get; set; }         // "PlanTratamiento", "Sesion", "Pago"
    public int? RegistroId { get; set; }        // ID del registro afectado
    public int UsuarioId { get; set; }          // Quién hizo la acción
    public DateTime Fecha { get; set; }
    public string? Detalle { get; set; }       // Descripción breve
}
```

---

### 4.2 Nuevos DTOs: DiagnosticoDtos

**Archivo:** `FisioTrackWeb.Application/DTOs/Diagnostico/DiagnosticoDtos.cs`

```csharp
namespace FisioTrackWeb.Application.DTOs.Diagnostico
{
    public class DiagnosticoDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int? PlanTratamientoId { get; set; }
        public int CitaId { get; set; }
        
        public string Tipo { get; set; }  // "Presuntivo", "Confirmado", "Revision"
        public string? DescripcionPresuntiva { get; set; }
        public string? DescripcionConfirmada { get; set; }
        public string? CodigoCIE10 { get; set; }
        
        public string? Evidencia { get; set; }
        public string? TipoExamen { get; set; }
        public DateTime? FechaExamen { get; set; }
        public string? RutaDocumento { get; set; }
        
        public bool EstaActivo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaConfirmacion { get; set; }
        public string? Observaciones { get; set; }
    }
    
    public class CreateDiagnosticoDto
    {
        public int PacienteId { get; set; }
        public int? PlanTratamientoId { get; set; }
        public int CitaId { get; set; }
        
        public string Tipo { get; set; }  // "Presuntivo", "Confirmado", "Revision"
        public string? DescripcionPresuntiva { get; set; }
        public string? DescripcionConfirmada { get; set; }
        public string? CodigoCIE10 { get; set; }
    }
    
    public class ConfirmarDiagnosticoDto
    {
        public int Id { get; set; }
        public string DescripcionConfirmada { get; set; }
        public string? CodigoCIE10 { get; set; }
        public string? Evidencia { get; set; }
        public string? TipoExamen { get; set; }
        public DateTime? FechaExamen { get; set; }
        public string? RutaDocumento { get; set; }
        public string? Observaciones { get; set; }
    }
}
```

### 4.3 Nuevo Repository: IDiagnosticoRepository

**Archivo:** `FisioTrackWeb.Domain/Ports/IRepositories/IDiagnosticoRepository.cs`

```csharp
public interface IDiagnosticoRepository : IRepository<Diagnostico>
{
    Task<IEnumerable<Diagnostico>> GetByPacienteIdAsync(int pacienteId);
    Task<Diagnostico?> GetUltimoDiagnosticoAsync(int pacienteId);
    Task<IEnumerable<Diagnostico>> GetDiagnosticosActivosAsync(int pacienteId);
}
```

### 4.4 Nuevos UseCases: DiagnosticoUseCases

**Archivo:** `FisioTrackWeb.Application/UseCases/Diagnostico/DiagnosticoUseCases.cs`

```csharp
public class CreateDiagnosticoUseCase
{
    private readonly IDiagnosticoRepository _repository;
    private readonly IMapper _mapper;
    
    public async Task<DiagnosticoDto> ExecuteAsync(CreateDiagnosticoDto dto)
    {
        var diagnostico = _mapper.Map<Diagnostico>(dto);
        diagnostico.FechaRegistro = DateTime.UtcNow;
        diagnostico.EstaActivo = true;
        
        // Si es diagnóstico confirmado, marcar fecha
        if (dto.Tipo == "Confirmado")
            diagnostico.FechaConfirmacion = DateTime.UtcNow;
        
        var created = await _repository.AddAsync(diagnostico);
        return _mapper.Map<DiagnosticoDto>(created);
    }
}

public class ConfirmarDiagnosticoUseCase
{
    private readonly IDiagnosticoRepository _repository;
    
    public async Task<DiagnosticoDto> ExecuteAsync(ConfirmarDiagnosticoDto dto)
    {
        var diagnostico = await _repository.GetByIdAsync(dto.Id);
        if (diagnostico == null)
            throw new Exception("Diagnóstico no encontrado");
        
        // Actualizar a confirmado
        diagnostico.Tipo = TipoDiagnostico.Confirmado;
        diagnostico.DescripcionConfirmada = dto.DescripcionConfirmada;
        diagnostico.CodigoCIE10 = dto.CodigoCIE10;
        diagnostico.Evidencia = dto.Evidencia;
        diagnostico.TipoExamen = dto.TipoExamen;
        diagnostico.FechaExamen = dto.FechaExamen;
        diagnostico.RutaDocumento = dto.RutaDocumento;
        diagnostico.Observaciones = dto.Observaciones;
        diagnostico.FechaConfirmacion = DateTime.UtcNow;
        
        await _repository.UpdateAsync(diagnostico);
        return _mapper.Map<DiagnosticoDto>(diagnostico);
    }
}

public class GetDiagnosticosByPacienteUseCase
{
    private readonly IDiagnosticoRepository _repository;
    
    public async Task<IEnumerable<DiagnosticoDto>> ExecuteAsync(int pacienteId)
    {
        var diagnosticos = await _repository.GetByPacienteIdAsync(pacienteId);
        return _mapper.Map<IEnumerable<DiagnosticoDto>>(diagnosticos);
    }
}
```

### 4.5 Nuevo Controlador: DiagnosticoController

**Archivo:** `FisioTrackWeb.Api/Controllers/DiagnosticoController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
public class DiagnosticoController : ControllerBase
{
    private readonly CreateDiagnosticoUseCase _createUseCase;
    private readonly ConfirmarDiagnosticoUseCase _confirmarUseCase;
    private readonly GetDiagnosticosByPacienteUseCase _getByPacienteUseCase;
    
    [HttpGet("paciente/{pacienteId}")]
    public async Task<ActionResult<IEnumerable<DiagnosticoDto>>> GetByPaciente(int pacienteId)
    {
        var result = await _getByPacienteUseCase.ExecuteAsync(pacienteId);
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<ActionResult<DiagnosticoDto>> Create([FromBody] CreateDiagnosticoDto dto)
    {
        var result = await _createUseCase.ExecuteAsync(dto);
        return CreatedAtAction(nameof(GetByPaciente), new { pacienteId = dto.PacienteId }, result);
    }
    
    [HttpPut("confirmar")]
    public async Task<ActionResult<DiagnosticoDto>> Confirmar([FromBody] ConfirmarDiagnosticoDto dto)
    {
        var result = await _confirmarUseCase.ExecuteAsync(dto);
        return Ok(result);
    }
}
```

| Capa | Archivo | Acción |
|------|---------|--------|
| **Domain** | `Entities/PlanTratamiento.cs` | Agregar 8 campos |
| **Domain** | `Entities/Sesion.cs` | Agregar 6 campos |
| **Domain** | `Entities/Paciente.cs` | Agregar 4 campos de consentimiento |
| **Domain** | `Entities/LogAuditoria.cs` | NUEVO |
| **Domain** | `Entities/Diagnostico.cs` | NUEVO - Seguimiento de diagnóstico |
| **DTOs** | `DTOs/PlanesTratamiento/PlanTratamientoDtos.cs` | Agregar campos y nuevos DTOs |
| **DTOs** | `DTOs/Sesiones/SesionDtos.cs` | Agregar campos |
| **DTOs** | `DTOs/Pacientes/PacienteDto.cs` | Agregar consentimientos |
| **DTOs** | `DTOs/Diagnostico/DiagnosticoDtos.cs` | NUEVO |
| **Ports** | `Ports/IRepositories/IPlanTratamientoRepository.cs` | Agregar 2 métodos |
| **Ports** | `Ports/IRepositories/ISesionRepository.cs` | Agregar métodos de validación |
| **Ports** | `Ports/IRepositories/IDiagnosticoRepository.cs` | NUEVO |
| **UseCases** | `UseCases/PlanesTratamiento/PlanTratamientoUseCases.cs` | Modificar create, agregar reevaluación |
| **UseCases** | `UseCases/Sesiones/SesionUseCases.cs` | Agregar validaciones |
| **UseCases** | `UseCases/Citas/CreateCitaUseCase.cs` | Agregar validación de recursos |
| **UseCases** | `UseCases/Diagnostico/DiagnosticoUseCases.cs` | NUEVO |
| **Services** | `Services/ValidacionAgendaService.cs` | NUEVO |
| **Controllers** | `Controllers/PlanesTratamientoController.cs` | Agregar endpoints |
| **Controllers** | `Controllers/SesionesController.cs` | Modificar endpoints |
| **Controllers** | `Controllers/DiagnosticoController.cs` | NUEVO |

---

## Orden de Implementación Sugerido

1. **Semana 1-2:** FASE 1 (PlanTratamiento - modelo, DTOs)
2. **Semana 3:** FASE 1 (UseCases, Controller)
3. **Semana 4:** FASE 2 (Sesion - modelo, DTOs)
4. **Semana 5:** FASE 2 (UseCases con validaciones)
5. **Semana 6:** FASE 3 (Validación de recursos)
6. **Semana 7:** FASE 4 (Diagnóstico - Presuntivo → Confirmado)
7. **Semana 8:** FASE 5 (Consentimientos)
8. **Semana 9:** FASE 6 (Auditoría)
