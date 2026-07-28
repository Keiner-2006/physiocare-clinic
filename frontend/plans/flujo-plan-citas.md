# Flujo de Plan de Tratamiento a Citas - Análisis y Propuesta

## Estado Actual

### Módulos Involucrados

1. **Planes de Tratamiento** (`/app/planes`)
   - Define: tipo de terapia, sesiones programadas, frecuencia semanal, fecha inicio, fecha fin
   - API: `POST /api/PlanesTratamiento`, `GET /api/PlanesTratamiento`

2. **Citas** (`/app/citas`)
   - Busca horarios disponibles por día de la semana
   - API: `GET /api/Horario_Disponibilidad/disponibles-por-terapia/{tipoTerapiaId}?diaSemana={dia}`

3. **Agenda/Disponibilidad** (`/app/agenda`)
   - Gestiona horarios de cada fisioterapeuta
   - API: `GET /api/Disponibilidad/fisioterapeuta/{id}`, `POST /api/Disponibilidad`

---

## Inconsistencias Identificadas

### 1. Desconexión Plan ↔ Citas
- El Plan tiene un **rango de fechas** (fechaInicio, fechaFin)
- La Cita busca por **día de la semana** (0-6 = Domingo-Sábado)
- No hay validación de que la cita caiga dentro de las fechas del plan

### 2. Frecuencia del Plan no se usa
- El Plan define `frecuenciaSemanal` (ej: 3 veces por semana)
- Al agendar citas, no se valida ni se sugiere la frecuencia

### 3. Búsqueda de Horarios
- Endpoint actual: `/api/Horario_Disponibilidad/disponibles-por-terapia/{tipoTerapiaId}?diaSemana={dia}`
- Devuelve fisioterapeutas disponibles según su agenda registrada

---

## Flujo Ideal (Propuesta)

### Scenario: Crear cita desde un Plan de Tratamiento

```
1. Seleccionar Paciente con Plan Activo
   ↓
2. Sistema detecta Plan → Muestra:
   - Tipo de terapia
   - Frecuencia semanal (ej: 3 veces/semana)
   - Fecha inicio: 01/03/2026
   - Fecha fin: 30/04/2026
   ↓
3. Seleccionar Fecha de la Cita
   - Sistema filtra solo días dentro del rango del plan
   ↓
4. Buscar Horarios Disponibles
   - API: /api/Disponibilidad/disponibles-por-terapia/{tipoTerapiaId}?diaSemana={dia}
   - Muestra: fisioterapeuta, día, hora inicio, hora fin
   ↓
5. Seleccionar Horario
   ↓
6. Confirmar Cita
   - Se crea la cita vinculada al plan
```

---

## Propuesta de Mejora (Fase 2)

### Cambios en el Frontend

1. **Al seleccionar paciente con plan activo**:
   - Mostrar info del plan (tipo terapia, frecuencia, fechas)
   - Calcular días sugeridos basados en frecuencia

2. **Al seleccionar fecha**:
   - Validar que esté dentro del rango del plan
   - Mostrar advertencia si está fuera

3. **Al buscar horarios**:
   - Ya funciona con el endpoint actual
   - Mejorar UX mostrando fisioterapeuta disponible

### Cambios en el Backend (sugeridos)

1. **Nuevo endpoint sugerido**:
```
GET /api/Disponibilidad/disponibles-por-plan?planId={planId}&fecha={fecha}
```

2. **O mejor aún**:
```
GET /api/PlanesTratamiento/{planId}/siguiente-sesion
```
Devolvería la fecha sugerida y horarios disponibles

---

## Validación de Frecuencia

### Ejemplo: Plan con frecuencia 3/semana

| Semana | Día 1 | Día 2 | Día 3 |
|--------|-------|-------|-------|
| 1      | ✓     | ✓     | ✓     |
| 2      | ✓     | ✓     | ✓     |

El sistema podría:
- Suggest 3 días diferentes por semana
- Alertar si el paciente no ha completado las sesiones

---

## Conclusión

**Actualmente**: El sistema permite agendar citas sin validar contra el plan.

**Recomendación**: 
1. Por ahora, dejar como está (el receptionist puede gestionar manualmente)
2. En Fase 2: Vincular citas con planes y validar fechas
3. En Fase 3: Sistema automático de suggest de horarios basado en el plan

---

*Documento creado: 2026-02-27*
