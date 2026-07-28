# 🏗️ FisioTrack Frontend Restructure Plan (v2)

> **Actualizado** tras revisión de [`contexto_api.md`](../contexto_api.md) — La API migró a arquitectura **Hexagonal** con cambios importantes en endpoints y roles.

---

## 📋 Cambios Críticos en la API (v2)

| Antes | Ahora | Impacto |
|---|---|---|
| `/api/Terapeutas` | `/api/fisioterapeutas` | Renombrar en todos los servicios |
| `/api/Especialidads` | `/api/especialidades` | Renombrar en TerapeutaNuevo |
| `/api/Horario_Disponibilidad` | `/api/disponibilidad/fisioterapeuta/{id}` | Cambio de estructura |
| `/api/Terapeutas/{id}/citas-agendadas` | `/api/citas` (filtrar por fisio) | Cambio de endpoint |
| `terapeutaId` en CitaDto | `fisioterapeutaId` en CitaDto | Renombrar campo |
| `rolId: 2 = Terapeuta` | `rolId: 2 = Profesional (Fisioterapeuta)` | Mismo número, nombre correcto |
| No existía rol 3 | `rolId: 3 = Paciente` | Nuevo rol con portal propio |
| Base URL: `7277` | Base URL: `7277` (confirmado) | `.env` ya correcto |

### Nuevos Endpoints Importantes:
- `GET /api/pacientes/{id}/citas` — Citas de un paciente específico
- `GET /api/pacientes/{id}/planes` — Planes de un paciente
- `GET /api/pacientes/{id}/documentos` — Documentos de un paciente
- `POST /api/planestratamiento` — Crear plan de tratamiento
- `GET /api/planestratamiento/paciente/{id}` — Planes por paciente
- `POST /api/sesiones` — Registrar sesión
- `GET /api/sesiones/plan/{id}` — Sesiones por plan
- `GET /api/alergias` — Catálogo de alergias
- `GET /api/recursos` — Inventario de clínica

---

## 🎯 Sistema de Roles (Corregido)

```
rolId: 1 = Administrador  → Acceso TOTAL (gestión + fisioterapia)
rolId: 2 = Profesional    → Fisioterapeuta (su agenda, sus pacientes, citas)
rolId: 3 = Paciente       → Portal propio (ver sus citas, planes, documentos)
```

**Regla clave**: Admin (1) tiene TODO lo que tiene Terapeuta (2) + gestión administrativa.

### Matriz de Acceso por Rol

| Módulo | Admin (1) | Fisio (2) | Paciente (3) |
|---|---|---|---|
| Dashboard | ✅ | ✅ | ✅ (portal) |
| Pacientes - listar | ✅ | ✅ | ❌ |
| Pacientes - crear/editar | ✅ | ✅ | ❌ |
| Historial Clínico | ✅ | ✅ | ✅ (solo el propio) |
| Fisioterapeutas - listar | ✅ | ❌ | ❌ |
| Fisioterapeutas - crear | ✅ | ❌ | ❌ |
| Agenda (gestión global) | ✅ | ❌ | ❌ |
| Mi Agenda (propia) | ✅ | ✅ | ❌ |
| Citas - crear/gestionar | ✅ | ✅ | ❌ |
| Mis Citas (portal) | ❌ | ❌ | ✅ |
| Planes de Tratamiento | ✅ | ✅ | ✅ (solo ver) |
| Subir Documentos | ✅ | ✅ | ❌ |
| Reportes | ✅ | ❌ | ❌ |

---

## 📂 Nueva Estructura de Carpetas

