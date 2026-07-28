# ✅ Resumen: Integración de Salas con Citas y Sesiones - COMPLETADO

## 📦 Cambios Realizados

### 1. Servicios Creados/Actualizados

| Servicio | Ubicación | Estado | Cambios |
| :--- | :--- | :--- | :--- |
| **`salasService`** | `src/services/salasService.js` | ✅ CREADO | Completo: getAll, getById, getByEstado, create, update, delete |
| **`citasService`** | `src/services/citasService.js` | ✅ ACTUALIZADO | Agregado salaId (opcional), métodos update, cancel, delete |
| **`sesionesService`** | `src/services/sesionesService.js` | ✅ CREADO | Completo: getAll, getById, getByPlan, create (con validación de salaId), update, delete |

---

### 2. Componentes Creados

| Componente | Ubicación | Función |
| :--- | :--- | :--- |
| **`SalaSelector`** | `src/components/salas/SalaSelector.jsx` | Dropdown reutilizable para seleccionar salas con filtros y búsqueda |
| **`SalasAdminPage`** | `src/pages/salas/SalasAdminPage.jsx` | Panel CRUD completo para administrar salas (crear, editar, eliminar) |

---

### 3. Documentación Actualizada

| Archivo | Cambios |
| :--- | :--- |
| **`contexto_api.md`** | ✅ Agregada sección de Salas con endpoints y DTOs<br/>✅ Actualizado CreateCitaDto y CitaDto con campo salaId (opcional)<br/>✅ Agregado CreateSesionDto y SesionDto con campo salaId (obligatorio)<br/>✅ Tabla comparativa de salas en Citas vs Sesiones<br/>✅ Flujo recomendado para crear citas y sesiones con salas |
| **`INTEGRACION_SALAS.md`** | ✅ CREADO - Guía completa de integración con ejemplos de código |

---

## 🔑 Diferencias Clave: Citas vs Sesiones

### Citas (salaId es OPCIONAL)
```javascript
await citasService.create({
  pacienteId: 1,
  fisioterapeutaId: 2,
  fechaHoraInicio: "2026-02-26T10:00:00",
  fechaHoraFin: "2026-02-26T11:00:00",
  estadoCitaId: 1,
  tipoCitaId: 1,
  salaId: 1,  // ❌ OPCIONAL - puede ser null
  notas: "..."
});
```

### Sesiones (salaId es OBLIGATORIO)
```javascript
// ✅ Automático: El servicio valida que salaId sea proporcionado
try {
  await sesionesService.create({
    citaId: 1,
    planTratamientoId: 1,
    fisioterapeutaId: 2,
    salaId: 1,  // ✅ OBLIGATORIO - sin esto, error
    fecha: "2026-02-26",
    notasSesion: "..."
  });
} catch (error) {
  // Error: "El campo salaId es obligatorio para crear una sesión"
}
```

---

## 🎯 Endpoints API Mapeados

### Salas
```
GET    /api/salas                     → salasService.getAll()
GET    /api/salas/{id}                → salasService.getById(id)
GET    /api/salas?estado=Disponible   → salasService.getByEstado("Disponible")
POST   /api/salas                     → salasService.create(data)
PUT    /api/salas/{id}                → salasService.update(id, data)
DELETE /api/salas/{id}                → salasService.delete(id)
```

### Citas (actualizado)
```
POST   /api/citas                     → citasService.create(data)  [con salaId opcional]
GET    /api/citas                     → citasService.getAll()
GET    /api/citas/{id}                → citasService.getById(id)
PUT    /api/citas/{id}                → citasService.update(id, data)
PUT    /api/citas/{id}/cancelar       → citasService.cancel(id, motivo)
DELETE /api/citas/{id}                → citasService.delete(id)
```

### Sesiones (nuevo)
```
POST   /api/sesiones                  → sesionesService.create(data)  [salaId REQUERIDO]
GET    /api/sesiones                  → sesionesService.getAll()
GET    /api/sesiones/{id}             → sesionesService.getById(id)
GET    /api/sesiones/plan/{planId}    → sesionesService.getByPlan(planId)
PUT    /api/sesiones/{id}             → sesionesService.update(id, data)
DELETE /api/sesiones/{id}             → sesionesService.delete(id)
```

---

## 🚀 Cómo Usar en Páginas Existentes

### En una página de Crear Cita:

