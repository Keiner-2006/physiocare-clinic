# Plan de Implementación: Sistema de Citas con Tipos (Diagnóstico y Sesión)

## 📋 Resumen del Flujo

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                         FLUJO HÍBRIDO IMPLEMENTADO                           │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────┐    ┌─────────────────────────┐    ┌──────────────────┐  │
│  │  RECEPCIONISTA│    │  LISTA DE ESPERA        │    │  FISIOTERAPEUTA  │  │
│  └──────┬───────┘    └───────────┬─────────────┘    └────────┬─────────┘  │
│         │                          │                          │             │
│         │ 1. Registra paciente     │                          │             │
│         │─────────────────────────>│                          │             │
│         │                          │                          │             │
│         │                          │              2. Ver lista de espera   │
│         │                          │<─────────────────────────              │
│         │                          │                          │             │
│         │                          │    3. Tomar paciente    │             │
│         │                          │<─────────────────────────              │
│         │                          │                          │             │
│         │                          │    4. Agendar cita de   │             │
│         │                          │       DIAGNÓSTICO       │             │
│         │                          │─────────────────────────>             │
│         │                          │                          │             │
│         │                          │         Estado:        │             │
│         │                          │    "Diagnosticado"      │             │
│         │                          │<─────────────────────────              │
│         │                          │                          │             │
│         │              5. Ver paciente diagnosticado         │             │
│         │<───────────────────────────────────────────────────              │
│         │                                                         │         │
│         │ 6. Programar SESIONES de tratamiento                  │         │
│         │──────────────────────────────────────────────────────>          │
│         │                                                         │         │
└─────────┴─────────────────────────────────────────────────────────┴─────────┘
```

---

## 🗃️ ESTRUCTURA DE DATOS

### Tabla: TIPOS_CITA (Catálogo)
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | INT | Identificador |
| nombre | NVARCHAR(50) | "Diagnóstico" / "Sesión" |
| descripcion | NVARCHAR(200) | Descripción del tipo |
| duracion_minutos | INT | Duración estándar (ej: 60 para diagnóstico, 45 para sesión) |
| color_hex | NVARCHAR(7) | Color para el calendario (#FF9800 para diagnóstico, #4CAF50 para sesión) |
| requiere_diagnostico | BIT | 1 = Solo pacientes ya diagnosticados pueden agendar |
| es_activo | BIT | Si está disponible para nuevas citas |

### Modificación: Tabla CITAS
| Campo | Tipo | Descripción | Nullable |
|-------|------|-------------|----------|
| ... | ... | ... | ... |
| tipo_cita_id | INT (FK → TIPOS_CITA) | **NUEVO** - Tipo de cita | NO |
| fecha_hora_diagnostico | DATETIME | **NUEVO** - Cuándo fue diagnosticado | SI |
| estado_diagnostico | NVARCHAR(20) | **NUEVO** - "Pendiente" / "EnEspera" / "Diagnosticado" | SI |

### Tabla: LISTA_ESPERA_DIAGNOSTICO
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | BIGINT (PK) | Identificador |
| paciente_id | BIGINT (FK → PACIENTES) | Paciente en espera |
| fecha_registro | DATETIME | Cuándo entró a la lista |
| prioridad | INT | 1=Normal, 2=Urgente |
| notas | NVARCHAR(500) | Observaciones del recepcionista |
| estado | NVARCHAR(20) | "Pendiente" / "Asignado" / "Cancelado" |
| fisioterapeuta_asignado_id | BIGINT (FK → TERAPEUTAS) |Quién lo tomó |
| fecha_asignacion | DATETIME | Cuándo fue asignado |

---

## 📡 ENDPOINTS DEL BACKEND (API)

### Lista de Espera
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/lista-espera-diagnostico` | Obtener todos los pacientes en espera |
| GET | `/api/lista-espera-diagnostico/{id}` | Obtener un paciente específico |
| POST | `/api/lista-espera-diagnostico` | Recepcionista: agregar paciente a lista |
| PUT | `/api/lista-espera-diagnostico/{id}/asignar` | Fisioterapeuta: tomar paciente de la lista |
| DELETE | `/api/lista-espera-diagnostico/{id}` | Cancelar/remover de la lista |

