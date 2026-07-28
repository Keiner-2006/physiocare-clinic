# Plan de Implementación de Mejoras - FisioTrackWeb

Este documento consolida las mejoras identificadas para el sistema, organizándolas en fases de implementación prácticas.

---

## Resumen Ejecutivo

El análisis del sistema actual reveló varias brechas entre la implementación y los requerimientos de un flujo clínico real. A continuación se presenta el plan de mejoras organizadas por prioridad.

---

## Fase 1: Modelo de Datos - Plan de Tratamiento

### Cambios en `PlanTratamiento`

**Estado Actual:**
```csharp
public class PlanTratamiento
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int TiposTerapiaId { get; set; }
    public int EstadoPlanTratamientoId { get; set; }
    public int SesionesProgramadas { get; set; }
    public int FrecuenciaSemanal { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal SaldoPendiente { get; set; }
    public EstadoPago EstadoPago { get; set; }
}
```

**Estado Mejorado:**
```csharp
public class PlanTratamiento
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int TiposTerapiaId { get; set; }
    public int EstadoPlanTratamientoId { get; set; }
    
    // === CAMPOS NUEVOS ===
    public int FisioterapeutaResponsableId { get; set; }  // Líder del plan
    public int? EquipoId { get; set; }                    // Equipo clínico
    public bool EsMultidisciplinario { get; set; }         // Permite otros profesionales
    public bool EsCasoComplejo { get; set; }               // Alta complejidad
    public int? SesionesParaReevaluacion { get; set; }     // Reevaluar cada X sesiones
    
    // Sesiones
    public int SesionesProgramadas { get; set; }
    public int SesionesRealizadas { get; set; }            // Contador automático
    public int FrecuenciaSemanal { get; set; }
    
    // Fechas
    public DateTime FechaInicio { get; set; }
    public DateTime FechaProyeccionFin { get; set; }       // Fecha objetivo
    public DateTime FechaFin { get; set; }                 // Fecha real de cierre
    public DateTime? FechaFinalizacion { get; set; }
    public DateTime? FechaProximaReevaluacion { get; set; }
    
    // Finanzas
    public decimal ValorTotal { get; set; }
    public decimal SaldoPendiente { get; set; }
    public EstadoPago EstadoPago { get; set; }
    
    // Estado
    public bool RequiereReevaluacion { get; set; }
    public string? NotasCierre { get; set; }
}
```

---

## Fase 2: Modelo de Datos - Sesión

### Cambios en `Sesion`

**Estado Actual:**
```csharp
public class Sesion
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int PlanTratamientoId { get; set; }
    public int TerapeutaId { get; set; }
    public int SalaId { get; set; }
    public DateTime FechaHora { get; set; }
    public string? NotasSesion { get; set; }
    public string? ProgresoRealizado { get; set; }
    public string? Recomendaciones { get; set; }
    public bool Realizada { get; set; }
}
```

**Estado Mejorado:**
```csharp
public class Sesion
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int PlanTratamientoId { get; set; }
    public int TerapeutaId { get; set; }          // Quién atendió (puede ser diferente al responsable)
    public int SalaId { get; set; }
    
    // === CAMPOS NORMATIVOS ===
    public string? CodigoCUPS { get; set; }       // Procedimiento (ej. 891801)
    public string? CodigoCIE10 { get; set; }      // Diagnóstico (ej. M542)
    
    // Fechas
    public DateTime FechaHora { get; set; }       // Programada
    public DateTime? FechaHoraReal { get; set; }  // Ejecución real
    
    // Estado
    public EstadoSesion Estado { get; set; }      // Programada, EnCurso, Completada, Cancelada, NoAsistio
    public bool Realizada { get; set; }
    
    // Contenido clínico
    public string? ObjetivosSesion { get; set; }
    public string? NotasSesion { get; set; }
    public string? ProgresoRealizado { get; set; }
    public string? Recomendaciones { get; set; }
    public string? EvolucionPaciente { get; set; }
    
    // === FIRMA DIGITAL ===
    public string? FirmaDigital { get; set; }
    public string? IPFirma { get; set; }
    public DateTime? FechaHoraFirma { get; set; }
    
    // Motivo de no asistencia
    public string? MotivoNoAsistencia { get; set; }
}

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

## Fase 3: Nueva Entidad - Equipo

### Propuesta Original (del plan de mejora)

Crear una tabla `Equipos` que agrupe fisioterapeutas por especialidad.

**Modelos propuestos:**
```csharp
public class Equipo
{
    public int Id { get; set; }
    public string Nombre { get; set; }           // "Neurorrehab", "Ortopedia"
    public string Descripcion { get; set; }
    public bool EstaActivo { get; set; }
    public DateTime FechaCreacion { get; set; }
    
    public ICollection<Fisioterapeuta> Miembros { get; set; }
    public ICollection<PlanTratamiento> Planes { get; set; }
}
```

---

## ⚠️ Análisis Crítico: ¿Es necesario el concepto de "Equipo"?

### El Problema con la Propuesta Original

El concepto de "Equipo clínico" como entidad separada introduce complejidad adicional:

1. **Más tablas y relaciones** → más mantenimiento
2. **Gestión de miembros** → el admin debe asignar fisios a equipos
3. **Liderazgo** → quién es líder, cómo se cambia
4. **Consultas complejas** → joins adicionales para ver "equipo de un plan"

### Alternativa Simplificada: Usar Especialidades existentes

El sistema YA tiene:
- `Especialidad` (tabla de catálogo)
- `Fisioterapeuta_Especialidad` (relación muchos a muchos)
- `TiposTerapia` (tipos de therapy)

**Propuesta simplificada:**

En lugar de crear una entidad `Equipo` nueva, podemos lograr el mismo objetivo aprovechando las especialidades existentes:

```csharp
// En PlanTratamiento - enfoque simplificado
public class PlanTratamiento
{
    // ... campos existentes ...
    
