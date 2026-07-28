# Plan de Implementación de Mejoras - FisioTrackWeb (Versión Simplificada)

Este documento presenta las mejoras organizadas por prioridad, simplificando donde sea posible sin perder funcionalidad.

---

## 1. Plan de Tratamiento: Fechas Proyectadas vs. Reales

### Propuesta Original
Separar completamente "plan teórico" de "citas reales" con fechas separadas.

### Análisis y Simplificación

**¿Es necesario separar en dos entidades?** No. Solo necesitamos agregar campos de seguimiento.

**Enfoque simplificado:**

En lugar de crear entidades separadas, solo agregar campos de control al `PlanTratamiento` existente:

```csharp
public class PlanTratamiento
{
    // ... campos existentes ...
    
    // Fechas -现有的FechaInicio y FechaFin pueden ser las "proyectadas"
    // Solo agregar:
    public DateTime? FechaProyeccionFin { get; set; }  // Fecha objetivo
    public DateTime? FechaRealCierre { get; set; }     // Cuándo realmente terminó
    
    // Seguimiento de sesiones
    public int SesionesRealizadas { get; set; }  // Se calcula automáticamente
    
    // Control de reevaluación
    public int? SesionesAntesReevaluacion { get; set; }  // ej. 10
    public DateTime? ProximaReevaluacion { get; set; }
    public bool RequiereReevaluacion { get; set; }
}
```

**Lógica simple:** Cuando `SesionesRealizadas >= SesionesAntesReevaluacion`, marcar `RequiereReevaluacion = true`.

### Conclusión: ✅ Mantener con simplificación mínima

---

## 2. Gestión de Recursos: Profesional, Sala y Equipo

### Propuesta Original
Validación triple simultánea (profesional + sala + equipo) antes de agendar.

### Análisis y Simplificación

**¿Es tan complejo?** Un poco, pero es necesario para evitar conflictos.

**Enfoque simplificado:**

En lugar de validar "equipo", solo validar:
1. Fisioterapeuta disponible
2. Sala disponible (respetando capacidad)

```csharp
public class ValidacionAgenda
{
    public ResultadoValidacion Validar(
        int fisioterapeutaId, 
        DateTime fechaHora, 
        int salaId,
        int duracionMinutos)
    {
        // 1. Validar fisioterapeuta
        if (!FisioterapeutaDisponible(fisioterapeutaId, fechaHora, duracionMinutos))
            return Error("Fisioterapeuta no disponible");
            
        // 2. Validar sala
        var ocupacionSala = ObtenerOcupacionSala(salaId, fechaHora);
        var sala = ObtenerSala(salaId);
        
        if (ocupacionSala + 1 > sala.CapacidadMaxima)
            return Error("Sala sin capacidad");
            
        if (!SalaDisponibleEnHorario(sala, fechaHora))
            return Error("Sala no disponible en ese horario");
            
        return OK();
    }
}
```

**No es necesario validar "equipo de recursos"** - Los recursos (equipos, camillas) se asignan por sesión, no bloquean agenda.

### Conclusión: ✅ Simplificar a validación de 2 recursos (fisio + sala)

---

## 3. Múltiples Fisioterapeutas en un Plan

### Propuesta Original
Crear tabla `Equipos` y relacionar fisioterapeutas.

### Análisis y Simplificación

**Ya acordamos descartarlo.** Usar especialidades existentes.

**Enfoque simplificado:**

```csharp
public class PlanTratamiento
{
    // Fisioterapeuta principal
    public int FisioterapeutaResponsableId { get; set; }
    
    // Control de multidisciplinariedad
    public bool PermiteOtrosProfesionales { get; set; }  // Por defecto: false
    
    // Solo para casos especiales (ACV, lesión medular, etc.)
    public bool EsCasoComplejo { get; set; }
}
```

**Lógica simple:**
```
SI PermiteOtrosProfesionales == true:
    → Cualquier fisioterapeuta PUEDE atender
    
SI EsCasoExcepcional == true:
    → El sistema PERMITE intervenir a profesionales de otras especialidades
    
Por defecto (ambos false):
    → Solo el FisioterapeutaResponsable PUEDE atender
```

