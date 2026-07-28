# 📋 Guía de Integración: Salas en Citas y Sesiones

## 📍 Resumen de Cambios

Se ha implementado la integración de **Salas** con los módulos de **Citas** y **Sesiones**. Este documento describe cómo usar los nuevos servicios y componentes.

---

## 🔧 Nuevos Servicios Creados

### 1. **`salasService` - Gestión de Salas**

Ubicación: `src/services/salasService.js`

#### Métodos Disponibles:

```javascript
import { salasService } from "@/services/salasService";

// Obtener todas las salas
const salasAll = await salasService.getAll();

// Obtener salas por ID
const salaId = await salasService.getById(1);

// Obtener salas disponibles (filtradas por estado)
const salasDisponibles = await salasService.getByEstado("Disponible");

// Crear sala (admin)
await salasService.create({
  nombre: "Sala de Terapia 1",
  tipo: "Terapia Física",
  estado: "Disponible",
  ubicacion: "Piso 2, Ala Norte"
});

// Actualizar sala
await salasService.update(1, { estado: "Mantenimiento" });

// Eliminar sala
await salasService.delete(1);
```

---

### 2. **`citasService` - Actualizado con SalaId (Opcional)**

Ubicación: `src/services/citasService.js`

#### Cambios Principales:

- Campo `salaId` es **OPCIONAL** (puede ser `null`)
- Ahora incluye métodos para actualizar y cancelar citas

#### Crear Cita con Sala (Opcional):

```javascript
import { citasService } from "@/services/citasService";

await citasService.create({
  pacienteId: 1,
  fisioterapeutaId: 2,
  fechaHoraInicio: "2026-02-26T10:00:00-05:00",
  fechaHoraFin: "2026-02-26T11:00:00-05:00",
  estadoCitaId: 1,
  tipoCitaId: 1,
  salaId: 1,  // ← OPCIONAL
  notas: "Observaciones..."
});
```

---

### 3. **`sesionesService` - Nuevo Servicio con SalaId (Obligatorio)**

Ubicación: `src/services/sesionesService.js`

#### Métodos Disponibles:

```javascript
import { sesionesService } from "@/services/sesionesService";

// Obtener todas las sesiones
const sesionesAll = await sesionesService.getAll();

// Obtener sesión por ID
const sesionId = await sesionesService.getById(1);

// Obtener sesiones de un plan
const sesionesDelPlan = await sesionesService.getByPlan(1);

// ✅ Crear sesión (salaId es OBLIGATORIO)
// El servicio valida automáticamente que salaId sea proporcionado
try {
  await sesionesService.create({
    citaId: 1,
    planTratamientoId: 1,
    fisioterapeutaId: 2,
    salaId: 1,  // ← OBLIGATORIO - Sin esto, lanza error
    fecha: "2026-02-26T00:00:00",
    notasSesion: "Notas clínicas..."
  });
} catch (error) {
  console.error(error); // "El campo salaId es obligatorio para crear una sesión"
}

// Actualizar sesión
await sesionesService.update(1, {
  notasSesion: "Nuevas notas"
});

// Eliminar sesión
await sesionesService.delete(1);
```

---

## 🎨 Nuevos Componentes Creados

### 1. **`SalaSelector` - Selector Reutilizable de Salas**

Ubicación: `src/components/salas/SalaSelector.jsx`

#### Características:

- Dropdown con búsqueda de salas
- Filtro por estado (Disponible / Mantenimiento)
- Validación automática para sesiones (requerido)
- Muestra información detallada de la sala seleccionada

#### Uso en Citas:

```jsx
import SalaSelector from "@/components/salas/SalaSelector";

export default function CrearCitaPage() {
  const [salaId, setSalaId] = useState(null);

  return (
    <form onSubmit={handleSubmit}>
      {/* ... otros campos ... */}
      
      <SalaSelector
        onChange={setSalaId}
        selectedId={salaId}
        required={false}  // Opcional para citas
        className="mb-4"
      />

      <button type="submit">Crear Cita</button>
    </form>
  );
}
```

#### Uso en Sesiones:

```jsx
import SalaSelector from "@/components/salas/SalaSelector";

export default function CrearSesionPage() {
  const [salaId, setSalaId] = useState(null);

  const handleSubmit = (e) => {
    e.preventDefault();

    // Validar sala para sesión
    if (!salaId) {
      alert("Debes seleccionar una sala para crear una sesión");
      return;
    }

    sesionesService.create({
      // ... otros campos ...
      salaId: salaId,  // ← OBLIGATORIO
    });
  };

  return (
    <form onSubmit={handleSubmit}>
      {/* ... otros campos ... */}

      <SalaSelector
        onChange={setSalaId}
        selectedId={salaId}
        required={true}  // Obligatorio para sesiones
        className="mb-4"
      />

      <button type="submit">Crear Sesión</button>
    </form>
  );
}
```

### 2. **`SalasAdminPage` - Página de Gestión de Salas**

Ubicación: `src/pages/salas/SalasAdminPage.jsx`

#### Funcionalidades:

- ✅ Ver todas las salas
- ✅ Crear nuevas salas
- ✅ Editar salas existentes
- ✅ Eliminar salas
- ✅ Filtro por estado
- ✅ Validación de campos obligatorios

#### Acceso:

Este componente debe ser agregado a las rutas protegidas para administradores:

