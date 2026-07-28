# 📘 Guía de Integración para Frontend - FisioTrackWeb API

Este documento contiene toda la información necesaria para consumir la API de FisioTrackWeb. La arquitectura ha sido migrada a **Hexagonal** para mayor escalabilidad y robustez.

---

## 🚀 Información General

- **Base URL**: `https://localhost:7277`
- **Formato de datos**: JSON
- **CORS**: Habilitado para `http://localhost:5173` (Vite/React)

### 🔐 Autenticación
La API utiliza **JWT (JSON Web Tokens)**. 
- Debes incluir el token en el encabezado de todas las peticiones protegidas:
  `Authorization: Bearer <tu_token>`

---

## 🛠️ Endpoints y Controladores

### 1. Usuarios e Inicio de Sesión (`api/usuarios`)
| Acción | Método | Ruta | Request Body | Response Body |
| :--- | :--- | :--- | :--- | :--- |
| **Login** | `POST` | `/api/usuarios/login` | `LoginRequest` | `LoginResponse` |
| **Listar Usuarios** | `GET` | `/api/usuarios` | Ninguno | `Array<UserDto>` |

### 2. Pacientes (`api/pacientes`)
| Acción | Método | Ruta | Request Body | Response Body |
| :--- | :--- | :--- | :--- | :--- |
| **Listar Pacientes** | `GET` | `/api/pacientes` | Ninguno | `Array<PacienteDto>` |
| **Ver Detalle** | `GET` | `/api/pacientes/{id}` | Ninguno | `PacienteDto` |
| **Crear Paciente** | `POST` | `/api/pacientes` | `CreatePacienteRequest` | `PacienteDto` |
| **Editar Paciente** | `PUT` | `/api/pacientes/{id}` | `UpdatePacienteRequest` | Ninguno (204) |
| **Citas del Paciente** | `GET` | `/api/pacientes/{id}/citas` | Ninguno | `Array<CitaDto>` |
| **Planes del Paciente** | `GET` | `/api/pacientes/{id}/planes` | Ninguno | `Array<PlanTratamientoDto>` |
| **Documentos del Paciente** | `GET` | `/api/pacientes/{id}/documentos` | Ninguno | `Array<DocumentoClinicoDto>` |

> ⚠️ **Nota importante — Creación automática de usuario:**  
> Al hacer `POST /api/pacientes`, el sistema **crea automáticamente un usuario** para el paciente con:
> - **Email**: el `correoElectronico` del paciente
> - **Contraseña inicial**: el `numero_Documento` del paciente
> - **Rol**: `Paciente` (RolId = 3)
>
> El paciente puede iniciar sesión en `POST /api/usuarios/login` con esas credenciales.  
> El `personaId` devuelto en el `LoginResponse` es el `id` del paciente, que se usa en los endpoints `/citas`, `/planes` y `/documentos`.

### 3. Fisioterapeutas y Especialidades
| Acción | Método | Ruta | Body | Notas |
| :--- | :--- | :--- | :--- | :--- |
| **Listar Profesionales** | `GET` | `/api/fisioterapeutas` | Ninguno | Lista a todos los fisios |
| **Especialidades** | `GET` | `/api/especialidades` | Ninguno | Catálogo de especialidades |

### 4. Agenda y Disponibilidad
| Acción | Método | Ruta | Body | Response |
| :--- | :--- | :--- | :--- | :--- |
| **Ver Disponibilidad** | `GET` | `/api/disponibilidad/fisioterapeuta/{id}` | Ninguno | `Array<HorarioDto>` |
| **Listar Citas** | `GET` | `/api/citas` | Ninguno | Todas las citas |
| **Crear Cita** | `POST` | `/api/citas` | `CreateCitaRequest` | `CitaDto` |

