# 📋 Plan de Reestructuración del Frontend - Nuevo Flujo de Trabajo

> **Objetivo**: Adaptar el frontend al nuevo flujo de trabajo definido por el backend:
> 1. Recepcionista agenda cita → 2. Fisioterapeuta crea Plan de Tratamiento → 3. Registra Diagnóstico Presuntivo → 4. Atiende Sesión → 5. Finaliza con códigos (CIE-10, procedimiento) → 6. Sistema аудита todo

---

## 🔴 Problemas Críticos Identificados

### 1. Incompatibilidad de Roles
| Frontend Actual | Backend Nuevo | Acción |
|---|---|---|
| `ROLES.ADMIN = 1` | `rolId: 1 = Administrador` | ✅ Coincide |
| `ROLES.PACIENTE = 2` | `rolId: 2 = Profesional (Fisio)` | ❌ INCORRECTO |
| `ROLES.FISIO = 3` | `rolId: 3 = Paciente` | ❌ INCORRECTO |
| `ROLES.RECEPCIONISTA = 4` | No existe rol 4 | ❌ Eliminar |

**Impacto**: Todas las verificaciones de permisos están incorrectas.

### 2. Plan de Tratamiento Sin Nuevos Campos
El backend ahora incluye:
- `fisioterapeutaResponsableId` - ID del fisioterapeuta responsable
- `esCasoComplejo` - Boolean para casos complejos
- `esMultidisciplinario` - Boolean para tratamiento multidisciplinario

### 3. Diagnóstico No Integrado
- No existe componente para crear diagnóstico PRESUNTIVO
- No existe funcionalidad para CONFIRMAR diagnóstico con evidencia CIE-10

### 4. Sesiones Sin Códigos de Finalización
- El endpoint `/api/sesiones/{id}/finalizar` ahora requiere:
  - `codigoCie10` - Código CIE-10 del diagnóstico
  - `codigoProcedimiento` - Código del procedimiento realizado

---

## 📦 Fase 1: Sistema de Roles y Servicios API

### 1.1 Actualizar `src/lib/roles.js`

```javascript
// NUEVA DEFINICIÓN DE ROLES
export const ROLES = {
    ADMIN: 1,         // Administrador - acceso total
    PROFESIONAL: 2,   // Fisioterapeuta/Profesional de salud
    PACIENTE: 3,      // Paciente - portal propio
};

// Helper functions
export const isAdminRole = (rolId) => rolId === ROLES.ADMIN;
export const isProfesionalRole = (rolId) => rolId === ROLES.ADMIN || rolId === ROLES.PROFESIONAL;
export const isPacienteRole = (rolId) => rolId === ROLES.PACIENTE;
```

### 1.2 Crear `src/services/diagnosticoService.js`

```javascript
import { apiJson } from "./api";

export const diagnosticoService = {
    // Crear diagnóstico PRESUNTIVO
    createPresuntivo: (data) => apiJson("/api/Diagnostico", { 
        method: "POST", 
        body: data 
    }),
    
    // Confirmar diagnóstico con evidencia
    confirmar: (data) => apiJson("/api/Diagnostico/confirmar", { 
        method: "PUT", 
        body: data 
    }),
    
    // Obtener diagnósticos del paciente
    getByPaciente: (pacienteId) => apiJson(`/api/Diagnostico/paciente/${pacienteId}`),
    
    // Obtener último diagnóstico del paciente
    getUltimo: (pacienteId) => apiJson(`/api/Diagnostico/paciente/${pacienteId}/ultimo`),
};
```

### 1.3 Actualizar `src/services/planesService.js`