```jsx
// En App.jsx
import SalasAdminPage from "@/pages/salas/SalasAdminPage";

<Route
  path="/app/administracion/salas"
  element={
    <RoleGuard roles={["Admin"]}>
      <SalasAdminPage />
    </RoleGuard>
  }
/>
```

---

## 📊 Comparativa: Salas en Citas vs Sesiones

| Aspecto | Citas | Sesiones |
| :--- | :--- | :--- |
| **SalaId** | ❌ **Opcional** (nullable) | ✅ **Obligatorio** (required) |
| **Validación** | El sistema permite crear citas sin sala | El servicio valida que salaId sea proporcionado |
| **Caso de Uso** | Citas que no requieren sala specific | Todas las sesiones necesitan asignación de sala |
| **Componente** | `required={false}` | `required={true}` |

---

## 🔄 Flujo Completo Recomendado

### Para Crear una Cita con Sala:

```jsx
const handleCrearCita = async () => {
  try {
    // 1. Obtener salas disponibles (ya se hace automáticamente en SalaSelector)
    
    // 2. Usuario selecciona sala en el SalaSelector (opcional)
    
    // 3. Validar datos
    if (!pacienteId || !fisioterapeutaId || !fechaInicio || !fechaFin) {
      throw new Error("Campo obligatorio faltante");
    }
    
    // 4. Crear cita
    const nuevaCita = await citasService.create({
      pacienteId,
      fisioterapeutaId,
      fechaHoraInicio: fechaInicio,
      fechaHoraFin: fechaFin,
      estadoCitaId: 1,
      tipoCitaId: 1,
      salaId: salaId || null,  // Puede ser null si no se selecciona
      notas
    });

    console.log("Cita creada:", nuevaCita);
  } catch (error) {
    console.error("Error:", error);
  }
};
```

### Para Crear una Sesión con Sala:

```jsx
const handleCrearSesion = async () => {
  try {
    // 1. Obtener salas disponibles (ya se hace automáticamente en SalaSelector)
    
    // 2. Usuario DEBE seleccionar una sala
    if (!salaId) {
      alert("⚠️ Debes seleccionar una sala para la sesión");
      return;
    }
    
    // 3. Validar otros datos
    if (!citaId || !planId || !fisioterapeutaId) {
      throw new Error("Campo obligatorio faltante");
    }
    
    // 4. Crear sesión
    const nuevaSesion = await sesionesService.create({
      citaId,
      planTratamientoId: planId,
      fisioterapeutaId,
      salaId: salaId,  // ← OBLIGATORIO
      fecha: fechaSesion,
      notasSesion: notas
    });

    console.log("Sesión creada:", nuevaSesion);
  } catch (error) {
    // El servicio lanzará error si salaId es null
    if (error.message.includes("salaId")) {
      alert("⚠️ Error: " + error.message);
    } else {
      console.error("Error:", error);
    }
  }
};
```

---

## 📋 Actualización del contexto_api.md

El archivo `contexto_api.md` ha sido actualizado con:

✅ Nueva sección de Salas (`GET /api/salas`)  
✅ Actualización de DTOs de Citas con campo `salaId` (opcional)  
✅ Nuevo DTO de Sesiones con campo `salaId` (obligatorio)  
✅ Tabla comparativa de salas en citas vs sesiones  
✅ Flujo recomendado para crear citas y sesiones con salas

---

## 🚀 Próximos Pasos

1. **Integrar SalaSelector en páginas de creación de citas**
   - `src/pages/citas/CrearCitaPage.jsx` (si existe)
   - Usar `required={false}` para salas opcionales

2. **Integrar SalaSelector en páginas de creación de sesiones**
   - `src/pages/sesiones/CrearSesionPage.jsx` (si existe)
   - Usar `required={true}` para salas obligatorias
   - Validar que `salaId` sea proporcionado antes de guardar

3. **Agregar ruta para gestión de salas (admin)**
   - Ir a `src/App.jsx`
   - Agregar ruta para `SalasAdminPage`
   - Proteger con `RoleGuard` para administradores

4. **Agregar enlace en navegación**
   - Actualizar `src/components/Sidebar.jsx`
   - Agregar opción para "Gestión de Salas" en menú admin

5. **Probar flujos completos**
   - Crear salas desde admin
   - Crear citas sin sala
   - Crear citas con sala
   - Crear sesiones con sala (obligatorio)

---

## ⚠️ Puntos Importantes

✅ **Validación en Frontend**: El servicio `sesionesService.create()` valida automáticamente que `salaId` sea proporcionado  
✅ **Componente Reutilizable**: `SalaSelector` puede usarse en múltiples páginas  
✅ **Manejo de Errores**: La validación lanza errores descriptivos  
✅ **Salas Opcionales en Citas**: Se puede crear citas sin sala si es necesario  
✅ **Salas Obligatorias en Sesiones**: Se requiere validación manual adicional en el UI

---

## 📞 Dudas Frecuentes

**P: ¿Qué pasa si no selecciono sala en una cita?**  
R: Puedes crear la cita sin sala. El campo es `null` en la BD.

**P: ¿Qué pasa si no selecciono sala en una sesión?**  
R: El servicio lanza un error: "El campo salaId es obligatorio". El UI debe validar y mostrar advertencia.

**P: ¿Cómo obtengo salas disponibles?**  
R: Usa `salasService.getByEstado("Disponible")` o `salasService.getAll()` y filtra manualmente.

**P: ¿Puedo cambiar la sala después de crear una cita/sesión?**  
R: Sí, usa `citasService.update()` o `sesionesService.update()` con el nuevo `salaId`.