```jsx
import { useState } from "react";
import { citasService } from "@/services/citasService";
import SalaSelector from "@/components/salas/SalaSelector";

export default function CrearCitaPage() {
  const [salaId, setSalaId] = useState(null);
  // ... otros estado ...

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      // Validar campos obligatorios
      if (!pacienteId || !fisioterapeutaId || !fechaInicio || !fechaFin) {
        alert("Completa todos los campos obligatorios");
        return;
      }

      // Crear cita (salaId es opcional)
      await citasService.create({
        pacienteId,
        fisioterapeutaId,
        fechaHoraInicio: fechaInicio,
        fechaHoraFin: fechaFin,
        estadoCitaId: 1,
        tipoCitaId: tiposCita,
        salaId: salaId || null,  // Opcional
        notas
      });

      alert("✅ Cita creada exitosamente");
      // Redirigir o actualizar lista...
    } catch (error) {
      alert("❌ Error: " + error.message);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      {/* ... otros campos ... */}

      {/* Selector de sala (OPCIONAL) */}
      <SalaSelector
        onChange={setSalaId}
        selectedId={salaId}
        required={false}
      />

      <button type="submit">Crear Cita</button>
    </form>
  );
}
```

### En una página de Crear Sesión:

```jsx
import { useState } from "react";
import { sesionesService } from "@/services/sesionesService";
import SalaSelector from "@/components/salas/SalaSelector";

export default function CrearSesionPage() {
  const [salaId, setSalaId] = useState(null);
  // ... otros estado ...

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      // Validar que TODOS los campos sean proporcionados
      if (!citaId || !planId || !fisioterapeutaId || !salaId) {
        alert("⚠️ Completa todos los campos obligatorios (incluyendo Sala)");
        return;
      }

      // Crear sesión (salaId es OBLIGATORIO)
      // El servicio también valida automáticamente
      await sesionesService.create({
        citaId,
        planTratamientoId: planId,
        fisioterapeutaId,
        salaId: salaId,         // ✅ OBLIGATORIO
        fecha: fechaSesion,
        notasSesion: notas
      });

      alert("✅ Sesión creada exitosamente");
      // Redirigir o actualizar lista...
    } catch (error) {
      alert("❌ Error: " + error.message);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      {/* ... otros campos ... */}

      {/* Selector de sala (OBLIGATORIO) */}
      <SalaSelector
        onChange={setSalaId}
        selectedId={salaId}
        required={true}
      />

      <button type="submit" disabled={!salaId}>
        Crear Sesión
      </button>
    </form>
  );
}
```

---

## 📋 DTOs en Frontend

### Cita (Request)
```typescript
interface CreateCitaDto {
  pacienteId: number;
  fisioterapeutaId: number;
  fechaHoraInicio: string;    // ISO 8601
  fechaHoraFin: string;       // ISO 8601
  estadoCitaId: number;
  notas?: string;
  tipoCitaId: number;
  salaId?: number;            // ❌ OPCIONAL
}
```

### Cita (Response)
```typescript
interface CitaDto {
  id: number;
  pacienteId: number;
  fisioterapeutaId: number;
  fechaHoraInicio: string;
  fechaHoraFin: string;
  estadoCitaId: number;
  notas?: string;
  tipoCitaId: number;
  salaId?: number;            // ❌ OPCIONAL
  motivoCancelacion?: string;
}
```

### Sesión (Request)
```typescript
interface CreateSesionDto {
  citaId: number;
  planTratamientoId: number;
  fisioterapeutaId: number;
  salaId: number;             // ✅ OBLIGATORIO
  fecha: string;              // ISO 8601
  notasSesion?: string;
}
```

### Sesión (Response)
```typescript
interface SesionDto {
  id: number;
  citaId: number;
  planTratamientoId: number;
  fisioterapeutaId: number;
  salaId: number;             // ✅ OBLIGATORIO
  fecha: string;
  notasSesion?: string;
}
```

### Sala
```typescript
interface SalaDto {
  id: number;
  nombre: string;
  tipo: string;               // Ej: "Terapia Física"
  estado: string;             // "Disponible" | "Mantenimiento"
  ubicacion?: string;         // Ubicación opcional
}
```

---

## ✨ Características Implementadas

### `SalaSelector` Component
- ✅ Dropdown dinámico de salas
- ✅ Búsqueda y filtrado automático
- ✅ Filtro por estado (Disponible/Mantenimiento)
- ✅ Indicador visual de estado
- ✅ Información detallada de sala seleccionada
- ✅ Prop `required` para validación en UI
- ✅ Manejo de errores con mensajes amigables
- ✅ Estado de carga

