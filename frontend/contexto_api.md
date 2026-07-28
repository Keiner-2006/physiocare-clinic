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
> - **Rol**: `Paciente` (RolId = 2)
>
> El paciente puede iniciar sesión en `POST /api/usuarios/login` con esas credenciales.  
> El `personaId` devuelto en el `LoginResponse` es el `id` del paciente, que se usa en los endpoints `/citas`, `/planes` y `/documentos`.

### 3. Fisioterapeutas, Especialidades y Tipos de Terapia
| Acción | Método | Ruta | Body | Notas |
| :--- | :--- | :--- | :--- | :--- |
| **Listar Profesionales** | `GET` | `/api/fisioterapeutas` | Ninguno | Lista a todos los fisios |
| **Especialidades** | `GET` | `/api/especialidades` | Ninguno | Catálogo de especialidades |
| **Crear Especialidad** | `POST` | `/api/especialidades` | `{ nombreEspecialidad, descripcion }` | Solo Admin |
| **Listar Tipos Terapia** | `GET` | `/api/tipos-terapia` | Ninguno | Catálogo de tipos de terapia |
| **Crear Tipo Terapia** | `POST` | `/api/tipos-terapia` | `{ nombreTerapia, descripcion, duracion_Estandar, materiales_Fijos }` | Solo Admin |
| **Actualizar Tipo Terapia** | `PUT` | `/api/tipos-terapia/{id}` | Mismo body | Solo Admin |
| **Eliminar Tipo Terapia** | `DELETE` | `/api/tipos-terapia/{id}` | Ninguno | Solo Admin |

### 4. Salas (`api/salas`)
| Acción | Método | Ruta | Body | Response |
| :--- | :--- | :--- | :--- | :--- |
| **Listar Salas** | `GET` | `/api/salas` | Ninguno | `Array<SalaDto>` |
| **Ver Detalle** | `GET` | `/api/salas/{id}` | Ninguno | `SalaDto` |
| **Salas Disponibles** | `GET` | `/api/salas?estado=Disponible` | Query param | `Array<SalaDto>` |

### 5. Agenda y Disponibilidad
| Acción | Método | Ruta | Body | Response |
| :--- | :--- | :--- | :--- | :--- |
| **Ver Disponibilidad** | `GET` | `/api/disponibilidad/fisioterapeuta/{id}` | Ninguno | `Array<HorarioDto>` |
| **Listar Citas** | `GET` | `/api/citas` | Ninguno | Todas las citas |
| **Crear Cita** | `POST` | `/api/citas` | `CreateCitaDto` | `CitaDto` |

### 6. Planes de Tratamiento y Sesiones
| Acción | Método | Ruta | Body | Response |
| :--- | :--- | :--- | :--- | :--- |
| **Crear Plan** | `POST` | `/api/planestratamiento` | `CreatePlanRequest` | `PlanTratamientoDto` |
| **Planes por Paciente**| `GET` | `/api/planestratamiento/paciente/{id}`| Ninguno | `Array<PlanTratamientoDto>` |
| **Registrar Sesión** | `POST` | `/api/sesiones` | `CreateSesionDto` | `SesionDto` |
| **Sesiones por Plan** | `GET` | `/api/sesiones/plan/{id}` | Ninguno | `Array<SesionDto>` |

### 7. Otros Recursos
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

### Salas
```typescript
interface SalaDto {
  id: number;
  nombre: string;
  tipo: string;              // Ej: "Terapia Física", "Psicología"
  estado: string;            // "Disponible" | "Mantenimiento"
  ubicacion?: string;        // Ubicación opcional
}
```

### Citas
```typescript
interface CreateCitaDto {
  pacienteId: number;
  fisioterapeutaId: number;
  fechaHoraInicio: string;   // ISO 8601
  fechaHoraFin: string;      // ISO 8601
  estadoCitaId: number;
  notas?: string;
  tipoCitaId: number;        // ID del tipo de cita
  salaId?: number;           // ❌ OPCIONAL (null permitido)
}

interface CitaDto {
  id: number;
  pacienteId: number;
  fisioterapeutaId: number;
  fechaHoraInicio: string;   // ISO 8601
  fechaHoraFin: string;      // ISO 8601
  estadoCitaId: number;
  notas?: string;
  tipoCitaId: number;
  salaId?: number;           // ❌ OPCIONAL en respuesta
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

### Sesiones
```typescript
interface CreateSesionDto {
  citaId: number;
  planTratamientoId: number;
  fisioterapeutaId: number;
  salaId: number;            // ✅ OBLIGATORIO (no puede ser null)
  fecha: string;             // ISO 8601
  notasSesion?: string;
}