```javascript
import { apiJson } from "./api";

export const planesService = {
    // Crear plan (actualizado con nuevos campos)
    create: (data) => apiJson("/api/PlanesTratamiento", { 
        method: "POST", 
        body: data 
    }),
    
    // Actualizar plan
    update: (id, data) => apiJson(`/api/PlanesTratamiento/${id}`, { 
        method: "PUT", 
        body: data 
    }),
    
    // Cerrar plan
    cerrar: (id) => apiJson(`/api/PlanesTratamiento/${id}/cerrar`, { 
        method: "PUT" 
    }),
    
    // Planes que requieren reevaluación
    getReevaluacion: () => apiJson("/api/PlanesTratamiento/reevaluacion"),
    
    // Planes por fisioterapeuta
    getByFisioterapeuta: (fisioId) => apiJson(`/api/PlanesTratamiento/fisioterapeuta/${fisioId}`),
    
    // Planes por paciente
    getByPaciente: (pacienteId) => apiJson(`/api/PlanesTratamiento/paciente/${pacienteId}`),
    
    // Obtener plan por ID
    getById: (id) => apiJson(`/api/PlanesTratamiento/${id}`),
};
```

### 1.4 Actualizar `src/services/sesionesService.js`

```javascript
import { apiJson } from "./api";

export const sesionesService = {
    // ... métodos existentes ...
    
    // Finalizar sesión con códigos (NUEVO)
    finalizeWithCodes: (id, data) => apiJson(`/api/Sesiones/${id}/finalizar`, {
        method: "PUT",
        body: {
            notasSesion: data.notasSesion,
            progresoRealizado: data.progresoRealizado,
            recomendaciones: data.recomendaciones,
            realizada: data.realizada,
            recursosUtilizados: data.recursosUtilizados,
            codigoCie10: data.codigoCie10,       // NUEVO
            codigoProcedimiento: data.codigoProcedimiento  // NUEVO
        }
    }),
    
    // Recursos de una sesión
    getRecursos: (sesionId) => apiJson(`/api/Sesiones/${sesionId}/recursos`),
    
    // Agregar recurso a sesión
    addRecurso: (sesionId, data) => apiJson(`/api/Sesiones/${sesionId}/recursos`, {
        method: "POST",
        body: data
    }),
};
```

---

## 📋 Fase 2: Flujo de Planes de Tratamiento

### 2.1 Actualizar `src/pages/planes/PlanesPage.jsx`

**Cambios necesarios**:
1. Agregar selector de fisioterapeuta responsable
2. Agregar checkboxes para "Caso Complejo" y "Tratamiento Multidisciplinario"
3. Usar el nuevo `planesService.create()` con los campos adicionales

**Nueva estructura del formulario**:

```jsx
{/* Sección: Información del Fisioterapeuta Responsable */}
<section className="bg-white rounded-2xl shadow-sm border border-slate-200">
    <h3 className="font-semibold text-slate-800 p-4 border-b">
        Fisioterapeuta Responsable
    </h3>
    <div className="p-4">
        <select 
            name="fisioterapeutaResponsableId"
            value={formData.fisioterapeutaResponsableId}
            onChange={handleFormChange}
            className="w-full p-2 border rounded-lg"
        >
            <option value="">Seleccione responsable...</option>
            {fisioterapeutas.map(f => (
                <option key={f.id} value={f.id}>{f.nombre}</option>
            ))}
        </select>
    </div>
</section>

{/* Sección: Características del Plan */}
<section className="bg-white rounded-2xl shadow-sm border border-slate-200">
    <h3 className="font-semibold text-slate-800 p-4 border-b">
        Características del Tratamiento
    </h3>
    <div className="p-4 space-y-3">
        <label className="flex items-center gap-3 p-3 bg-amber-50 border border-amber-100 rounded-lg cursor-pointer">
            <input 
                type="checkbox" 
                name="esCasoComplejo"
                checked={formData.esCasoComplejo}
                onChange={(e) => setFormData({...formData, esCasoComplejo: e.target.checked})}
                className="w-5 h-5 rounded text-amber-600"
            />
            <div>
                <span className="font-medium text-amber-800">Caso Complejo</span>
                <p className="text-xs text-amber-600">Requiere atención especial o múltiples especialistas</p>
            </div>
        </label>
        
        <label className="flex items-center gap-3 p-3 bg-purple-50 border border-purple-100 rounded-lg cursor-pointer">
            <input 
                type="checkbox" 
                name="esMultidisciplinario"
                checked={formData.esMultidisciplinario}
                onChange={(e) => setFormData({...formData, esMultidisciplinario: e.target.checked})}
                className="w-5 h-5 rounded text-purple-600"
            />
            <div>
                <span className="font-medium text-purple-800">Tratamiento Multidisciplinario</span>
                <p className="text-xs text-purple-600">Involucra múltiples especialidades o tipos de terapia</p>
            </div>
        </label>
    </div>
</section>
```

