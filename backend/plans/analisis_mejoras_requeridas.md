# Análisis de Brechas: Estado Actual vs Plan de Mejora

Este documento analiza las diferencias entre la implementación actual del sistema y los requerimientos del plan de mejoramiento funcional, identificando qué modelos, flujos y procesos necesitan mejoras para lograr un software completo y funcional.

---

## 1. Análisis del Plan de Tratamiento

### Estado Actual
El modelo `PlanTratamiento` actual contiene:

```csharp
- Id
- PacienteId
- TiposTerapiaId
- EstadoPlanTratamientoId
- SesionesProgramadas
- FrecuenciaSemanal
- FechaInicio
- FechaFin
- FechaFinalizacion
- ValorTotal
- SaldoPendiente
- EstadoPago
```

### Lo que Falta Agregar
- **`FisioterapeutaId_Responsable`**: ID del fisioterapeuta que crea y lidera el plan
- **`EquipoId`**: ID del equipo clínico asociado (ej. Neurorrehab, Ortopedia)
- **`EsMultidisciplinario`**: Bandera booleana para indicar si permite múltiples profesionales
- **`EsCasoComplejo`**: Bandera para casos de alta complejidad (ACV, lesión medular, oncológico)
- **`FechaProyeccionFin`**: Fecha de fin proyectada separada de la real
- **`SesionesRealizadas`**: Contador de sesiones completadas (se puede calcular, pero es útil almacenarlo)
- **`RequiereReevaluacion`**: Bandera que se activa después de X sesiones
- **`SesionesParaReevaluacion`**: Número de sesiones antes de forzar reevaluación (ej. 10)

### Flujo a Mejorar
El plan actual solo guarda la teoría, pero no hay validación entre el plan y las sesiones reales. Se necesita:
- Comparar `SesionesProgramadas` vs. sesiones creadas en `Sesion`
- Notificar cuando se alcancen las sesiones de reevaluación
- Permitir modificar el plan sin perder el historial

---

## 2. Análisis de Sesiones y Citas

### Estado Actual
El modelo `Sesion` actual contiene:

```csharp
- Id
- CitaId
- PlanTratamientoId
- TerapeutaId
- SalaId
- FechaHora
- NotasSesion
- ProgresoRealizado
- Recomendaciones
- Realizada
- RecursosUtilizados
```

### Lo que Falta Agregar
- **`CodigoCUPS`**: Código del procedimiento realizado (ej. 891801 para Electroterapia)
- **`CodigoCIE10`**: Código de diagnóstico (ej. M542 para Lumbalgia)
- **`FechaHoraReal`**: Fecha y hora real de ejecución (puede diferir de la programada)
- **`FirmaDigital`**: Hash o firma del fisioterapeuta que atendió
- **`IPFirma`**: Dirección IP desde donde se firmó
- **`FechaHoraFirma`**: Momento exacto de la firma
- **`EstadoSesion`**: Estado detallado (Programada, EnCurso, Completada, Cancelada, NoAsistio)
- **`MotivoNoAsistencia`**: Si el paciente no asistió
- **`ObjetivosSesion`**: Objetivos específicos de esta sesión (del plan general)
- **`EvolucionPaciente`**: Descripción de la evolución respecto a sesiones anteriores

### Flujo a Mejorar
- Al crear una sesión, validar que el fisioterapeuta tenga la especialidad correcta para el CUPS
- Registrar firma digital automáticamente al cerrar la sesión
- Guardar auditoría de quién accedió a cada sesión

---

## 3. Análisis de Equipos Clínicos (Falta Completamente)

### Estado Actual
NO existe una entidad `Equipo` en el sistema. Los fisioterapeutas tienen especialidades (`Fisioterapeuta_Especialidad`) pero no se agrupan en equipos formales.

### Lo que Falta Crear
Se necesita una nueva entidad `Equipo`:

