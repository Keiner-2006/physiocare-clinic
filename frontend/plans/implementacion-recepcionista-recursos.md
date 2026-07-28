# Plan de Implementación: Recepcionista, Recursos y Mejoras

## 📋 Resumen

Este documento detalla los pasos para implementar:
1. **Nuevo Rol: Recepcionista** - Gestión de pacientes y citas
2. **Módulo de Recursos** - Inventario de equipos y materiales
3. **Integración de Recursos en Sesiones** - Programación y registro de recursos
4. **Separación de Formularios** - Datos principales vs. Diagnóstico
5. **Sistema de Alergias** - Checkbox para alergias comunes

---

## 1. Nuevo Rol: Recepcionista

### 1.1 Actualizar Roles del Sistema

**Archivo:** `src/lib/roles.js`

```javascript
export const ROLES = {
    ADMIN: 1,
    FISIO: 2,
    PACIENTE: 3,
    RECEPCIONISTA: 4,  // NUEVO
};
```

### 1.2 Actualizar AuthContext

**Archivo:** `src/context/AuthContext.jsx`

Agregar helper para recepcionista:
```javascript
isRecepcionista: user?.rolId === ROLES.RECEPCIONISTA,
```

### 1.3 Sidebar para Recepcionista

**Archivo:** `src/components/Sidebar.jsx`

```javascript
const NAV_ITEMS = [
    { to: "/dashboard", icon: Home, label: "Principal", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    { to: "/pacientes", icon: Users, label: "Pacientes", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    { to: "/citas", icon: Calendar, label: "Citas", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    // Recepcionista NO tiene acceso a fisioterapeutas, agenda general, reportes
];
```

### 1.4 Rutas para Recepcionista

**Archivo:** `src/App.jsx`

```javascript
// Recepcionista puede:
// - Ver lista de pacientes
// - Crear paciente (solo datos principales)
// - Ver/crear citas
// - NO puede crear planes de tratamiento
{ path: "pacientes", element: <RoleGuard roles={[1, 2, 4]}><PacientesListPage /></RoleGuard> },
{ path: "pacientes/nuevo", element: <RoleGuard roles={[1, 4]}><PacienteCreatePage modo="recepcionista" /></RoleGuard> },
{ path: "citas", element: <RoleGuard roles={[1, 2, 4]}><CitasPage /></RoleGuard> },
```

---

## 2. Separación de Formularios de Paciente

### 2.1 Modificar PacienteCreatePage

**Archivo:** `src/pages/pacientes/PacienteCreatePage.jsx`

```javascript
// Props: modo = "recepcionista" | "fisio" | "admin"
const { modo = "admin" } = useParams(); // o como prop

// Datos principales (todos los roles pueden editar)
const SECCION_DATOS_PRINCIPALES = [
    "primerNombre",
    "segundoNombre", 
    "primerApellido",
    "segundoApellido",
    "tipoDocumento",
    "numeroDocumento",
    "correoElectronico",
    "telefono",
    "direccion",
    "fechaNacimiento",
    "genero",
];

// Datos médicos (solo fisio/admin)
const SECCION_DATOS_MEDICOS = [
    "tipoDeSangre",
    "estadoCivil",
    "contactoEmergencia",
    "alergias",
    "medicamentos",
];
```

### 2.2 Sistema de Alergias con Checkbox

**Archivo:** `src/pages/pacientes/PacienteCreatePage.jsx`

```javascript
// Opciones de alergias predefinidas
const OPCIONES_ALERGIAS = [
    { id: "aceites", label: "Aceites de Masaje", value: "aceites" },
    { id: "metales", label: "Material Metálico", value: "metales" },
    { id: "latex", label: "Látex", value: "latex" },
    { id: "adhesivos", label: "Adhesivos/Tapes", value: "adhesivos" },
    { id: "frio", label: "Frío/Calor", value: "frio" },
    { id: "ninguna", label: "Sin Alergias Conocidas", value: "ninguna" },
];

// Componente de selección
const AlergiasSelector = ({ selected, onChange }) => (
    <div className="grid grid-cols-2 md:grid-cols-3 gap-3">
        {OPCIONES_ALERGIAS.map((alergia) => (
            <label key={alergia.id} className="flex items-center gap-2 p-3 border rounded-lg cursor-pointer hover:bg-slate-50">
                <input
                    type="checkbox"
                    checked={selected.includes(alergia.value)}
                    onChange={(e) => {
                        if (e.target.checked) {
                            onChange([...selected, alergia.value]);
                        } else {
                            onChange(selected.filter(a => a !== alergia.value));
                        }
                    }}
                    className="rounded text-indigo-600"
                />
                <span>{alergia.label}</span>
            </label>
        ))}
    </div>
);
```

---

## 3. Módulo de Recursos

### 3.1 Crear Servicio de Recursos

**Archivo:** `src/services/recursosService.js`

```javascript
import { apiJson, apiFetch } from "./api";

export const recursosService = {
    getAll: () => apiJson("/api/recursos"),
    getById: (id) => apiJson(`/api/recursos/${id}`),
    create: (data) => apiJson("/api/recursos", { method: "POST", body: data }),
    update: (id, data) => apiJson(`/api/recursos/${id}`, { method: "PUT", body: data }),
    delete: (id) => apiJson(`/api/recursos/${id}`, { method: "DELETE" }),
    
    // Registro de uso en sesiones
    registrarUsoSesion: (data) => apiJson("/api/Sesion_Recursos", { method: "POST", body: data }),
    getRecursosBySesion: (sesionId) => apiJson(`/api/Sesion_Recursos/sesion/${sesionId}`),
};
```