### Conclusión: ✅ Implementar con enfoque simplificado

---

## 4. Alineamiento Normativo: RIPS, CUPS, CIE-10

### Propuesta Original
Crear tablas completas de CUPS y CIE-10, módulo de generación RIPS.

### Análisis y Simplificación

**¿Es necesario crear tablas completas de códigos?** 
- CUPS: Sí, pero simplificado - solo los常用的 de fisioterapia
- CIE-10: Opcional al inicio, puede integrarse después con un servicio externo

**Enfoque simplificado:**

**Fase 1 (Mínimo viable):**
```csharp
public class Sesion
{
    // Solo agregar campos opcionales inicialmente
    public string? CodigoProcedimiento { get; set; }  // CUPS - texto libre al inicio
    public string? CodigoDiagnostico { get; set; }    // CIE-10 - texto libre al inicio
}
```

**Fase 2 (Mejora):**
```csharp
// Catálogo básico de CUPS de fisioterapia (solo los más usados)
public class CatProcedimientos
{
    public int Id { get; set; }
    public string Codigo { get; set; }     // "891801"
    public string Nombre { get; set; }      // "Electroterapia"
    public int EspecialidadId { get; set; } // Validación por especialidad
}
```

**No crear tabla CIE-10 completa** - Usar un dropdown con los diagnósticos más comunes de fisioterapia o integrar con API externa.

**Módulo RIPS:** Postergar para fase 2. Por ahora, solo guardar los códigos en la sesión es suficiente.

### Conclusión: ✅ Simplificar drásticamente - solo campos de texto al inicio

---

## 5. Validación de Especialidades, Firmas, Auditoría y Consentimiento

### Propuesta Original
Crear sistema completo de validaciones, firmas digitales, audit trail y consentimientos.

### Análisis y Simplificación

**Analicemos cada uno:**

#### 5.1 Validación de Especialidades
- **Estado actual:** Ya existe `Fisioterapeuta_Especialidad`
- **Mejora needed:** Ninguna real - ya funciona
- **Lo único:** Validar que el fisio pueda hacer ciertos procedimientos

```csharp
// Simplificado: Al crear sesión, verificar que el fisio tenga la especialidad del plan
if (!FisioterapeutaTieneEspecialidad(terapeutaId, plan.TiposTerapia.EspecialidadId))
    return Error("Fisioterapeuta no tiene la especialidad requerida");
```

#### 5.2 Firmas
- **Propuesta original:** Firma digital compleja con hash
- **Simplificación:** Usar simplemente el ID del fisioterapeuta + timestamp

```csharp
public class Sesion
{
    public int TerapeutaId { get; set; }  // Ya existe - actúa como "firma"
    public DateTime? FechaHoraAtencion { get; set; }  // Timestamp de atención
    public string? NotaFinalizacion { get; set; }     // "Firmado" cuando se completa
}
```
**No necesita blockchain ni certificados digitales** - El ID del usuario que registra la sesión es suficiente evidencia.

#### 5.3 Audit Trail
- **Propuesta original:** Registrar cada acceso a historia
- **Simplificación:** Registrar solo cambios importantes (crear, modificar estado)

```csharp
// Solo para eventos críticos
public class LogAuditoria
{
    public int Id { get; set; }
    public string Accion { get; set; }    // "CrearPlan", "CancelarSesion", "Pago"
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string Detalle { get; set; }   // "Plan #5 creado para paciente #3"
}
```

**No registrar "ver historia"** - Eso es exceso y afecta rendimiento.

#### 5.4 Consentimiento
- **Propuesta original:** Módulo completo de consentimientos
- **Simplificación:** Un simple checkbox al registrar paciente

```csharp
public class Paciente
{
    // ... campos existentes ...
    
    // Consentimientos simples
    public bool ConsentimientoTratamiento { get; set; }
    public bool ConsentimientoRIPS { get; set; }
    public bool ConsentimientoInteroperabilidad { get; set; }
    public DateTime? FechaConsentimientos { get; set; }
}
```

