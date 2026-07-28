# Plan de Mejoras para Planes de Tratamiento - FisioTrackWeb

## Propuestas de Mejora Identificadas

Esta documento recopila las mejoras propuestas para el sistema de Planes de Tratamiento de FisioTrackWeb, organizadas por prioridad y complejidad de implementación.

---

## 1. Descuentos por EPS (Sistema de Precios por Seguro)

### Descripción
Permitir configurar precios diferenciados para los tipos de terapia según el EPS (Empresa Prestadora de Salud) del paciente. Actualmente el sistema maneja un precio único, pero en la realidad colombiana cada EPS tiene tarifas diferentes.

### Cambios Requeridos

#### Base de Datos
- Crear tabla `Tarifas_EPS` o modificar `TiposTerapia` para incluir precios por EPS
- Alternativa: Agregar tabla intermedia `TipoTerapia_PrecioEPS`

```sql
-- Propuesta de estructura
CREATE TABLE Tarifas_EPS (
    Id INT PRIMARY KEY,
    TipoTerapiaId INT FOREIGN KEY,
    EPSId INT FOREIGN KEY,
    Precio DECIMAL(10,2),
    Descripcion VARCHAR(255)
);
```

#### Backend
- Modificar DTOs para incluir precios por EPS
- Crear endpoint para gestionar tarifas EPS
- Modificar lógica de creación de Plan de Tratamiento para seleccionar EPS y aplicar descuento

#### Frontend
- Al crear/editar plan de tratamiento, mostrar selector de EPS
- Mostrar precio según EPS seleccionado
- Si el paciente tiene EPS asignada, usar esa por defecto

---

## 2. Gestión de Recursos por Sala y Equipo

### Descripción
Vincular recursos (equipos/terapias) a salas específicas y permitir seleccionar los recursos necesarios al crear un plan de tratamiento.

### Cambios Requeridos

#### Backend
- Modificar modelo `RecursoTerapia` para incluir `SalaId`
- Crear endpoint `GET /api/Salas` si no existe
- Modificar DTOs para incluir información de sala
- Al crear Plan de Tratamiento, permitir seleccionar múltiples recursos

#### Flujo Propuesto
1. Sistema obtiene lista de recursos disponibles (GET /api/Recursos)
2. Cada recurso muestra: nombre, tipo, sala asignada
3. Al crear Plan, el fisioterapeuta selecciona los recursos necesarios
4. El sistema valida disponibilidad de recursos al agendar citas

---

## 3. Asignación de Fisioterapeuta Fijo por Plan

### Descripción
Al crear un plan de tratamiento, asignar un fisioterapeuta específico que será el responsable de TODO el desarrollo del plan (todas las sesiones). Esto es importante porque:
- El paciente se siente más cómodo con un solo profesional
- El fisioterapeuta conoce todo el historial del tratamiento
- Se facilita el seguimiento y ajuste del plan

### Cambios Requeridos

#### Modelo de Datos
- Agregar `FisioterapeutaId` a `PlanTratamiento` (si no existe)
- Opcional: Crear tabla `PlanTratamiento_Fisioterapeuta` para historial de cambios

```csharp
// En PlanTratamiento.cs
public int? FisioterapeutaAsignadoId { get; set; }
public Fisioterapeuta? FisioterapeutaAsignado { get; set; }
```

#### Backend
- Modificar `CreatePlanTratamientoDto` para incluir `FisioterapeutaId`
- Modificar UseCase para guardar el fisioterapeuta asignado
- Modificar búsqueda de citas para filtrar por fisioterapeuta del plan
- Validar que el fisioterapeuta tenga disponibilidad en las fechas del plan

#### Frontend
- Al crear plan, mostrar dropdown de fisioterapeutas disponibles
- Mostrar especialidad y disponibilidad de cada fisioterapeuta
- Al agendar cita, sugerir primero al fisioterapeuta asignado

---

## 4. Mejoras Adicionales Identificadas

### 4.1 Validación de Fechas del Plan
- Al agendar cita, validar que la fecha esté dentro del rango `FechaInicio` y `FechaFin` del plan
- Mostrar advertencia si la cita cae fuera del período del plan

### 4.2 Control de Frecuencia Semanal
- El campo `FrecuenciaSemanal` en el plan actualmente no se usa al agendar
- Implementar sugerencias automáticas: si el plan dice "3 veces por semana", el sistema sugiere días disponibles

### 4.3 Historial de Citas por Plan
- Crear endpoint para ver todas las citas vinculadas a un plan específico
- Mostrar progreso: "Sesión 3 de 10" o "50% completado"

---

## Orden de Implementación Sugerido

| Fase | Funcionalidad | Complejidad | Prioridad |
|------|---------------|--------------|-----------|
| 1 | Asignar fisioterapeuta fijo al plan | Media | Alta |
| 2 | Descuentos por EPS | Media | Alta |
| 3 | Gestión de recursos/salas | Alta | Media |
| 4 | Validación de fechas y frecuencia | Baja | Media |
| 5 | Historial de citas por plan | Baja | Baja |

---

## Notas Técnicas

- Mantener compatibilidad con el flujo actual (Fase 1 según documento de análisis)
- Usar el patrón de arquitectura hexagonal existente
- Todos los cambios deben incluir pruebas unitarias
- Documentar cambios en la API para el equipo de frontend
-Al crear una terapia o el tipo de terapia, escoger que especialidades pueden atenderla
-Experciencia en la informacion de los fisioterapeutas