### 2.2 Crear `src/pages/planes/PlanesListaPage.jsx` (Lista de Planes)

Ya existe en el proyecto. Verificar que muestre:
- Indicador visual de "Caso Complejo" (badge amarillo)
- Indicador de "Multidisciplinario" (badge morado)
- Nombre del fisioterapeuta responsable

---

## 🏥 Fase 3: Módulo de Diagnósticos

### 3.1 Crear `src/services/catalogosService.js` (CIE-10)

```javascript
import { apiJson } from "./api";

export const catalogosService = {
    // Obtener códigos CIE-10
    getCIE10: () => apiJson("/api/catalogos/cie10"),
    
    // Obtener códigos de procedimientos
    getProcedimientos: () => apiJson("/api/catalogos/procedimientos"),
    
    // Obtener tipos de terapia
    getTiposTerapia: () => apiJson("/api/TiposTerapia"),
    
    // Obtener especialidades
    getEspecialidades: () => apiJson("/api/Especialidades"),
};
```

### 3.2 Crear `src/pages/diagnostico/DiagnosticoFormPage.jsx` (Nueva Página)

**Propósito**: Registrar diagnóstico presuntivo y confirmar con evidencia

```jsx
// Estructura del componente
export default function DiagnosticoFormPage() {
    const { pacienteId } = useParams();
    
    // Estados
    const [paciente, setPaciente] = useState(null);
    const [diagnostico, setDiagnostico] = useState({
        pacienteId: parseInt(pacienteId),
        tipoDiagnostico: "PRESUNTIVO",  // o "CONFIRMADO"
        descripcion: "",
        codigoCie10: "",
        evidenciaConfirmacion: "",
        fechaConfirmacion: null,
        estado: "ACTIVO"  // o "DESCARTADO"
    });
    
    // Métodos
    const handleSubmitPresuntivo = async () => {
        await diagnosticoService.createPresuntivo(diagnostico);
    };
    
    const handleConfirmar = async () => {
        await diagnosticoService.confirmar({
            diagnosticoId: id,
            evidenciaConfirmacion: diagnostico.evidenciaConfirmacion,
            codigoCie10: diagnostico.codigoCie10
        });
    };
    
    // Render...
}
```

### 3.3 Crear `src/components/diagnostico/DiagnosticoBadge.jsx`

```jsx
export default function DiagnosticoBadge({ estado, tipo }) {
    const styles = {
        PRESUNTIVO: "bg-yellow-100 text-yellow-800",
        CONFIRMADO: "bg-green-100 text-green-800",
        DESCARTADO: "bg-red-100 text-red-800",
    };
    
    return (
        <span className={`px-2 py-1 rounded-full text-xs font-medium ${styles[tipo]}`}>
            {tipo}
        </span>
    );
}
```

### 3.4 Actualizar `src/pages/pacientes/HistorialPage.jsx`

Agregar sección de diagnósticos:

```jsx
{/* Diagnósticos del Paciente */}
<section className="bg-white rounded-2xl shadow-sm border border-slate-200">
    <div className="p-4 border-b">
        <h2 className="font-semibold text-slate-800">Diagnósticos</h2>
    </div>
    <div className="p-4">
        {diagnosticos?.map(d => (
            <div key={d.id} className="p-3 bg-slate-50 rounded-lg mb-2">
                <div className="flex justify-between items-start">
                    <div>
                        <p className="font-medium">{d.descripcion}</p>
                        <p className="text-sm text-slate-500">CIE-10: {d.codigoCie10 || "Sin código"}</p>
                    </div>
                    <DiagnosticoBadge estado={d.estado} tipo={d.tipoDiagnostico} />
                </div>
            </div>
        ))}
    </div>
</section>
```

---

## 🩺 Fase 4: Flujo de Sesiones