### Tipos de Cita
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/tipos-cita` | Obtener todos los tipos de cita |
| GET | `/api/tipos-cita/{id}` | Obtener tipo específico |
| POST | `/api/tipos-cita` | Crear tipo (Admin) |
| PUT | `/api/tipos-cita/{id}` | Actualizar tipo (Admin) |
| DELETE | `/api/tipos-cita/{id}` | Desactivar tipo (Admin) |

### Citas (modificadas)
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/citas?tipo={tipo}` | Obtener citas filtradas por tipo |
| GET | `/api/citas/disponibles?terapeuta={id}&tipo={tipo}` | Ver horarios disponibles para tipo específico |
| POST | `/api/citas` | Crear cita (con tipo_cita_id) |
| PUT | `/api/citas/{id}` | Actualizar cita |

### Pacientes (nuevos endpoints)
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/pacientes/sin-diagnostico` | Pacientes que aún no han sido diagnosticados |
| GET | `/api/pacientes/{id}/puede-agendar-sesion` | Verificar si paciente tiene diagnóstico |

---

## 🎨 VARIABLES Y NOMENCLATURA (Frontend)

### Constantes (src/lib/tiposCita.js)
```javascript
export const TIPOS_CITA = {
  DIAGNOSTICO: 1,
  SESION: 2,
};

export const ESTADOS_DIAGNOSTICO = {
  PENDIENTE: "Pendiente",
  EN_ESPERA: "EnEspera",
  DIAGNOSTICADO: "Diagnosticado",
};

export const ESTADOS_LISTA_ESPERA = {
  PENDIENTE: "Pendiente",
  ASIGNADO: "Asignado",
  CANCELADO: "Cancelado",
};

// Nombres para mostrar
export const NOMBRES_TIPOS_CITA = {
  1: "Diagnóstico",
  2: "Sesión",
};

// Colores para calendario
export const COLORES_TIPOS_CITA = {
  1: "#FF9800",  // Naranja para diagnóstico
  2: "#4CAF50",  // Verde para sesión
};
```

### Servicio (src/services/listaEsperaService.js)
```javascript
import { apiJson } from "./api";

export const listaEsperaService = {
  getAll: () => apiJson("/api/lista-espera-diagnostico"),
  
  getById: (id) => apiJson(`/api/lista-espera-diagnostico/${id}`),
  
  agregarPaciente: (data) => apiJson("/api/lista-espera-diagnostico", {
    method: "POST",
    body: data
  }),
  
  asignarFisioterapeuta: (id, fisioterapeutaId) => 
    apiJson(`/api/lista-espera-diagnostico/${id}/asignar`, {
      method: "PUT",
      body: { fisioterapeuta_id: fisioterapeutaId }
    }),
    
  remover: (id) => apiJson(`/api/lista-espera-diagnostico/${id}`, {
    method: "DELETE"
  }),
};
```

### Servicio (src/services/tiposCitaService.js)
```javascript
import { apiJson } from "./api";

