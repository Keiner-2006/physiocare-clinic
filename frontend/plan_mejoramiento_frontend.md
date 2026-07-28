# Plan de Mejoramiento del Frontend - FisioTrack

## 📋 Resumen Ejecutivo

Este documento presenta un plan integral de mejora para el frontend de FisioTrack, estableciendo la arquitectura de módulos por rol de usuario. El sistema contempla tres roles principales: **Administrador**, **Fisioterapeuta** y **Paciente**, cada uno con acceso diferenciado a la información y funcionalidades.

---

## 1. Análisis del Contexto Actual

### 1.1 Estructura de Autenticación

El sistema actual utiliza un contexto de autenticación (`AuthContext`) que gestiona:

```javascript
// src/context/AuthContext.jsx
- token: JWT almacenado en localStorage
- rolId: ID del rol del usuario (1=Admin, 2=Fisio, 3=Paciente)
- personaId: ID de la persona en la base de datos
```

**Helpers disponibles:**
- `isAdmin`: Verifica si el usuario es administrador
- `isFisio`: Verifica si es fisioterapeuta (incluye admin)
- `isPaciente`: Verifica si es paciente

### 1.2 Sistema de Rutas

El enrutamiento actual distingue entre:
- **AppLayout**: Para Admin y Fisioterapeuta (Sidebar principal)
- **PacienteAppLayout**: Para Pacientes (PacienteSidebar simplificado)

### 1.3 Roles del Sistema

| Rol ID | Nombre | Descripción |
|--------|--------|-------------|
| 1 | ADMIN | Acceso completo a toda la aplicación |
| 2 | FISIO | Acceso a pacientes, citas, planes de tratamiento |
| 3 | PACIENTE | Solo acceso a su información personal |

---

## 2. Análisis de la API y Controladores

### 2.1 Endpoints Disponibles

#### Autenticación
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/usuarios/login` | Inicio de sesión |
| GET | `/api/usuarios` | Listar usuarios |

#### Pacientes
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/pacientes` | Listar todos los pacientes |
| GET | `/api/pacientes/{id}` | Obtener paciente por ID |
| POST | `/api/pacientes` | Crear paciente |
| PUT | `/api/pacientes/{id}` | Actualizar paciente |
| GET | `/api/pacientes/{id}/citas` | Citas del paciente |
| GET | `/api/pacientes/{id}/planes` | Planes de tratamiento |
| GET | `/api/pacientes/{id}/documentos` | Documentos clínicos |

#### Fisioterapeutas
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/fisioterapeutas` | Listar profesionales |
| GET | `/api/especialidades` | Catálogo de especialidades |

#### Citas
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/citas` | Listar todas las citas |
| GET | `/api/citas/{id}` | Obtener cita por ID |
| POST | `/api/citas` | Crear cita |

#### Planes de Tratamiento
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/planestratamiento` | Crear plan |
| GET | `/api/planestratamiento/paciente/{id}` | Planes por paciente |
| GET | `/api/planestratamiento/{id}` | Obtener plan por ID |

#### Sesiones
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/sesiones` | Registrar sesión |
| GET | `/api/sesiones/plan/{id}` | Sesiones por plan |

#### Otros
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/documentos/paciente/{id}` | Documentos del paciente |
| GET | `/api/alergias` | Catálogo de alergias |
| GET | `/api/recursos` | Inventario de clínica |

---

## 3. Diseño de Módulos por Rol

### 3.1 FLUJO DE INICIO DE SESIÓN

```
┌─────────────────────────────────────────────────────────────┐
│                    PÁGINA DE LOGIN                          │
│  ┌─────────────────────────────────────────────────────┐  │
│  │  Email: [____________]                                │  │
│  │  Contraseña: [____________]                           │  │
│  │  [Iniciar Sesión]                                    │  │
│  └─────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                          │
                          ▼
         ┌────────────────────────────────┐
         │   authService.login()          │
         │   POST /api/usuarios/login     │
         └────────────────────────────────┘
                          │
                          ▼
         ┌────────────────────────────────┐
         │   Recibe:                      │
         │   { token, rolId, personaId }  │
         └────────────────────────────────┘
                          │
          ┌───────────────┼───────────────┐
          ▼               ▼               ▼
     ┌─────────┐    ┌─────────┐    ┌─────────┐
     │  rolId=1│    │ rolId=2 │    │ rolId=3 │
     │  ADMIN  │    │  FISIO  │    │ PACIENTE│
     └─────────┘    └─────────┘    └─────────┘
