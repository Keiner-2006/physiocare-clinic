# PhysioCare Clinic 🏥

> Sistema de gestión integral para clínicas de fisioterapia. API REST robusta con .NET 8 + frontend moderno con React 18, diseñado para optimizar la administración de pacientes, citas, tratamientos y facturación clínica.

---

## 📋 Tabla de Contenidos

- [Arquitectura](#-arquitectura)
- [Stack Tecnológico](#-stack-tecnológico)
- [Módulos y Funcionalidades](#-módulos-y-funcionalidades)
- [Modelo de Datos](#-modelo-de-datos)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [Autenticación y Roles](#-autenticación-y-roles)
- [Empezando](#-empezando)
- [API Endpoints](#-api-endpoints)
- [Testing](#-testing)
- [Despliegue](#-despliegue)
- [Licencia](#-licencia)

---

## 🏗️ Arquitectura

### Backend — Clean Architecture

El backend sigue los principios de **Clean Architecture** (Arquitectura Limpia) con 4 capas:

`
┌──────────────────────────────┐
│      FisioTrackWeb.Api       │  ← Presentación (Controllers, Middleware)
├──────────────────────────────┤
│  FisioTrackWeb.Application   │  ← Casos de uso, DTOs, Interfaces de servicio
├──────────────────────────────┤
│ FisioTrackWeb.Infrastructure  │  ← EF Core, Repositorios, SignalR, JWT, Cloudinary
├──────────────────────────────┤
│     FisioTrackWeb.Domain     │  ← Entidades, Enums, Puertos (Interfaces)
└──────────────────────────────┘
`

**Principios aplicados:**
- **Inversión de dependencias:** El núcleo (Domain) no conoce ninguna capa externa.
- **Repository Pattern:** Abstracción de datos a través de interfaces en Domain e implementaciones en Infrastructure.
- **CQRS-like:** Separación de comandos y consultas mediante casos de uso (UseCases) en Application.
- **DTO Pattern:** Desacoplamiento entre la representación interna (entidades) y externa (DTOs) mediante AutoMapper.
- **Dependency Injection:** Todas las dependencias se inyectan desde Program.cs mediante extensiones DependencyInjection.cs.

### Frontend — Componentes y Context API

El frontend usa una arquitectura modular basada en componentes con:

- **React Router DOM v7** para enrutamiento protegido por roles
- **Context API** para gestión de estado de autenticación (AuthContext)
- **Custom Hooks** para lógica de negocio reutilizable (useAuth, usePaciente, useEspecialidades, useSignalR)
- **Capa de servicios** separada para comunicación con la API
- **ReactPDF** para generación de documentos clínicos
- **Señalización en tiempo real** con SignalR

---

## 🛠️ Stack Tecnológico

| Capa | Tecnología | Versión |
|------|-----------|---------|
| **Backend** | .NET | 8.0 |
| | ASP.NET Core Web API | 8.0 |
| | Entity Framework Core | 8.0 |
| | PostgreSQL (Npgsql) | 8.0 |
| | Autenticación JWT | Bearer |
| | SignalR | Tiempo real |
| | AutoMapper | 13.x |
| | Swagger / OpenAPI | — |
| | Cloudinary | 1.26.x |
| **Frontend** | React | 19.x |
| | Vite + SWC | 7.x |
| | Tailwind CSS | 3.x |
| | React Router DOM | 7.x |
| | SignalR (@microsoft) | 10.x |
| | Recharts | 3.x |
| | ReactPDF | 4.x |
| | Lucide React | — |
| **Testing** | xUnit | v3 |
| | Moq | — |
| | FluentAssertions | — |
| | Vitest + Testing Library | — |

---

## ✨ Módulos y Funcionalidades

### 👥 Gestión de Pacientes
- Registro completo con datos personales, tipo de sangre, EPS, alergias
- Historial clínico electrónico con evolución del paciente
- Carga y gestión de documentos clínicos (PDF, imágenes) vía Cloudinary
- Alergias y contraindicaciones visibles en todo el flujo de atención

### 📅 Agenda y Citas
- Agendamiento dinámico con validación de disponibilidad cruzada (terapeuta + sala)
- Calendario interactivo con vista por terapeuta y sala
- Bloqueo automático de horarios para evitar dobles reservas
- Soporte para reprogramación y cancelación con registro de auditoría
- Lista de espera diagnóstica con asignación automática de terapeutas

### 🧑‍⚕️ Gestión de Terapeutas
- Perfiles profesionales con especialidades asociadas
- Configuración de horarios de disponibilidad por terapeuta
- Asignación de citas basada en competencias y disponibilidad
- Vista de agenda personal para cada terapeuta

### 💰 Planes de Tratamiento y Pagos
- Creación de planes multi-sesión con tipos de terapia configurables
- Asignación de recursos (salas, equipos) por sesión
- Registro de progreso por sesión con notas clínicas
- Módulo de pagos con historial de transacciones
- Estados de pago visibles en tiempo real

### 🏥 Administración de Recursos
- Gestión de salas con capacidad y equipamiento
- Control de recursos terapéuticos (equipos, materiales)
- Asignación inteligente de recursos a sesiones
- Especialidades y tipos de terapia configurables

### 📊 Reportes y Dashboard
- Dashboard ejecutivo con indicadores clave (citas hoy, pacientes activos, ingresos)
- Reportes de productividad por terapeuta
- Historial de pagos y facturación
- Exportación de reportes

### 🔐 Roles y Permisos
Cuatro roles con permisos granularmente definidos:

| Rol | Acceso |
|-----|--------|
| **Admin** | Gestión completa del sistema |
| **Fisioterapeuta** | Agenda personal, pacientes, sesiones, planes |
| **Recepcionista** | Pacientes, citas, pagos, dashboard |
| **Paciente** | Portal de autogestión (citas, historial, documentos) |

### 🔔 Notificaciones en Tiempo Real
- Alertas vía SignalR para eventos del sistema
- Notificaciones de nuevas citas y cambios de estado
- Actualización en vivo del dashboard

---

## 📦 Modelo de Datos

### Entidades Principales (35+)

`
Persona ─┬─ Paciente ──── Historial_Alergias ─── Alergia
          ├─ Fisioterapeuta ── Fisioterapeuta_Especialidad ── Especialidad
          │                    └─ Horario_Disponibilidad
          ├─ Recepcionista
          └─ Administrador

Cita ───────┬─ Cita_Recursos ── RecursoTerapia
            ├─ Diagnostico
            ├─ Sesion ─── Sesion_Recursos ── RecursoTerapia
            ├─ PlanTratamiento
            ├─ TransaccionPago
            └─ ListaEsperaDiagnostico

Usuario ─── Rol
Sala
TiposTerapia
TipoCita
`

### Diagrama de Capas

`
┌─────────────────────────────────────────────────────────────┐
│                      FisioTrackWeb.Api                       │
│  Controllers → HTTP Responses + JWT Auth + Swagger          │
├─────────────────────────────────────────────────────────────┤
│                   FisioTrackWeb.Application                   │
│  UseCases → DTOs → AutoMapper → Validation                  │
├─────────────────────────────────────────────────────────────┤
│                 FisioTrackWeb.Infrastructure                  │
│  Repositories → EF Core → DbContext → SignalR Hub           │
│  JwtTokenGenerator → CloudinaryService → EmailService       │
├─────────────────────────────────────────────────────────────┤
│                    FisioTrackWeb.Domain                       │
│  Entities → Enums → Repository Interfaces → Service Ports  │
└─────────────────────────────────────────────────────────────┘
`

---

## 📁 Estructura del Proyecto

`
physiocare-clinic/
├── backend/
│   ├── FisioTrackWeb.sln
│   ├── Dockerfile
│   ├── FisioTrackWeb.Api/            # Punto de entrada de la API
│   │   ├── Controllers/              # 20 controladores REST
│   │   ├── Program.cs                # Configuración de servicios y middleware
│   │   └── appsettings.json          # Configuración multi-entorno
│   ├── FisioTrackWeb.Application/    # Capa de aplicación
│   │   ├── UseCases/                 # Casos de uso por módulo
│   │   ├── DTOs/                     # Objetos de transferencia de datos
│   │   ├── Services/                 # Servicios de aplicación
│   │   └── Mappings/                 # Perfiles de AutoMapper
│   ├── FisioTrackWeb.Domain/         # Capa de dominio
│   │   ├── Entities/                 # Entidades del negocio
│   │   ├── Enums/                    # Enumeraciones
│   │   ├── Common/                   # Clases base (AuditableEntity)
│   │   └── Ports/                    # Interfaces de repositorios y servicios
│   ├── FisioTrackWeb.Infrastructure/ # Capa de infraestructura
│   │   ├── Data/                     # DbContext y configuraciones EF
│   │   ├── Repositories/             # Implementaciones de repositorios
│   │   ├── Services/                 # JWT, Email, Cloudinary, SignalR
│   │   ├── Migrations/               # Migraciones de base de datos
│   │   └── Hubs/                     # SignalR hubs
│   └── FisioTrackWeb.Test/           # Pruebas unitarias (xUnit)
│       ├── UnitTests/
│       │   ├── Controllers/          # Tests de controladores
│       │   ├── UseCases/             # Tests de casos de uso
│       │   ├── Services/             # Tests de servicios
│       │   └── DTOs/                 # Tests de DTOs
│       └── Fixtures/                 # Fixtures para tests
│
└── frontend/
    ├── src/
    │   ├── components/              # Componentes reutilizables
    │   │   ├── ui/                  # Sistema de diseño (Badge, Spinner, etc.)
    │   │   ├── paciente/            # Componentes del módulo paciente
    │   │   ├── pagos/               # Componentes de pagos
    │   │   └── ...                  # Otros componentes por módulo
    │   ├── pages/                   # Páginas de la aplicación
    │   │   ├── auth/                # Login
    │   │   ├── dashboard/           # Dashboard ejecutivo
    │   │   ├── pacientes/           # CRUD pacientes
    │   │   ├── citas/               # Gestión de citas
    │   │   ├── agenda/              # Calendario
    │   │   ├── planes/              # Planes de tratamiento
    │   │   ├── pagos/               # Módulo de pagos
    │   │   ├── paciente/            # Portal del paciente
    │   │   └── administracion/      # Configuración del sistema
    │   ├── services/                # Capa de servicios API
    │   ├── hooks/                   # Custom hooks (useAuth, usePaciente, etc.)
    │   ├── context/                 # Contextos de React
    │   ├── lib/                     # Utilidades (roles, signalr, etc.)
    │   └── layouts/                 # Layouts (AppLayout, AuthLayout, etc.)
    ├── package.json
    ├── vite.config.js
    ├── tailwind.config.js
    └── eslint.config.js
`

---

## 🔐 Autenticación y Roles

El sistema implementa autenticación **JWT (JSON Web Tokens)** con los siguientes flujos:

1. **Login:** POST /api/Usuarios/login → devuelve token JWT firmado
2. **Almacenamiento:** Token guardado en localStorage con expiración verificada del lado cliente
3. **Peticiones:** Cada request incluye Authorization: Bearer <token> automáticamente
4. **Autorización:** Middleware de ASP.NET Core valida el token en cada endpoint protegido
5. **Frontend:** PrivateRoute + RoleGuard protegen las rutas según el rol del usuario

---

## 🚀 Empezando

### Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL 14+](https://www.postgresql.org/)

### Backend

`ash
# 1. Clonar el repositorio
git clone https://github.com/Keiner-2006/physiocare-clinic.git
cd physiocare-clinic/backend

# 2. Configurar base de datos
# Edita FisioTrackWeb.Api/appsettings.json con tu connection string de PostgreSQL

# 3. Aplicar migraciones
dotnet ef database update --project FisioTrackWeb.Infrastructure

# 4. Ejecutar la API
dotnet run --project FisioTrackWeb.Api
`

### Frontend

`ash
# 1. Ir al directorio del frontend
cd physiocare-clinic/frontend

# 2. Instalar dependencias
npm install

# 3. Configurar variables de entorno
# Crea un archivo .env con:
# VITE_API_BASE_URL=http://localhost:5000/api

# 4. Iniciar servidor de desarrollo
npm run dev
`

---

## 🌐 API Endpoints

La API expone **20 controladores REST** con los siguientes módulos:

| Módulo | Endpoints | Métodos |
|--------|-----------|---------|
| **Pacientes** | /api/Pacientes | CRUD completo, búsqueda, diagnóstico |
| **Citas** | /api/Citas | CRUD, cambio de estado, recursos asociados |
| **Fisioterapeutas** | /api/Fisioterapeutas | CRUD, horarios, especialidades |
| **Recepcionistas** | /api/Recepcionistas | CRUD completo |
| **Pagos** | /api/Pagos | Registrar, historial, consultas |
| **Planes Tratamiento** | /api/PlanesTratamiento | CRUD, sesiones asociadas |
| **Sesiones** | /api/Sesiones | CRUD, recursos por sesión |
| **Diagnóstico** | /api/Diagnostico | Gestión de diagnósticos |
| **Especialidades** | /api/Especialidades | CRUD completo |
| **Salas** | /api/Salas | Gestión de espacios físicos |
| **Recursos** | /api/Recursos | CRUD de recursos terapéuticos |
| **Usuarios** | /api/Usuarios | Login, registro, gestión |
| **Disponibilidad** | /api/Disponibilidad | Consulta de horarios disponibles |
| **Documentos** | /api/Documentos | Carga y consulta de documentos clínicos |

> La documentación interactiva está disponible en /swagger al ejecutar la API en modo desarrollo.

---

## 🧪 Testing

### Backend (xUnit + Moq)

`ash
cd backend
dotnet test
`

- **150+ tests unitarios** distribuidos en:
  - Tests de controladores (20 controllers)
  - Tests de casos de uso (UseCases)
  - Tests de servicios (Auditoría, Validación de Agenda)
  - Tests de DTOs (validaciones y mapeos)
- **Moq** para mocking de dependencias
- **FluentAssertions** para aserciones legibles
- **Coverlet** para cobertura de código (reporte HTML con ReportGenerator)

### Frontend (Vitest + Testing Library)

`ash
cd frontend
npm test
`

- Tests de componentes (LoadingSpinner, Badge, PrivateRoute, etc.)
- Tests de servicios (API client, authService)
- Tests de hooks (useAuth, usePaciente)
- Tests de utilidades (roles, tiposCita)

---

## 🐳 Despliegue

### Docker

`ash
cd backend
docker build -t physiocare-api .
docker run -p 8080:8080 physiocare-api
`

### Frontend (estático)

`ash
cd frontend
npm run build
# El directorio dist/ contiene los archivos estáticos listos para deploy
`

El frontend incluye configuración para **Vercel** (ercel.json) con rewrites para SPA.

---

## 📄 Licencia

MIT © 2025-2026 Keiner-2006

---

<p align="center">Hecho con ❤️ para la gestión de clínicas de fisioterapia</p>