export const tiposCitaService = {
  getAll: () => apiJson("/api/tipos-cita"),
  getById: (id) => apiJson(`/api/tipos-cita/${id}`),
  create: (data) => apiJson("/api/tipos-cita", { method: "POST", body: data }),
  update: (id, data) => apiJson(`/api/tipos-cita/${id}`, { method: "PUT", body: data }),
  delete: (id) => apiJson(`/api/tipos-cita/${id}`, { method: "DELETE" }),
};
```

---

## 📦 MÓDULOS DE IMPLEMENTACIÓN

### MÓDULO 1: Catálogo de Tipos de Cita (Frontend)
**Archivos a crear:**
- `src/services/tiposCitaService.js`
- `src/lib/tiposCita.js`
- `src/pages/administracion/TiposCitaPage.jsx` (Admin puede gestionar tipos)

**Archivos a modificar:**
- `src/pages/citas/CitasPage.jsx` - Agregar selector de tipo de cita
- `src/App.jsx` - Agregar rutas para TiposCita

**Backend asociado:**
- Tabla TIPOS_CITA
- Endpoints CRUD de `/api/tipos-cita`

---

### MÓDULO 2: Lista de Espera para Diagnóstico
**Archivos a crear:**
- `src/services/listaEsperaService.js`
- `src/pages/diagnostico/ListaEsperaDiagnosticoPage.jsx`
- `src/components/diagnostico/ListaEsperaCard.jsx`
- `src/components/diagnostico/AgregarAListaEsperaModal.jsx`

**Archivos a modificar:**
- `src/App.jsx` - Agregar ruta `/app/diagnostico/lista-espera`
- `src/components/Sidebar.jsx` - Agregar item al menú para fisios

**Backend asociado:**
- Tabla LISTA_ESPERA_DIAGNOSTICO
- Endpoints de `/api/lista-espera-diagnostico`

---

### MÓDULO 3: Integración en Formulario de Citas
**Archivos a modificar:**
- `src/pages/citas/CitasPage.jsx` - Selector de tipo de cita
- `src/components/citas/CitaForm.jsx` - Agregar campo tipo_cita_id
- `src/pages/agenda/MiAgendaPage.jsx` - Mostrar colores por tipo
- `src/pages/agenda/AgendaAdminPage.jsx` - Mostrar colores por tipo

**Backend asociado:**
- Endpoint GET `/api/citas?tipo={tipo}`
- Endpoint GET `/api/citas/disponibles?terapeuta={id}&tipo={tipo}`

---

### MÓDULO 4: Flujo de Diagnóstico Completo
**Archivos a modificar:**
- `src/pages/pacientes/DiagnosticarPage.jsx` - Actualizar para cambiar estado del paciente
- `src/pages/pacientes/PacientesListPage.jsx` - Indicador visual de pacientes sin diagnóstico

**Backend asociado:**
- Endpoint PUT `/api/pacientes/{id}/marcar-diagnosticado`
- Endpoint GET `/api/pacientes/sin-diagnostico`

---

### MÓDULO 5: Validaciones y Permissions
**Archivos a modificar:**
- `src/lib/roles.js` - Agregar funciones de verificación
- `src/components/RoleGuard.jsx` - Controlar acceso a módulos

**Lógica de permisos:**
- Recepcionista: Puede agregar a lista de espera
- Fisioterapeuta: Puede ver lista de espera y agendar diagnóstico
- Paciente: Solo puede agendar SESIÓN (no diagnóstico)

---

## 🔄 ORDEN DE IMPLEMENTACIÓN SUGERIDO (Paralelismo)

### Para el Agente #1 (Módulos 1 y 2):
1. Crear `src/lib/tiposCita.js`
2. Crear `src/services/tiposCitaService.js`
3. Crear `src/services/listaEsperaService.js`
4. Crear `src/pages/diagnostico/AgregarAListaEsperaModal.jsx`
5. Crear `src/pages/diagnostico/ListaEsperaDiagnosticoPage.jsx`
6. Modificar Sidebar para agregar menú de diagnóstico
7. Agregar rutas en App.jsx

### Para el Agente #2 (Módulos 3, 4 y 5):
1. Modificar `src/pages/citas/CitasPage.jsx` para incluir selector de tipo
2. Modificar páginas de agenda para mostrar colores diferenciados
3. Modificar `src/pages/pacientes/DiagnosticarPage.jsx`
4. Actualizar `src/lib/roles.js` con funciones de verificación
5. Agregar validaciones en formulario de citas

### Dependencias entre módulos:
- **Módulo 1** debe estar completo antes de que **Módulo 3** funcione
- **Módulo 2** puede desarrollarse en paralelo con **Módulo 1**
- **Módulo 4** depende de que **Módulo 2** esté funcional
- **Módulo 5** puede implementarse al final como capa de seguridad

---

## ✅ CHECKLIST DE IMPLEMENTACIÓN

### Backend (SQL Server)
- [ ] Crear tabla TIPOS_CITA
- [ ] Agregar columna tipo_cita_id a CITAS
- [ ] Crear tabla LISTA_ESPERA_DIAGNOSTICO
- [ ] Crear stored procedures/endpoints para CRUD
- [ ] Insertar datos iniciales (Diagnóstico, Sesión)

### Frontend
- [ ] Módulo 1: Catálogo de Tipos de Cita
- [ ] Módulo 2: Lista de Espera para Diagnóstico
- [ ] Módulo 3: Integración en Formulario de Citas
- [ ] Módulo 4: Flujo de Diagnóstico Completo
- [ ] Módulo 5: Validaciones y Permisos

---

## 📌 NOTAS IMPORTANTES

1. **Pacientes existentes**: Los pacientes que ya tienen diagnóstico deben poder agendar sesiones directamente.

2. **Validación crítica**: No permitir agendar "Sesión" si el paciente no tiene diagnóstico registrado.

3. **Colores en calendario**: Usar colores distintos para diagnóstico (naranja) vs sesión (verde) para fácil identificación.

4. **Notificaciones** (futuro): Considerar notificar al fisioterapeuta cuando hay nuevos pacientes en lista de espera.