```

### 3.2 MÓDULO PACIENTE

#### Visión General
El paciente solo tiene acceso a su información personal. No puede ver otros pacientes ni información general del sistema.

#### Navegación (PacienteSidebar)
```
┌─────────────────────────────────────────┐
│  🏥 PhysioCare                         │
│  Paciente                               │
├─────────────────────────────────────────┤
│  📊 Mi Dashboard                        │
│  👤 Mi Información                     │
│  📅 Mis Citas                          │
│  📋 Mis Tratamientos                   │
│  🏃 Mis Sesiones                       │
│  📄 Mis Documentos                    │
│  ❓ Ayuda y Soporte                     │
│  🚪 Cerrar Sesión                      │
└─────────────────────────────────────────┘
```

#### Páginas del Módulo Paciente

| Página | Ruta | Descripción |
|--------|------|-------------|
| Dashboard | `/paciente/dashboard` | Resumen de citas próximas, sesiones pendientes, progreso |
| Mi Información | `/paciente/informacion` | Datos personales, médicos, alergias, medicamentos |
| Mis Citas | `/paciente/citas` | Listado de citas pasadas y futuras |
| Mis Tratamientos | `/paciente/tratamientos` | Planes de tratamiento activos y completados |
| Mis Sesiones | `/paciente/sesiones` | Historial de sesiones realizadas |
| Mis Documentos | `/paciente/documentos` | Documentos clínicos propios |

#### Datos a Mostrar por Página

**Mi Dashboard:**
- Tarjetas de resumen:
  - Citas próximas (próximas 3)
  - Sesiones completadas del mes
  - Planes de tratamiento activos
- Acciones rápidas: Ver próxima cita, Ver mis tratamientos

**Mi Información:**
- Información personal (nombre, documento, email, teléfono, dirección)
- Información médica (fecha nacimiento, género, tipo sangre, estado civil)
- Alertas de alergias (resaltadas en rojo)
- Medicamentos actuales
- Contacto de emergencia

**Mis Citas:**
- Lista de citas ordenadas por fecha
- Filtrar por: Todas, Próximas, Pasadas, Canceladas
- Cada cita muestra: fecha, hora, fisioterapeuta, tipo de terapia, estado
- Acciones: Ver detalle, Cancelar (si está próxima)

**Mis Tratamientos:**
- Lista de planes de tratamiento
- Información: tipo de terapia, sesiones programadas, frecuencia, fecha inicio/fin
- Progreso: sesiones completadas vs programadas
- Estado: Activo, Completado, Cancelado

**Mis Sesiones:**
- Lista de sesiones por plan de tratamiento
- Información: fecha, hora, fisioterapeuta, observaciones
- Notas de cada sesión

**Mis Documentos:**
- Lista de documentos subidos
- Nombre, tipo, fecha de subida
- Descarga disponibles

---

### 3.3 MÓDULO FISIOTERAPEUTA

#### Visión General
El fisioterapeuta tiene acceso a:
- Información de sus pacientes asignados
- Citas agendadas con él
- Planes de tratamiento de sus pacientes
- No puede acceder a funcionalidades administrativas

#### Navegación (Sidebar - Fisio)
```
┌─────────────────────────────────────────┐
│  🏥 PhysioCare                         │
│  Dr. Nombre Apellido                   │
├─────────────────────────────────────────┤
│  📊 Principal                          │
│  👥 Mis Pacientes                      │
│  📅 Mi Agenda                          │
│  📋 Planes de Tratamiento              │
│  📄 Documentos                         │
│  🚪 Cerrar Sesión                      │
└─────────────────────────────────────────┘
```

#### Páginas del Módulo Fisioterapeuta

| Página | Ruta | Descripción |
|--------|------|-------------|
| Principal | `/dashboard` | Resumen de citas de hoy, pacientes activos |
| Mis Pacientes | `/pacientes` | Lista de pacientes (solo los que tiene asignados) |
| Mi Agenda | `/mi-agenda` | Calendario y lista de citas propias |
| Planes de Tratamiento | `/planes` | Planes de pacientes asignados |
| Documentos | `/upload` | Gestión de documentos de pacientes |

#### Datos a Mostrar por Página

**Principal (Dashboard):**
- Estadísticas del día:
  - Citas hoy
  - Pacientes atendidos este mes
  - Citas pendientes de confirmar
- Lista de citas próximas del día
- Acciones rápidas: Ver agenda, Nuevo paciente

**Mis Pacientes:**
- Tabla de pacientes con:
  - Nombre completo
  - Documento
  - Teléfono
  - Planes activos
  - Última sesión
- Búsqueda y filtros
- Acceso a historial del paciente

**Mi Agenda:**
- Vista de calendario mensual
- Vista de lista agrupada por fecha
- Citas del fisioterapeuta actual (filtradas por `fisioterapeutaId`)
- Información: paciente, hora, tipo de terapia, estado
- Acciones: Iniciar sesión, Ver paciente

**Planes de Tratamiento:**
- Lista de planes de pacientes asignados
- Información: paciente, tipo terapia, progreso, estado
- Acciones: Ver detalle, Agregar sesión

**Documentos:**
- Subir documentos para pacientes
- Lista de documentos por paciente

---

### 3.4 MÓDULO ADMINISTRADOR

#### Visión General
El administrador tiene acceso completo a todo el sistema:
- Gestión de usuarios (pacientes, fisioterapeutas)
- Todas las citas del sistema
- Reportes y estadísticas
- Configuración general

#### Navegación (Sidebar - Admin)
```
┌─────────────────────────────────────────┐
│  🏥 PhysioCare                         │
│  Administrador                         │
├─────────────────────────────────────────┤
│  📊 Principal                          │
│  👥 Pacientes                          │
│  👨‍⚕️ Fisioterapeutas                  │
│  📅 Agenda General                     │
│  📋 Citas                              │
│  📋 Planes de Tratamiento              │
│  📄 Documentos                         │
│  📈 Reportes                           │
│  🚪 Cerrar Sesión                      │
└─────────────────────────────────────────┘
```

#### Páginas del Módulo Administrador

| Página | Ruta | Descripción |
|--------|------|-------------|
| Principal | `/dashboard` | Estadísticas generales, citas del día |
| Pacientes | `/pacientes` | Gestión completa de pacientes |
| Fisioterapeutas | `/fisioterapeutas` | Gestión de profesionales |
| Agenda General | `/agenda` | Vista de agenda de todos |
| Citas | `/citas` | Gestión de todas las citas |
| Planes | `/planes` | Gestión de todos los planes |
| Documentos | `/upload` | Gestión de documentos |
| Reportes | `/reportes` | Reportes y estadísticas |

---

## 4. Estructura de Componentes Recomendada

### 4.1 Arquitectura de Contextos

```javascript
// Estructura propuesta de contextos
src/
  context/
    AuthContext.jsx        // ✅ Existe - gestionar расширение
    PacienteContext.jsx   // 🔄 Para datos del paciente actual
    AgendaContext.jsx     // 🆕 Citas y agenda
    PlanesContext.jsx     // 🆕 Planes y sesiones