### 3.2 Crear Página de Recursos (Admin)

**Archivo:** `src/pages/recursos/RecursosPage.jsx`

```javascript
// Características:
// - Lista de recursos con búsqueda y filtros
// - CRUD completo (solo admin)
// - Indicador de stock bajo
// - Modal para crear/editar recurso

// Columnas de la tabla:
// - Nombre
// - Descripción
// - Stock Actual
// - Estado (Disponible, Stock Bajo, Agotado)
// - Acciones (Editar, Eliminar)
```

### 3.3 Rutas para Recursos

**Archivo:** `src/App.jsx`

```javascript
import RecursosPage from "@/pages/recursos/RecursosPage";

// En las rutas de Admin:
{ path: "recursos", element: <RoleGuard roles={[1]}><RecursosPage /></RoleGuard> },
```

---

## 4. Integración de Recursos en Sesiones

### 4.1 Modificar Página de Planes/Sesiones

**Archivo:** `src/pages/planes/PlanesPage.jsx` (o crear PlansDetailPage)

```javascript
// En la vista de detalle de un plan:

// 1. Programar recursos para futuras citas
const ProgramarRecursos = ({ citaId, recursosDisponibles }) => (
    <div>
        <h4>Recursos Programados para esta Cita</h4>
        <div className="space-y-2">
            {recursosProgramados.map((recurso) => (
                <div key={recurso.id} className="flex items-center justify-between p-3 bg-slate-50 rounded">
                    <span>{recurso.nombre}</span>
                    <span className="text-sm text-slate-500">Cant: {recurso.cantidad}</span>
                </div>
            ))}
        </div>
        <button onClick={() => setShowRecursosModal(true)}>
            + Agregar Recursos
        </button>
    </div>
);
```

### 4.2 Modificar Registro de Sesión

**Archivo:** `src/pages/sesiones/RegistrarSesionPage.jsx` (nueva página)

```javascript
// Al registrar una sesión:
// 1. Datos de la sesión (fecha, notas, progreso)
// 2. Recursos utilizados (selección múltiple)
// 3. Disminuye el stock automáticamente

const RegistrarSesionPage = () => {
    const [recursosUtilizados, setRecursosUtilizados] = useState([]);
    
    const handleGuardar = async () => {
        // 1. Guardar sesión
        const sesion = await sesionesService.create(datosSesion);
        
        // 2. Registrar recursos utilizados
        for (const recurso of recursosUtilizados) {
            await recursosService.registrarUsoSesion({
                sesionId: sesion.id,
                recursoTerapiaId: recurso.id,
                cantidadUtilizada: recurso.cantidad
            });
        }
    };
};
```

---

## 5. Flujo de Trabajo Completo

### 5.1 Recepcionista

```
1. Login como Recepcionista
2. Ir a Pacientes → Nuevo Paciente
3. Llenar solo datos principales
4. Guardar paciente
5. Ir a Citas → Nueva Cita
6. Seleccionar paciente, fecha, fisioterapeuta
7. Guardar cita
```

### 5.2 Fisioterapeuta

```
1. Login como Fisioterapeuta
2. Ir a Pacientes → Ver lista
3. Click en paciente → Historial
4. Crear Plan de Tratamiento (diagnóstico)
5. Programar sesiones con recursos
6. En cada sesión: Registrar notas + recursos usados
```

### 5.3 Admin

```
1. Login como Admin
2. Gestionar Recursos (alta, baja, modificaciones)
3. Ver reportes de uso de recursos
4. Gestionar todo el sistema
```

---

## 6. Endpoints Necesarios

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | /api/recursos | Listar recursos |
| POST | /api/recursos | Crear recurso (Admin) |
| PUT | /api/recursos/{id} | Actualizar recurso |
| DELETE | /api/recursos/{id} | Eliminar recurso |
| POST | /api/Sesion_Recursos | Registrar uso en sesión |
| GET | /api/Sesion_Recursos/sesion/{id} | Recursos de una sesión |

---

## 7. Orden de Implementación

### Fase 1: Configuración de Roles
- [ ] Actualizar `roles.js` con RECEPCIONISTA
- [ ] Actualizar `AuthContext.jsx`
- [ ] Actualizar Sidebar para recepcionista
- [ ] Actualizar PrivateRoute

### Fase 2: Formulario de Paciente
- [ ] Separar componentes de datos principales y médicos
- [ ] Agregar sistema de checkbox de alergias
- [ ] Controlar acceso según rol (recepcionista solo datos principales)

### Fase 3: Módulo de Recursos
- [ ] Crear `recursosService.js`
- [ ] Crear `RecursosPage.jsx`
- [ ] Agregar rutas en App.jsx

### Fase 4: Integración en Sesiones
- [ ] Crear modal de selección de recursos
- [ ] Programar recursos en citas
- [ ] Registrar recursos al completar sesión

---

## 8. Consideraciones Técnicas

### Manejo de Stock
- Al registrar recursos en sesión, disminuir stock automáticamente
- Mostrar advertencia si stock < 5 unidades
- No permitir uso si stock = 0

### Validaciones
- Recepcionista no puede acceder a datos médicos de pacientes
- Solo Admin puede eliminar recursos
- Solo Fisioterapeuta puede crear planes de tratamiento