### 5. Planes de Tratamiento y Sesiones
| Acción | Método | Ruta | Body | Response |
| :--- | :--- | :--- | :--- | :--- |
| **Crear Plan** | `POST` | `/api/planestratamiento` | `CreatePlanRequest` | `PlanTratamientoDto` |
| **Planes por Paciente**| `GET` | `/api/planestratamiento/paciente/{id}`| Ninguno | `Array<PlanTratamientoDto>` |
| **Registrar Sesión** | `POST` | `/api/sesiones` | `CreateSesionRequest` | `SesionDto` |
| **Sesiones por Plan** | `GET` | `/api/sesiones/plan/{id}` | Ninguno | `Array<SesionDto>` |

### 6. Otros Recursos
| Acción | Método | Ruta | Notas |
| :--- | :--- | :--- | :--- |
| **Documentos** | `GET` | `/api/documentos/paciente/{id}` | Lista documentos clínicos |
| **Alergias** | `GET` | `/api/alergias` | Catálogo de alergias |
| **Recursos** | `GET` | `/api/recursos` | Inventario de la clínica |

---

## 📝 Modelos de Datos (Interfaces Frontend)

### Pacientes
```typescript
interface CreatePacienteRequest {
  tipoDocumentoId: number;
  numero_Documento: string;
  primer_Nombre: string;
  segundo_Nombre?: string;
  primer_Apellido: string;
  segundo_Apellido?: string;
  telefono: string;
  estadoCivilId: number;
  tipoDeSangreId?: number;
  correoElectronico: string;
  contactoEmergencia?: string;
  fechaNacimiento: string;
  direccion?: string;
  generoId: number;
}
```

### Citas
```typescript
interface CitaDto {
  id: number;
  pacienteId: number;
  fisioterapeutaId: number;
  fechaHoraInicio: string;   // ISO 8601
  fechaHoraFin?: string;
  estadoCitaId: number;
  notas?: string;
  motivoCancelacion?: string;
}
```

### Planes de Tratamiento
```typescript
interface PlanTratamientoDto {
  id: number;
  pacienteId: number;
  tiposTerapiaId: number;
  estadoPlanTratamientoId: number;
  sesionesProgramadas: number;
  frecuenciaSemanal: number;
  fechaInicio: string;
  fechaFin: string;
  fechaFinalizacion?: string;
}
```

### Documentos Clínicos
```typescript
interface DocumentoClinicoDto {
  id: number;
  pacienteId: number;
  tipoDocumentoClinico: number;
  nombreArchivo: string;
  rutaDocumento: string;
  descripcion: string;
  fechaSubida: string;
}
```

## 🔐 Modelos de Autenticación
```typescript
interface LoginRequest {
  email: string;
  password: string;
}

interface LoginResponse {
  token: string;
  rolId: number;
  personaId: number;
}
```

---

## 👤 Portal del Paciente — Flujo Completo

Cuando un paciente es registrado por un administrador/fisioterapeuta, el sistema crea automáticamente sus credenciales de acceso. El flujo es:

### 1. Registro (hecho por el admin)
```
POST /api/pacientes
Body: CreatePacienteRequest
→ Crea el paciente
→ Crea automáticamente un Usuario con:
     email = correoElectronico del paciente
     contraseña = numero_Documento (hash BCrypt)
     rol = Paciente (RolId = 3)
```

### 2. Login del paciente
```
POST /api/usuarios/login
Body: { email: "...", password: "<numero_documento>" }
→ Devuelve: { token, rolId: 3, personaId: <id_del_paciente> }
```

### 3. El paciente consulta su información
Usando el `personaId` del login como `{id}`:

| Qué quiere ver | Endpoint |
| :--- | :--- |
| Su perfil | `GET /api/pacientes/{personaId}` |
| Sus citas | `GET /api/pacientes/{personaId}/citas` |
| Sus planes de tratamiento | `GET /api/pacientes/{personaId}/planes` |
| Sus documentos clínicos | `GET /api/pacientes/{personaId}/documentos` |

> Todos los endpoints requieren el header `Authorization: Bearer <token>`.

---

## 🔔 Notificaciones Real-Time
La API soporta **SignalR**.
- **Hub URL**: `/Hub/NotificacionesHub`
- **Evento**: `Notificaciones`