interface SesionDto {
  id: number;
  citaId: number;
  planTratamientoId: number;
  fisioterapeutaId: number;
  salaId: number;            // ✅ OBLIGATORIO
  fecha: string;
  notasSesion?: string;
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

## � Comparativa: Salas en Citas vs Sesiones

| Entidad | Campo SalaId | ¿Obligatorio? | Notas |
| :--- | :--- | :--- | :--- |
| **Cita** | `salaId?: number` | ❌ **NO** | Opcional. Una cita puede no tener sala asignada. |
| **Sesión** | `salaId: number` | ✅ **SÍ** | Obligatorio. Una sesión **siempre necesita una sala**. |

---

## 🔄 Flujo Recomendado para Crear Citas y Sesiones con Salas

### Paso 1: Obtener Salas Disponibles
```bash
GET /api/salas?estado=Disponible
```
Muestra un dropdown al usuario con las salas disponibles.

### Paso 2: Crear Cita (Opcional: Asignar Sala)
```bash
POST /api/citas
Body: {
  "pacienteId": 1,
  "fisioterapeutaId": 2,
  "fechaHoraInicio": "2026-02-26T10:00:00-05:00",
  "fechaHoraFin": "2026-02-26T11:00:00-05:00",
  "estadoCitaId": 1,
  "tipoCitaId": 1,
  "salaId": 1,              // ← Opcional
  "notas": "Observaciones..."
}
```

### Paso 3: Crear Sesión (Obligatorio: Asignar Sala)
```bash
POST /api/sesiones
Body: {
  "citaId": 1,
  "planTratamientoId": 1,
  "fisioterapeutaId": 2,
  "salaId": 1,              // ← OBLIGATORIO
  "fecha": "2026-02-26T00:00:00",
  "notasSesion": "Notas de la sesión..."
}
```

> ⚠️ **Importante**: El frontend debe validar que `salaId` sea proporcionado antes de crear una sesión.

---

## �🔐 Modelos de Autenticación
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
     rol = Paciente (RolId = 2)
```

### 2. Login del paciente
```
POST /api/usuarios/login
Body: { email: "...", password: "<numero_documento>" }
→ Devuelve: { token, rolId: 2, personaId: <id_del_paciente> }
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

## � Pagos y Transacciones (`api/pagos`)

### Estructura Financiera de Planes

Cada `PlanTratamientoDto` incluye:
```typescript
interface PlanTratamientoDto {
  id: number;
  pacienteId: number;
  tiposTerapiaId: number;
  tiposTerapia?: {
    id: number;
    nombre: string;
    costoBase: number;           // 💰 Precio base por sesión
  };
  estadoPlanTratamientoId: number;
  sesionesProgramadas: number;
  frecuenciaSemanal: number;
  fechaInicio: string;
  fechaFin: string;
  fechaFinalizacion?: string;
  
  // 💰 CAMPOS FINANCIEROS
  valorTotal: number;             // Monto total del tratamiento
  saldoPendiente: number;         // Monto aún por cobrar
  estadoPago: string;             // "Pendiente" | "Parcial" | "Pagado"
  
  // 📋 AUDITORÍA
  fechaCreacion: string;          // Fecha de creación del plan
  usuarioCreacion: string;        // Usuario que creó el plan
  fechaModificacion?: string;     // Última modificación
  usuarioModificacion?: string;   // Usuario que modificó
}
```

### Enums de Pago

```typescript
enum EstadoPago {
  Pendiente = "Pendiente",      // Sin pagos recibidos
  Parcial = "Parcial",          // Al menos un pago recibido
  Pagado = "Pagado"             // Saldo completamente cubierto
}

enum MetodoPago {
  Efectivo = "Efectivo",
  Transferencia = "Transferencia",
  Tarjeta = "Tarjeta"
}
```

### Endpoints de Pagos

| Acción | Método | Ruta | Request Body | Response |
| :--- | :--- | :--- | :--- | :--- |
| **Registrar Pago** | `POST` | `/api/pagos` | `CreateTransaccionPagoDto` | `TransaccionPagoDto` |
| **Historial de Pagos** | `GET` | `/api/pagos/plan/{planId}` | Ninguno | `Array<TransaccionPagoDto>` |
| **Pagos del Paciente** | `GET` | `/api/pagos/paciente/{pacienteId}` | Ninguno | `Array<TransaccionPagoDto>` |

### DTOs de Pagos

#### Registrar Pago (Request)
```typescript
interface CreateTransaccionPagoDto {
  planTratamientoId: number;      // Plan al que va el abono
  monto: number;                  // Cantidad a pagar
  metodoPago: string;             // "Efectivo" | "Transferencia" | "Tarjeta"
  referencia?: string;            // Ref. de transferencia, recibo, etc.
  notas?: string;                 // Notas adicionales
}
```

#### Transacción (Response)
```typescript
interface TransaccionPagoDto {
  id: number;
  planTratamientoId: number;
  monto: number;
  metodoPago: string;
  referencia?: string;
  notas?: string;
  
  // 📋 AUDITORÍA
  fechaCreacion: string;          // Cuándo se registró el pago
  usuarioCreacion: string;        // Quién registró el pago
  estado: string;                 // Estado de la transacción
  
  // 🔗 Información del Plan (datos relacionados)
  planTratamiento?: {
    id: number;
    pacienteId: number;
    sesionesProgramadas: number;
    valorTotal: number;
    saldoPendiente: number;
    estadoPago: string;
  };
}
```

### Flujo de Pagos

1. **Se crea un Plan de Tratamiento**:
   ```
   POST /api/planestratamiento
   → valorTotal = costoBase × sesionesProgramadas
   → saldoPendiente = valorTotal
   → estadoPago = "Pendiente"
   ```

2. **Se registra un pago**:
   ```
   POST /api/pagos
   Body: {
     "planTratamientoId": 1,
     "monto": 150,
     "metodoPago": "Effectivo",
     "notas": "Primer abono"
   }
   → Actualiza automáticamente:
     - saldoPendiente = saldoPendiente - monto
     - estadoPago = "Parcial" (si aún hay saldo)
     - estadoPago = "Pagado" (si saldo = 0)
   ```

3. **Se consulta el historial**:
   ```
   GET /api/pagos/plan/1
   → Devuelve todas las transacciones del plan
   ```

---

## 📋 Auditoría de Entidades

Todas las entidades principales rastrean:
- `fechaCreacion` - Cuándo fue creada
- `usuarioCreacion` - Quién la creó (usuario actual)
- `fechaModificacion` - Última actualización
- `usuarioModificacion` - Quién la modificó

Esto se gestiona automáticamente en el backend en la capa `DbContext`.

---

## �🔔 Notificaciones Real-Time
La API soporta **SignalR**.
- **Hub URL**: `/Hub/NotificacionesHub`
- **Evento**: `Notificaciones`