### 4.1 Actualizar `src/components/sesiones/FinalizarSesionModal.jsx`

**Agregar campos de códigos**:

```jsx
{/* Sección: Códigos de Facturación */}
<div className="border border-slate-200 rounded-xl p-4">
    <h3 className="font-semibold text-slate-700 mb-3">
        Códigos de Registro
    </h3>
    
    <div className="grid grid-cols-2 gap-4">
        {/* Código CIE-10 */}
        <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">
                Código CIE-10 <span className="text-red-500">*</span>
            </label>
            <select
                value={codigoCie10}
                onChange={(e) => setCodigoCie10(e.target.value)}
                className="w-full p-2 border rounded-lg"
                required
            >
                <option value="">Seleccione...</option>
                {catalogoCIE10.map(cod => (
                    <option key={cod.codigo} value={cod.codigo}>
                        {cod.codigo} - {cod.descripcion}
                    </option>
                ))}
            </select>
        </div>
        
        {/* Código de Procedimiento */}
        <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">
                Código de Procedimiento
            </label>
            <select
                value={codigoProcedimiento}
                onChange={(e) => setCodigoProcedimiento(e.target.value)}
                className="w-full p-2 border rounded-lg"
            >
                <option value="">Seleccione...</option>
                {catalogoProcedimientos.map(cod => (
                    <option key={cod.codigo} value={cod.codigo}>
                        {cod.codigo} - {cod.nombre}
                    </option>
                ))}
            </select>
        </div>
    </div>
</div>
```

### 4.2 Actualizar `src/pages/sesiones/RegistrarSesionPage.jsx`

- Agregar validación de recursos (ya existe parcialmente)
- Integrar con nuevo endpoint de sesión
- Agregar selector de plan obligatorio antes de crear sesión

---

## 👤 Fase 5: Portal del Paciente

### 5.1 Actualizar `src/pages/paciente/PacienteDashboardPage.jsx`

Agregar sección de diagnóstico actual:

```jsx
{/* Diagnóstico Actual */}
<section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
    <div className="flex items-center justify-between mb-4">
        <h2 className="text-xl font-bold text-slate-800 flex items-center gap-2">
            <Activity className="w-5 h-5 text-indigo-600" />
            Mi Diagnóstico
        </h2>
    </div>
    
    {diagnosticoActual ? (
        <div className="p-4 bg-indigo-50 rounded-xl border border-indigo-100">
            <div className="flex items-start gap-3">
                <DiagnosticoBadge estado={diagnosticoActual.estado} />
                <div>
                    <p className="font-medium text-indigo-900">
                        {diagnosticoActual.descripcion}
                    </p>
                    <p className="text-sm text-indigo-700">
                        Código CIE-10: {diagnosticoActual.codigoCie10 || "Por asignar"}
                    </p>
                </div>
            </div>
        </div>
    ) : (
        <p className="text-slate-500">Aún no hay diagnóstico registrado.</p>
    )}
</section>
```

### 5.2 Actualizar `src/pages/paciente/MisTratamientosPage.jsx`

Mostrar información del diagnóstico en cada plan:

```jsx
{/* En el componente ProgressPlan */}
<div className="flex items-center gap-2 mt-2">
    {plan.diagnostico && (
        <span className="text-xs bg-indigo-100 text-indigo-700 px-2 py-1 rounded">
            📋 {plan.diagnostico}
        </span>
    )}
    {plan.esCasoComplejo && (
        <span className="text-xs bg-amber-100 text-amber-700 px-2 py-1 rounded">
            ⚠️ Caso Complejo
        </span>
    )}
</div>
```

### 5.3 Actualizar `src/pages/paciente/MisSesionesPage.jsx`

Mostrar códigos CIE-10 en cada sesión:

```jsx
{/* En SesionCard */}
<div className="flex gap-2 mt-2">
    {sesion.codigoCie10 && (
        <span className="text-xs bg-slate-100 text-slate-600 px-2 py-1 rounded">
            CIE-10: {sesion.codigoCie10}
        </span>
    )}
    {sesion.codigoProcedimiento && (
        <span className="text-xs bg-blue-100 text-blue-700 px-2 py-1 rounded">
            Proc: {sesion.codigoProcedimiento}
        </span>
    )}
</div>
```