```
src/
├── main.jsx                          # Entry point (limpio, sin imports innecesarios)
├── App.jsx                           # Solo configuración del router
├── index.css                         # Estilos globales + Tailwind
│
├── context/
│   └── AuthContext.jsx               # Estado auth: user, rolId, personaId, login, logout
│
├── hooks/
│   └── useAuth.js                    # Shortcut: useContext(AuthContext)
│
├── lib/
│   ├── roles.js                      # Constantes: ROLES.ADMIN=1, ROLES.FISIO=2, ROLES.PACIENTE=3
│   └── signalr.js                    # Factory de conexión SignalR (usa env var)
│
├── services/                         # Capa de servicios API (por dominio)
│   ├── api.js                        # Base fetch (actual apiFetch.js mejorado)
│   ├── authService.js                # POST /api/usuarios/login
│   ├── pacientesService.js           # CRUD /api/pacientes + sub-recursos
│   ├── fisioterapeutasService.js     # GET /api/fisioterapeutas, /api/especialidades
│   ├── citasService.js               # GET/POST /api/citas
│   ├── disponibilidadService.js      # GET /api/disponibilidad/fisioterapeuta/{id}
│   ├── planesService.js              # /api/planestratamiento + /api/sesiones
│   ├── documentosService.js          # /api/documentos/paciente/{id}
│   └── catalogosService.js           # /api/alergias, /api/recursos, catálogos
│
├── layouts/
│   ├── AppLayout.jsx                 # Sidebar + Header + <Outlet/> (para roles 1 y 2)
│   └── AuthLayout.jsx                # Layout limpio para /login
│
├── components/                       # Componentes reutilizables (NO páginas)
│   ├── Sidebar.jsx                   # Navegación lateral (filtra items por rol)
│   ├── Header.jsx                    # Barra superior con búsqueda, alertas, perfil
│   ├── RoleGuard.jsx                 # Protección por rol (redirige si no tiene acceso)
│   ├── PrivateRoute.jsx              # Verifica token JWT válido
│   └── ui/
│       ├── SearchInput.jsx           # Input de búsqueda reutilizable
│       ├── Modal.jsx                 # Modal genérico
│       ├── AlertBanner.jsx           # Notificaciones/alertas (SignalR)
│       ├── StatCard.jsx              # Tarjeta de estadística para dashboard
│       ├── DataTable.jsx             # Tabla de datos reutilizable
│       ├── LoadingSpinner.jsx        # Estado de carga
│       ├── EmptyState.jsx            # Estado vacío
│       └── Badge.jsx                 # Badge de estado (cita confirmada, pendiente, etc.)
│
├── pages/                            # Páginas completas (una por ruta)
│   ├── auth/
│   │   └── LoginPage.jsx             # /login
│   ├── dashboard/
│   │   └── DashboardPage.jsx         # /dashboard (diferente por rol)
│   ├── pacientes/
│   │   ├── PacientesListPage.jsx     # /pacientes
│   │   ├── PacienteCreatePage.jsx    # /pacientes/nuevo
│   │   └── HistorialPage.jsx         # /pacientes/historial/:id
│   ├── fisioterapeutas/
│   │   ├── FisioterapeutasListPage.jsx  # /fisioterapeutas (admin)
│   │   └── FisioterapeutaCreatePage.jsx # /fisioterapeutas/nuevo (admin)
│   ├── agenda/
│   │   ├── AgendaAdminPage.jsx       # /agenda (admin: gestión global)
│   │   └── MiAgendaPage.jsx          # /mi-agenda (fisio: su propia agenda)
│   ├── citas/
│   │   └── CitasPage.jsx             # /citas
│   ├── planes/
│   │   └── PlanesPage.jsx            # /planes
│   ├── reportes/
│   │   └── ReportesPage.jsx          # /reportes (admin)
│   └── upload/
│       └── UploadFilePage.jsx        # /upload
│
├── pdf/
│   └── HistorialClinicoPDF.jsx       # Plantilla PDF (sin cambios)
│
└── assets/
    └── react.svg
```

---

## 🔄 Flujo de Arquitectura

```mermaid
graph TD
    A[main.jsx] --> B[AuthProvider]
    B --> C[App.jsx RouterProvider]
    C --> D{Ruta}

    D -->|/login| E[AuthLayout]
    E --> F[LoginPage]
    F -->|POST /api/usuarios/login| G[authService.login]
    G -->|token + rolId + personaId| H[AuthContext.login]
    H --> I[Redirige a /dashboard]

    D -->|/*| J[PrivateRoute - valida JWT]
    J -->|token invalido| F
    J -->|token valido| K[AppLayout]
    K --> L[Sidebar filtrado por rol]
    K --> M[Header con perfil]
    K --> N[Outlet - pagina activa]

    N --> O[RoleGuard - verifica rol]
    O -->|sin permiso| P[Redirect /dashboard]
    O -->|con permiso| Q[Page Component]

    Q --> R[services/* - llamadas API]
    Q --> S[components/ui/* - UI atomica]
    Q --> T[useAuth - info del usuario]
```

---

## 🔐 AuthContext — Diseño

```javascript
// context/AuthContext.jsx
const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    // Inicializar desde localStorage si hay sesión activa
    const token = localStorage.getItem('token');
    const rolId = parseInt(localStorage.getItem('rol'), 10);
    const personaId = parseInt(localStorage.getItem('personaId'), 10);
    return token ? { token, rolId, personaId } : null;
  });

  const login = async (credentials) => {
    const data = await authService.login(credentials);
    const userData = { token: data.token, rolId: data.rolId, personaId: data.personaId };
    localStorage.setItem('token', data.token);
    localStorage.setItem('rol', data.rolId);
    localStorage.setItem('personaId', data.personaId);
    setUser(userData);
  };

  const logout = () => {
    localStorage.clear();
    setUser(null);
  };

  const value = {
    user,
    isAuthenticated: !!user,
    isAdmin: user?.rolId === ROLES.ADMIN,
    isFisio: user?.rolId === ROLES.FISIO || user?.rolId === ROLES.ADMIN, // Admin ES también fisio
    isPaciente: user?.rolId === ROLES.PACIENTE,
    login,
    logout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
```