```

### 4.2 Servicios Necesarios

```javascript
// Servicios a crear/ampliar
src/
  services/
    authService.js        // ✅ Existe
    pacientesService.js   // ✅ Existe
    citasService.js       // ✅ Existe
    planesService.js      // ✅ Existe
    // Nuevos
    fisioterapeutasService.js  // Ya existe
    sesionService.js      // 🆕 Para sesiones
    dashboardService.js   // 🆕 Para estadísticas
```

### 4.3 Hooks Personalizados

```javascript
// Hooks a crear
src/
  hooks/
    useAuth.js           // ✅ Existe
    usePaciente.js      // ✅ Existe
    // Nuevos
    useCitas.js          // 🆕 Gestionar citas
    usePlanes.js        // 🆕 Gestionar planes
    useSesiones.js       // 🆕 Gestionar sesiones
    useDashboard.js     // 🆕 Estadísticas por rol
```

---

## 5. Implementación de Redirección por Rol

### 5.1 Lógica de Redirección

```javascript
// En PrivateRoute o después del login
const getDefaultRoute = (rolId) => {
  switch (rolId) {
    case ROLES.ADMIN:
      return "/dashboard";
    case ROLES.FISIO:
      return "/dashboard";
    case ROLES.PACIENTE:
      return "/paciente/dashboard";
    default:
      return "/login";
  }
};
```

### 5.2 Protección de Rutas

Cada ruta debe verificar:
1. **Autenticación**: ¿El usuario tiene token válido?
2. **Autorización**: ¿El rol del usuario tiene acceso a esta ruta?

```javascript
// Ejemplo de protección
const routes = [
  // Rutas de paciente
  { path: "/paciente/*", roles: [ROLES.PACIENTE] },
  
  // Rutas de fisioterapeuta
  { path: "/pacientes", roles: [ROLES.ADMIN, ROLES.FISIO] },
  { path: "/mi-agenda", roles: [ROLES.ADMIN, ROLES.FISIO] },
  
  // Rutas solo admin
  { path: "/fisioterapeutas", roles: [ROLES.ADMIN] },
  { path: "/reportes", roles: [ROLES.ADMIN] },
];
```

---

## 6. Modelos de Datos para Frontend

### 6.1 Modelo Paciente (para vista)

```typescript
interface PacienteView {
  id: number;
  primerNombre: string;
  segundoNombre?: string;
  primerApellido: string;
  segundoApellido?: string;
  tipoDocumento: string;
  numeroDocumento: string;
  correoElectronico: string;
  telefono: string;
  direccion?: string;
  fechaNacimiento: string;
  genero: string;
  tipoDeSangre?: string;
  estadoCivil?: string;
  contactoEmergencia?: string;
  alergias?: Alergia[];
  medicamentos?: Medicamento[];
}
```

### 6.2 Modelo Cita

```typescript
interface CitaView {
  id: number;
  pacienteId: number;
  nombrePaciente: string;
  numeroDocumentoPaciente: string;
  fisioterapeutaId: number;
  nombreFisioterapeuta: string;
  fechaHoraInicio: string;
  fechaHoraFin?: string;
  estadoCita: string;
  notas?: string;
}
```

### 6.3 Modelo Plan de Tratamiento

```typescript
interface PlanView {
  id: number;
  pacienteId: number;
  nombrePaciente: string;
  tipoTerapia: string;
  estadoPlan: string;
  sesionesProgramadas: number;
  sesionesCompletadas: number;
  frecuenciaSemanal: number;
  fechaInicio: string;
  fechaFin: string;
}
```

---

## 7. Plan de Implementación

### Fase 1: Mejora del Sistema de Autenticación
- [ ] Ampliar AuthContext con más helpers
- [ ] Implementar redirección automática por rol
- [ ] Mejorar manejo de sesión expirada

### Fase 2: Módulo Paciente
- [ ] Crear páginas faltantes (citas, tratamientos, sesiones, documentos)
- [ ] Implementar servicios específicos
- [ ] Mejorar dashboard del paciente

### Fase 3: Módulo Fisioterapeuta
- [ ] Crear vista de pacientes asignados
- [ ] Mejorar MiAgenda con filtros
- [ ] Implementar gestión de planes y sesiones

### Fase 4: Módulo Administrador
- [ ] Mejorar dashboard con estadísticas reales
- [ ] Implementar reportes
- [ ] Gestión completa de usuarios

### Fase 5: Mejoras UX/UI
- [ ] Loading states consistentes
- [ ] Manejo de errores centralizado
- [ ] Notificaciones toast
- [ ] Responsive design

---

## 8. Consideraciones Técnicas

### 8.1 Manejo de Estado
- Utilizar **React Context** para estado global
- **React Query** o **SWR** para cacheo de datos del servidor
- **localStorage** solo para token JWT

### 8.2 Seguridad
- No almacenar información sensible en localStorage
- Validar permisos en el frontend Y backend
- Manejar adecuadamente tokens expirados

### 8.3 Performance
- Implementar paginación en listas grandes
- Lazy loading de rutas
- Memoización de componentes costosos

---

## 9. Conclusión

Este plan establece una arquitectura clara y escalable para el frontend de FisioTrack, garantizando que cada usuario vea únicamente la información relevante para su rol. La implementación progresiva por fases permitirá mantener un desarrollo ordenado y manageable.

### Puntos Clave:
1. **Paciente**: Solo ve su información personal, citas, tratamientos y sesiones
2. **Fisioterapeuta**: Ve sus pacientes asignados, su agenda y puede gestionar tratamientos
3. **Administrador**: Acceso completo a todo el sistema

La separación clara de contextos y la protección de rutas aseguran una experiencia de usuario coherente y segura.