---

## 👩‍💼 Fase 6: Admin y Recepcionista

### 6.1 Actualizar `src/pages/citas/CitasPage.jsx`

- Agregar filtro por fisioterapeuta
- Mostrar estado del plan de tratamiento del paciente
- Agregar botón "Crear Plan" desde la cita

### 6.2 Crear `src/pages/diagnostico/ListaDiagnosticosPage.jsx`

**Propósito**: Lista de diagnósticos para admin/recepcionista

```jsx
export default function ListaDiagnosticosPage() {
    const [diagnosticos, setDiagnosticos] = useState([]);
    const [filtro, setFiltro] = useState("todos"); // todos, pendientes, confirmados
    
    // Cargar diagnósticos
    useEffect(() => {
        cargarDiagnosticos();
    }, [filtro]);
    
    return (
        <div>
            {/* Filtros */}
            <div className="flex gap-2 mb-4">
                <button onClick={() => setFiltro("todos")}>Todos</button>
                <button onClick={() => setFiltro("PRESUNTIVO")}>Presuntivos</button>
                <button onClick={() => setFiltro("CONFIRMADO")}>Confirmados</button>
            </div>
            
            {/* Tabla de diagnósticos */}
            <table>
                <thead>
                    <tr>
                        <th>Paciente</th>
                        <th>Tipo</th>
                        <th>Descripción</th>
                        <th>CIE-10</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    {diagnosticos.map(d => (
                        <tr key={d.id}>
                            <td>{d.paciente?.nombre}</td>
                            <td><DiagnosticoBadge tipo={d.tipoDiagnostico} /></td>
                            <td>{d.descripcion}</td>
                            <td>{d.codigoCie10 || "—"}</td>
                            <td>{d.estado}</td>
                            <td>
                                <button>Ver Detalle</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}
```

### 6.3 Actualizar Sidebar para nuevos endpoints

```jsx
// En src/components/Sidebar.jsx
const NAV_ITEMS = [
    // ... existentes ...
    
    // Nuevo: Diagnósticos
    { 
        to: '/app/diagnosticos', 
        icon: Activity, 
        label: 'Diagnósticos', 
        roles: [ROLES.ADMIN, ROLES.PROFESIONAL] 
    },
];
```

---

## 📊 Resumen de Rutas Nuevas

| Ruta | Componente | Roles |
|---|---|---|
| `/app/diagnosticos` | ListaDiagnosticosPage | Admin, Profesional |
| `/app/diagnosticos/nuevo/:pacienteId` | DiagnosticoFormPage | Admin, Profesional |
| `/app/diagnosticos/editar/:id` | DiagnosticoFormPage | Admin, Profesional |
| `/app/planes/reevaluacion` | PlanesListaPage (filtrado) | Admin, Profesional |

---

## 🔄 Orden de Implementación Recomendado

1. **Semana 1**: Fase 1 (Roles y Servicios)
2. **Semana 2**: Fase 2 (Planes de Tratamiento)
3. **Semana 3**: Fase 3 (Diagnósticos)
4. **Semana 4**: Fase 4 (Sesiones)
5. **Semana 5**: Fase 5 (Portal Paciente)
6. **Semana 6**: Fase 6 (Admin/Recepcionista)

---

## ⚠️ Notas Importantes

1. **Compatibilidad**: Mantener ambos endpoints (viejo y nuevo) funcionando hasta que el frontend esté completamente migrado.

2. **Validaciones**: El backend ahora valida que:
   - Solo un diagnóstico PRESUNTIVO por paciente a la vez
   - Solo se puede confirmar si hay evidencia
   - La sesión requiere sala asignada

3. **Logs de Auditoría**: El frontend debe mostrar información de auditoría cuando esté disponible (fechaCreacion, usuarioCreacion, etc.)

---

*Documento creado: 2026-03-02*
*Basado en la implementación del backend con controladores: PlanesTratamientoController, DiagnosticoController, SesionesController*