---

## 🧭 Sidebar — Navegación por Rol

```javascript
// components/Sidebar.jsx
const NAV_ITEMS = [
  { to: '/dashboard',         icon: Home,      label: 'Principal',       roles: [1, 2] },
  { to: '/pacientes',         icon: Users,     label: 'Pacientes',       roles: [1, 2] },
  { to: '/fisioterapeutas',   icon: Stethoscope, label: 'Fisioterapeutas', roles: [1] },    // Solo admin
  { to: '/agenda',            icon: Calendar,  label: 'Agenda',          roles: [1] },      // Solo admin
  { to: '/mi-agenda',         icon: Calendar,  label: 'Mi Agenda',       roles: [1, 2] },   // Ambos
  { to: '/citas',             icon: Clock,     label: 'Citas',           roles: [1, 2] },
  { to: '/planes',            icon: ClipboardList, label: 'Planes',      roles: [1, 2] },
  { to: '/reportes',          icon: BarChart2, label: 'Reportes',        roles: [1] },      // Solo admin
];

// Filtrar según rol del usuario autenticado
const visibleItems = NAV_ITEMS.filter(item => item.roles.includes(user.rolId));
```

---

## 🛣️ Routing Actualizado

```javascript
// App.jsx
const router = createBrowserRouter([
  {
    path: '/login',
    element: <AuthLayout />,
    children: [{ index: true, element: <LoginPage /> }]
  },
  {
    path: '/',
    element: <PrivateRoute />,
    children: [{
      element: <AppLayout />,
      children: [
        { index: true, element: <Navigate to='dashboard' replace /> },
        { path: 'dashboard', element: <DashboardPage /> },

        // Pacientes — roles [1, 2]
        { path: 'pacientes', element: <RoleGuard roles={[1,2]}><PacientesListPage /></RoleGuard> },
        { path: 'pacientes/nuevo', element: <RoleGuard roles={[1,2]}><PacienteCreatePage /></RoleGuard> },
        { path: 'pacientes/historial/:pacienteId', element: <RoleGuard roles={[1,2]}><HistorialPage /></RoleGuard> },

        // Fisioterapeutas — solo admin [1]
        { path: 'fisioterapeutas', element: <RoleGuard roles={[1]}><FisioterapeutasListPage /></RoleGuard> },
        { path: 'fisioterapeutas/nuevo', element: <RoleGuard roles={[1]}><FisioterapeutaCreatePage /></RoleGuard> },

        // Agenda
        { path: 'agenda', element: <RoleGuard roles={[1]}><AgendaAdminPage /></RoleGuard> },
        { path: 'mi-agenda', element: <RoleGuard roles={[1,2]}><MiAgendaPage /></RoleGuard> },

        // Citas y Planes — roles [1, 2]
        { path: 'citas', element: <RoleGuard roles={[1,2]}><CitasPage /></RoleGuard> },
        { path: 'planes', element: <RoleGuard roles={[1,2]}><PlanesPage /></RoleGuard> },

        // Upload y Reportes
        { path: 'upload', element: <RoleGuard roles={[1,2]}><UploadFilePage /></RoleGuard> },
        { path: 'reportes', element: <RoleGuard roles={[1]}><ReportesPage /></RoleGuard> },
      ]
    }]
  },
  { path: '*', element: <Navigate to='/login' replace /> }
]);
```

---

## 🔧 Capa de Servicios API

```javascript
// services/fisioterapeutasService.js
export const fisioterapeutasService = {
  getAll: () => apiJson('/api/fisioterapeutas'),
  getEspecialidades: () => apiJson('/api/especialidades'),
  getDisponibilidad: (id) => apiJson(`/api/disponibilidad/fisioterapeuta/${id}`),
};

// services/pacientesService.js
export const pacientesService = {
  getAll: () => apiJson('/api/pacientes'),
  getById: (id) => apiJson(`/api/pacientes/${id}`),
  create: (data) => apiJson('/api/pacientes', { method: 'POST', body: data }),
  update: (id, data) => apiJson(`/api/pacientes/${id}`, { method: 'PUT', body: data }),
  getCitas: (id) => apiJson(`/api/pacientes/${id}/citas`),
  getPlanes: (id) => apiJson(`/api/pacientes/${id}/planes`),
  getDocumentos: (id) => apiJson(`/api/pacientes/${id}/documentos`),
};

// services/citasService.js
export const citasService = {
  getAll: () => apiJson('/api/citas'),
  create: (data) => apiJson('/api/citas', { method: 'POST', body: data }),
};

// services/planesService.js
export const planesService = {
  create: (data) => apiJson('/api/planestratamiento', { method: 'POST', body: data }),
  getByPaciente: (id) => apiJson(`/api/planestratamiento/paciente/${id}`),
  createSesion: (data) => apiJson('/api/sesiones', { method: 'POST', body: data }),
  getSesionesByPlan: (id) => apiJson(`/api/sesiones/plan/${id}`),
};
```