### Conclusión: ✅ Simplificar todo significativamente

---

## Resumen: Plan Simplificado Final

| Mejora | Original | Simplificado | Cambios |
|--------|----------|--------------|---------|
| **Plan vs Citas** | Entidades separadas | Solo agregar 3 campos de control | ✅ |
| **Recursos** | Validación triple | Validación doble (fisio + sala) | ✅ |
| **Multi-fisio** | Tabla Equipo nueva | Flags en PlanTratamiento + especialidades | ✅ |
| **CUPS/CIE10** | Catálogos completos | Campos de texto libre al inicio | ✅ |
| **RIPS** | Módulo completo | Postergar a fase 2 | ✅ |
| **Especialidades** | Sistema nuevo | Ya existe - solo validar | ✅ |
| **Firmas** | Firma digital | Timestamp + usuario | ✅ |
| **Auditoría** | Registro completo | Solo eventos críticos | ✅ |
| **Consentimiento** | Módulo complejo | Simple checkbox | ✅ |

---

## Modelo Final Propuesto para PlanTratamiento

```csharp
public class PlanTratamiento
{
    // Identificación
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int TiposTerapiaId { get; set; }
    public int EstadoPlanTratamientoId { get; set; }
    
    // === MULTIDISCIPLINARIEDAD (simplificado) ===
    public int FisioterapeutaResponsableId { get; set; }
    public bool PermiteOtrosProfesionales { get; set; }  // Por defecto: false
    public bool EsCasoComplejo { get; set; }              // ACV, etc.
    
    // Sesiones
    public int SesionesProgramadas { get; set; }
    public int SesionesRealizadas { get; set; }           // Se calcula automáticamente
    public int FrecuenciaSemanal { get; set; }
    
    // Fechas
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaProyeccionFin { get; set; }     // Fecha objetivo
    public DateTime? FechaRealCierre { get; set; }        // Cuándo cerró realmente
    
    // Reevaluación
    public int? SesionesAntesReevaluacion { get; set; }   // ej. 10
    public DateTime? ProximaReevaluacion { get; set; }
    public bool RequiereReevaluacion { get; set; }
    
    // Finanzas
    public decimal ValorTotal { get; set; }
    public decimal SaldoPendiente { get; set; }
    public EstadoPago EstadoPago { get; set; }
}
```

---

## Modelo Final Propuesto para Sesion

```csharp
public class Sesion
{
    // Identificación
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int PlanTratamientoId { get; set; }
    
    // Recursos
    public int TerapeutaId { get; set; }         // Quién atendió
    public int SalaId { get; set; }
    
    // === NORMATIVA (simplificado) ===
    public string? CodigoProcedimiento { get; set; }   // CUPS - texto libre
    public string? CodigoDiagnostico { get; set; }      // CIE-10 - texto libre
    
    // Fechas
    public DateTime FechaHora { get; set; }       // Programada
    public DateTime? FechaHoraReal { get; set; } // Cuando realmente se atendió
    
    // Estado
    public EstadoSesion Estado { get; set; }      // Programada, Completada, Cancelada, NoAsistio
    public bool Realizada { get; set; }
    
    // Contenido (simplificado)
    public string? NotasSesion { get; set; }
    public string? Recomendaciones { get; set; }
    
    // Firma simple (timestamp + usuario = "firma")
    public DateTime? FechaHoraAtencion { get; set; }
}
```

---

## Conclusión

Este plan simplificado:
1. **No agrega entidades nuevas** (eliminamos "Equipo")
2. **Usa lo que ya existe** (especialidades, fisioterapeutas)
3. **Posterga lo complejo** (RIPS, catálogos completos)
4. **Simplifica el audit** (solo eventos críticos)
5. **Cumple el mismo objetivo** con mucho menos esfuerzo

**Es un plan práctico y realizable** que puede implementarse en semanas, no meses.