### `SalasAdminPage` Component
- ✅ Vista de todas las salas registradas
- ✅ Crear nuevas salas
- ✅ Editar salas existentes
- ✅ Eliminar salas
- ✅ Tipos predefinidos (Terapia Física, Psicología, etc.)
- ✅ Estados (Disponible, Mantenimiento)
- ✅ Validación de campos obligatorios
- ✅ Tabla responsiva
- ✅ Manejo de errores

### Servicios
- ✅ Validación automática en `sesionesService.create()` para `salaId`
- ✅ Manejo de errores descriptivos
- ✅ Fallback a arrays vacíos en caso de fallo
- ✅ Métodos CRUD completos
- ✅ Filtrado por estado en salas

---

## 📚 Documentación Disponible

1. **`contexto_api.md`** - Documentación actualizada con DTOs y endpoints de salas
2. **`INTEGRACION_SALAS.md`** - Guía completa de integración con ejemplos
3. **Comentarios en código** - Cada servicio y componente tiene JSDoc detallado

---

## 🎯 Próximas Acciones Recomendadas

1. **Agregar rutas en `App.jsx`**:
   - Ruta para `/app/administracion/salas` → `SalasAdminPage`
   - Protegidas con `RoleGuard` para Admin

2. **Actualizar `Sidebar.jsx`**:
   - Agregar enlace "Gestión de Salas" en menú admin

3. **Integrar en páginas existentes**:
   - Buscar páginas de creación/edición de citas
   - Buscar páginas de creación/edición de sesiones
   - Agregar `SalaSelector` en los formularios correspondientes

4. **Validación en UI**:
   - Citas: Mostrar selector opcional
   - Sesiones: Mostrar selector obligatorio + validación + mensaje de error

5. **Testing**:
   - Crear sala desde admin
   - Crear cita sin sala
   - Crear cita con sala
   - Crear sesión SIN sala (debe mostrar error)
   - Crear sesión CON sala (debe funcionar)

---

## ✅ Checklist de Implementación

- [x] Servicio de salas creado
- [x] Servicio de citas actualizado (salaId opcional)
- [x] Servicio de sesiones creado (salaId obligatorio con validación)
- [x] Componente SalaSelector creado y funcional
- [x] Página SalasAdminPage creada con CRUD completo
- [x] DTOs actualizados en contexto_api.md
- [x] Guía de integración INTEGRACION_SALAS.md creada
- [x] Validación automática en sesionesService.create()
- [ ] Rutas agregadas en App.jsx (PENDIENTE - Hacer manualmente)
- [ ] Sidebar actualizado con enlace a salas (PENDIENTE - Hacer manualmente)
- [ ] Componentes de citas actualizados con SalaSelector (PENDIENTE - Buscar y actualizar)
- [ ] Componentes de sesiones actualizados con SalaSelector (PENDIENTE - Buscar y actualizar)

---

## 📞 Notas Importantes

✅ **Validación en Frontend**: El servicio `sesionesService.create()` valida que `salaId` esté presente  
✅ **Componente Reutilizable**: `SalaSelector` puede usarse en múltiples páginas  
✅ **Manejo de Errores**: Los servicios lanzan errores descriptivos  
✅ **Salas Opcionales**: Las citas no requieren sala  
✅ **Salas Obligatorias**: Las sesiones requieren sala (validado en servicio + UI)  
✅ **DTOs Correctos**: Todos los DTOs reflejan la estructura del backend  

---

## 📖 Archivos Modificados/Creados

```
src/
├── services/
│   ├── salasService.js                    ✅ NUEVO
│   ├── citasService.js                    ✅ ACTUALIZADO
│   └── sesionesService.js                 ✅ NUEVO
├── components/
│   └── salas/
│       └── SalaSelector.jsx               ✅ NUEVO
└── pages/
    └── salas/
        └── SalasAdminPage.jsx             ✅ NUEVO

Raíz:
├── contexto_api.md                        ✅ ACTUALIZADO
└── INTEGRACION_SALAS.md                   ✅ NUEVO
```

---

**Versión**: 1.0 Completado  
**Fecha**: 25 de Febrero, 2026  
**Estado**: ✅ LISTO PARA INTEGRACIÓN EN FRONTEND