---

## ⚠️ Correcciones Urgentes en Código Actual

### 1. Endpoints Incorrectos (deben actualizarse)
| Archivo | URL Actual | URL Correcta |
|---|---|---|
| [`Terapeutas.jsx:27`](../src/Components/Terapeutas.jsx:27) | `/api/Terapeutas` | `/api/fisioterapeutas` |
| [`TerapeutaNuevo.jsx:27`](../src/Components/TerapeutaNuevo.jsx:27) | `https://localhost:7188/api/Especialidads` | `/api/especialidades` |
| [`Agenda.jsx:33`](../src/Components/Agenda.jsx:33) | `/api/Horario_Disponibilidad` | `/api/disponibilidad/fisioterapeuta/{id}` |
| [`AgendaFisio.jsx:26`](../src/Components/AgendaFisio.jsx:26) | `https://localhost:7188/api/Terapeutas/{id}/citas-agendadas` | `/api/citas` |
| [`Planes.jsx:31`](../src/Components/Planes.jsx:31) | `https://localhost:7188/api/TiposTerapias` | `/api/catalogos/tipos-terapia` (verificar) |
| [`SignalRConnection.jsx:5`](../src/SignalR/SignalRConnection.jsx:5) | `https://localhost:7188/Hub/notificacionesHub` | `${VITE_API_BASE_URL}/Hub/NotificacionesHub` |

### 2. Campo Renombrado en CitaDto
- `terapeutaId` → `fisioterapeutaId` en todos los formularios de citas

### 3. Imports Innecesarios
- [`main.jsx:5-6`](../src/main.jsx:5-6): Eliminar imports de `Pacientes` y `Login`

---

## 📋 Plan de Implementación (Fases)

### Fase 1 — Infraestructura (sin cambios visuales)
- [ ] Crear `src/lib/roles.js` con constantes de roles
- [ ] Crear `src/lib/signalr.js` usando env var
- [ ] Crear `src/services/api.js` (mover y mejorar apiFetch.js)
- [ ] Crear todos los archivos de servicios por dominio
- [ ] Crear `src/context/AuthContext.jsx`
- [ ] Crear `src/hooks/useAuth.js`

### Fase 2 — Layouts y Guards
- [ ] Crear `src/components/PrivateRoute.jsx` (mejorado)
- [ ] Crear `src/components/RoleGuard.jsx`
- [ ] Crear `src/components/Sidebar.jsx` (extraído de HomePage)
- [ ] Crear `src/components/Header.jsx` (extraído de HomePage)
- [ ] Crear `src/layouts/AppLayout.jsx` (Sidebar + Header + Outlet)
- [ ] Crear `src/layouts/AuthLayout.jsx`

### Fase 3 — Componentes UI Atómicos
- [ ] Crear `src/components/ui/LoadingSpinner.jsx`
- [ ] Crear `src/components/ui/EmptyState.jsx`
- [ ] Crear `src/components/ui/Badge.jsx`
- [ ] Crear `src/components/ui/AlertBanner.jsx`

### Fase 4 — Migración de Páginas
- [ ] Mover y renombrar cada componente a `src/pages/`
- [ ] Actualizar imports para usar servicios
- [ ] Corregir endpoints incorrectos
- [ ] Corregir campo `terapeutaId` → `fisioterapeutaId`
- [ ] Eliminar localStorage caching de datos API

### Fase 5 — Routing y Limpieza
- [ ] Reescribir `src/App.jsx` con nueva estructura
- [ ] Limpiar `src/main.jsx`
- [ ] Envolver App con `AuthProvider` en main.jsx
- [ ] Eliminar `src/Components/` (carpeta antigua)
- [ ] Eliminar `src/api/apiFetch.js` (reemplazado por services/api.js)
- [ ] Eliminar `src/SignalR/SignalRConnection.jsx` (reemplazado por lib/signalr.js)

---

## 🎨 Mejoras de Diseño Recomendadas

1. **Tailwind CSS Design System**: Definir tokens de color en `tailwind.config.js` para consistencia
2. **Componentes UI atómicos**: Extraer botones, inputs, badges repetidos en `components/ui/`
3. **Loading states**: Agregar `LoadingSpinner` en todas las páginas que hacen fetch
4. **Error boundaries**: Manejar errores de API con mensajes amigables
5. **Toast notifications**: Reemplazar `alert()` con un sistema de notificaciones (puede usar `AlertBanner`)
6. **Responsive design**: El sidebar actual no es responsive — agregar hamburger menu para móvil