```csharp
public class Equipo
{
    public int Id { get; set; }
    public string Nombre { get; set; }           // "Neurorrehab", "Ortopedia"
    public string Descripcion { get; set; }      // Tipo de pacientes o patologías
    public bool EstaActivo { get; set; }
    public DateTime FechaCreacion { get; set; }
    
    // Relación con fisioterapeutas
    public ICollection<Fisioterapeuta> Miembros { get; set; }
    
    // Relación con planes de tratamiento
    public ICollection<PlanTratamiento> Planes { get; set; }
}
```

### Actualización a Fisioterapeuta
Agregar campo para asociar al fisioterapeuta con uno o más equipos:

```csharp
public class Fisioterapeuta : Persona
{
    // ... campos existentes ...
    
    public int? EquipoId { get; set; }           // Equipo principal
    public ICollection<Equipo> Equipos { get; set; }  // Equipos adicionales
    public bool EsLiderEquipo { get; set; }       // Si es líder de algún equipo
}
```

---

## 4. Análisis de Gestión de Recursos

### Estado Actual
- `Sala` tiene campo `Capacidad` pero no se valida al agendar
- `RecursoTerapia` existe pero la validación de disponibilidad es débil
- No hay validación triple (profesional + sala + equipo) al crear citas

### Lo que Falta
- **Validación de capacidad de sala**: Verificar que no exceda el máximo de pacientes
- **Validación de recursos terapéuticos**:确保 que los equipos estén disponibles
- **Bloqueo triple**: Solo permitir agendar si los tres recursos están libres
- **Historial de disponibilidad**: Registrar cuándo una sala/equipo estuvo ocupado

### Flujo de Cita a Mejorar
```
1. Seleccionar paciente
2. Seleccionar tipo de cita (diagnóstico/sesión)
3. Seleccionar fisioterapeuta → verificar disponibilidad
4. Seleccionar fecha/hora → verificar agenda del fisioterapeuta
5. Seleccionar sala → verificar capacidad y disponibilidad
6. Seleccionar recursos → verificar inventario
7. Solo si todo OK → crear cita
```

---

## 5. Análisis de Normativa (RIPS, CUPS, CIE-10)

### Estado Actual
NO existe soporte para:
- Códigos CUPS en sesiones
- Códigos CIE-10 en sesiones
- Generación de RIPS
- Validación de glosas

### Lo que Falta Crear
1. **Catálogo CUPS**: Tabla con códigos CUPS de fisioterapia
```csharp
public class CodigoCUPS
{
    public int Id { get; set; }
    public string Codigo { get; set; }      // "891801"
    public string Descripcion { get; set; } // "Electroterapia"
    public int EspecialidadId { get; set; }  // Especialidad que puede realizarlo
    public decimal ValorUnitario { get; set; }
}
```

2. **Catálogo CIE-10**: Tabla con códigos de diagnóstico
```csharp
public class CodigoCIE10
{
    public int Id { get; set; }
    public string Codigo { get; set; }      // "M542"
    public string Descripcion { get; set; } // "Lumbalgia"
    public string Categoria { get; set; }    // "Sistema musculoesquelético"
}
```

3. **Módulo RIPS**: Generación de archivos RIPS
```csharp
public class ArchivoRIPS
{
    public int Id { get; set; }
    public DateTime FechaGeneracion { get; set; }
    public string TipoArchivo { get; set; }  // "AF", "AP", "AC", "AD", "AU"
    public string Contenido { get; set; }
    public bool Enviado { get; set; }
    public DateTime? FechaEnvio { get; set; }
}
```

---

## 6. Análisis de Consentimiento y Auditoría

### Estado Actual
NO existe:
- módulo de consentimiento
- sistema de audit trail
- validación de firmas

### Lo que Falta Crear

#### Modelo de Consentimiento
```csharp
public class Consentimiento
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string TipoConsentimiento { get; set; }  // "Tratamiento", "RIPS", "Interoperabilidad", "Telemedicina"
    public DateTime FechaConsentimiento { get; set; }
    public bool Otorgado { get; set; }
    public string? Observaciones { get; set; }
    public string FirmaDigital { get; set; }
    public DateTime FechaRevocacion { get; set; }
    public bool Activo { get; set; }
}
```