    // El responsable principal
    public int FisioterapeutaResponsableId { get; set; }
    
    // Si requiere múltiples profesionales, se usa la especialidad
    public bool PermiteOtrosProfesionales { get; set; }
    
    // Solo para casos especiales
    public bool EsCasoComplejo { get; set; }
}
```

**Lógica de negocio simplificada:**
- Por defecto: Solo el responsable puede atender
- Si `PermiteOtrosProfesionales = true`: Cualquier fisio con la misma especialidad puede atender
- Si `EsCasoComplejo = true`: El sistema permite intervención de múltiples especialidades

### Mi Recomendación

**Evitar crear una entidad "Equipo" separate.** El modelo de "especialidades" ya existe y funciona. La lógica de multidisciplinariedad puede implementarse así:

1. **Caso simple (un profesional)**: Solo el responsable del plan atiende
2. **Caso multidisciplinario**: Se permite que cualquier fisio con especialidad relacionada atienda
3. **Caso complejo**: Se permite intervención de múltiples especialidades

Esto reduce complejidad sin perder funcionalidad.

---

## Fase 4: Gestión de Recursos

### Validación al Agendar Cita

**Flujo propuesto:**

```csharp
public class ValidacionRecursos
{
    public bool ValidarDisponibilidad(
        int fisioterapeutaId, 
        DateTime fechaHora, 
        int salaId, 
        List<int> recursosIds)
    {
        // 1. Verificar que el fisioterapeuta esté disponible
        if (!FisioterapeutaEstaDisponible(fisioterapeutaId, fechaHora))
            return false;
            
        // 2. Verificar que la sala esté disponible y tenga capacidad
        if (!SalaDisponible(salaId, fechaHora))
            return false;
            
        // 3. Verificar que los recursos estén disponibles
        if (!RecursosDisponibles(recursosIds, fechaHora))
            return false;
            
        return true;
    }
}
```

### Cambios en Sala
```csharp
public class Sala
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Tipo { get; set; }
    public string Estado { get; set; }       // Disponible, Mantenimiento, Ocupada
    public string? Ubicacion { get; set; }
    public int CapacidadMaxima { get; set; } // Cambiar de "Capacidad" para claridad
    
    // Horario de operación
    public TimeSpan HoraApertura { get; set; }
    public TimeSpan HoraCierre { get; set; }
}
```

---

## Fase 5: Cumplimiento Normativo

### Catálogos Requeridos

```csharp
// Catálogo CUPS - Procedimientos
public class CodigoCUPS
{
    public int Id { get; set; }
    public string Codigo { get; set; }        // "891801"
    public string Descripcion { get; set; }   // "Electroterapia"
    public int EspecialidadId { get; set; }   // Qué fisio puede hacerlo
    public decimal ValorUnitario { get; set; }
    public bool RequiereAutorizacion { get; set; }
}

// Catálogo CIE-10 - Diagnósticos
public class CodigoCIE10
{
    public int Id { get; set; }
    public string Codigo { get; set; }        // "M542"
    public string Descripcion { get; set; }  // "Lumbalgia"
    public string Categoria { get; set; }     // "Sistema musculoesquelético"
}

// Consentimientos
public class Consentimiento
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string Tipo { get; set; }         // Tratamiento, RIPS, Interoperabilidad
    public DateTime Fecha { get; set; }
    public bool Otorgado { get; set; }
    public string? Firma { get; set; }
    public bool Activo { get; set; }
}

// Audit Trail
public class AuditTrail
{
    public int Id { get; set; }
    public string Entidad { get; set; }       // "Sesion", "PlanTratamiento"
    public int EntidadId { get; set; }
    public string Accion { get; set; }       // Create, Update, Delete, View
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string? DatosAnteriores { get; set; }
    public string? DatosNuevos { get; set; }
}
```

---

## Resumen de Cambios por Fase

| Fase | Componente | Cambios | Prioridad |
|------|------------|---------|-----------|
| 1 | PlanTratamiento | Agregar 8 campos nuevos | Alta |
| 2 | Sesion | Agregar CUPS, CIE-10, firma, estado | Alta |
| 3 | ~~Equipo~~ | **DESCARTADO** - Usar especialidades | - |
| 4 | Citas/Salas | Validación triple de recursos | Media |
| 5 | Catálogos | CUPS, CIE-10, Consentimiento, Audit | Media |

---

## Conclusión

El sistema puede lograr el flujo real de trabajo SIN crear una entidad separada de "Equipo". La relación existente de especialidades entre fisioterapeutas es suficiente. El flag `PermiteOtrosProfesionales` en el PlanTratamiento combinado con la validación de especialidades proporciona la misma funcionalidad con menos complejidad.

**Recomendación final:** Implementar el enfoque simplificado (Fases 1, 2, 4, 5) y omitir la Fase 3 de "Equipo" como entidad separada.