#### Modelo de Audit Trail
```csharp
public class AuditTrail
{
    public int Id { get; set; }
    public string Entidad { get; set; }      // "Sesion", "PlanTratamiento", etc.
    public int EntidadId { get; set; }
    public string Accion { get; set; }       // "Create", "Update", "Delete", "View"
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string DatosAnteriores { get; set; }  // JSON
    public string DatosNuevos { get; set; }      // JSON
    public string IP { get; set; }
}
```

---

## 7. Análisis del Flujo de Citas (Diagnóstico vs Sesión)

### Estado Actual
El sistema tiene `TipoCita` (Diagnóstico/Sesión) y `EstadoDiagnostico` en Cita, pero el flujo no está completamente definido:

**Lo que funciona:**
- Cita de diagnóstico con estado de diagnóstico (Pendiente/EnEspera/Diagnosticado)
- Cita de sesión asociada a un plan de tratamiento

**Lo que falta:**
- Flujo automático: después de diagnóstico → crear plan → agendar sesiones
- Validar que no se pueda agendar sesión sin diagnóstico
- Validar que no se pueda agendar sesión sin plan de tratamiento
- Contador de sesiones por plan

### Flujo Completo Propuesto
```
Paciente llega → Cita Diagnóstico → Fisioterapeuta evalúa
       ↓
¿Requiere tratamiento?
       ↓
    Sí → Crear Plan de Tratamiento → Agendar Sesiones
       ↓                                    ↓
    No → Cerrar caso                  Sesión 1, 2, 3...
                                                ↓
                              ¿Completó sesiones programadas?
                                    ↓                    ↓
                                 Sí → Cerrar plan      No → Continúa/Motivo
```

---

## 8. Resumen de Mejoras Prioritarias

| Prioridad | Módulo | Mejora | Complejidad |
|-----------|--------|--------|-------------|
| 🔴 Alta | PlanTratamiento | Agregar campos de equipo y responsable | Media |
| 🔴 Alta | Sesion | Agregar CUPS, CIE-10, firma | Alta |
| 🔴 Alta | Equipos | Crear entidad Equipo | Media |
| 🟡 Media | Citas | Validación triple de recursos | Alta |
| 🟡 Media | RIPS | Crear catálogo CUPS/CIE10 y módulo RIPS | Alta |
| 🟢 Baja | Consentimiento | Crear módulo de consentimiento | Media |
| 🟢 Baja | Auditoría | Crear audit trail | Media |

---

## 9. Recomendaciones de Implementación

### Fase 1: Modelos de Datos
1. Crear entidad `Equipo`
2. Agregar campos a `PlanTratamiento` (responsable, equipo, multidisciplinario)
3. Agregar campos a `Sesion` (CUPS, CIE-10, firma)
4. Crear catálogos `CodigoCUPS` y `CodigoCIE10`

### Fase 2: Lógica de Negocio
1. Implementar validación de recursos al crear citas
2. Implementar reglas de multidisciplinariedad
3. Validar especialidades vs CUPS

### Fase 3: Cumplimiento Normativo
1. Crear módulo de consentimiento
2. Implementar audit trail
3. Crear генерации RIPS

### Fase 4: Flujo de Usuario
1. Mejorar flujo diagnóstico → plan → sesiones
2. Notificaciones de reevaluación
3. Portal del paciente mejorado

---

## 10. Conclusión

El sistema actual tiene una base sólida para una clínica de fisioterapia, pero para convertirse en un sistema clínico completo que cumpla con la normativa colombiana y soporte flujos reales de trabajo en equipo, se requieren las mejoras descritas en este documento. La priorización建议 comenzar por los modelos de datos y la lógica de multidisciplinariedad, ya que son fundamentales para el flujo operativo diario.
