# PhysioCare Clinic

> Sistema de gestion integral para clinicas de fisioterapia. API REST con .NET 8 + frontend con React 18, disenado para optimizar la administracion de pacientes, citas, tratamientos y facturacion clinica.

---

## Contenido

- [Arquitectura](#arquitectura)
- [Stack Tecnologico](#stack-tecnologico)
- [Modulos y Funcionalidades](#modulos-y-funcionalidades)
- [Modelo de Datos](#modelo-de-datos)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Autenticacion y Roles](#autenticacion-y-roles)
- [Empezando](#empezando)
- [API Endpoints](#api-endpoints)
- [Testing](#testing)
- [Despliegue](#despliegue)
- [Licencia](#licencia)

---

## Arquitectura

### Backend - Clean Architecture

El backend sigue los principios de **Clean Architecture** con 4 capas:

| Capa | Rol | Tecnologias |
|------|-----|-------------|
| **Api** | Presentacion | Controllers, Middleware, JWT Auth, Swagger |
| **Application** | Casos de uso | UseCases, DTOs, AutoMapper, Validacion |
| **Infrastructure** | Infraestructura | EF Core, Repositorios, SignalR, Cloudinary |
| **Domain** | Nucleo del negocio | Entidades, Enums, Interfaces de repositorios |

**Principios aplicados:**
- **Inversion de dependencias:** El nucleo (Domain) no conoce ninguna capa externa.
- **Repository Pattern:** Abstraccion de datos mediante interfaces en Domain e implementaciones en Infrastructure.
- **CQRS-like:** Separacion de comandos y consultas mediante casos de uso (UseCases) en Application.
- **DTO Pattern:** Desacoplamiento entre entidades y DTOs mediante AutoMapper.
- **Dependency Injection:** Todas las dependencias se inyectan desde Program.cs.

### Frontend - Componentes y Context API

El frontend usa una arquitectura modular basada en componentes con:
- **React Router DOM v7** para enrutamiento protegido por roles
- **Context API** para gestion de autenticacion (AuthContext)
- **Custom Hooks** para logica reutilizable (useAuth, usePaciente, useEspecialidades, useSignalR)
- **Capa de servicios** separada para comunicacion con la API
- **ReactPDF** para generacion de documentos clinicos
- **SignalR** para notificaciones en tiempo real

---

## Stack Tecnologico

| Capa | Tecnologia | Version |
|------|-----------|---------|
| **Backend** | .NET | 8.0 |
| | ASP.NET Core Web API | 8.0 |
| | Entity Framework Core | 8.0 |
| | PostgreSQL (Npgsql) | 8.0 |
| | Autenticacion JWT | Bearer |
| | SignalR | Tiempo real |
| | AutoMapper | 13.x |
| | Swagger / OpenAPI | - |
| | Cloudinary | 1.26.x |
| **Frontend** | React | 19.x |
| | Vite + SWC | 7.x |
| | Tailwind CSS | 3.x |
| | React Router DOM | 7.x |
| | SignalR (@microsoft) | 10.x |
| | Recharts | 3.x |
| | ReactPDF | 4.x |
| | Lucide React | - |
| **Testing** | xUnit | v3 |
| | Moq | - |
| | FluentAssertions | - |
| | Vitest + Testing Library | - |

---

## Modulos y Funcionalidades

### Gestion de Pacientes
- Registro completo con datos personales, tipo de sangre, EPS, alergias
- Historial clinico electronico con evolucion del paciente
- Carga y gestion de documentos clinicos (PDF, imagenes) via Cloudinary
- Alergias y contraindicaciones visibles en todo el flujo de atencion

### Agenda y Citas
- Agendamiento dinamico con validacion de disponibilidad cruzada (terapeuta + sala)
- Calendario interactivo con vista por terapeuta y sala
- Bloqueo automatico de horarios para evitar dobles reservas
- Soporte para reprogramacion y cancelacion con registro de auditoria
- Lista de espera diagnostica con asignacion automatica de terapeutas

### Gestion de Terapeutas
- Perfiles profesionales con especialidades asociadas
- Configuracion de horarios de disponibilidad por terapeuta
- Asignacion de citas basada en competencias y disponibilidad
- Vista de agenda personal para cada terapeuta

### Planes de Tratamiento y Pagos
- Creacion de planes multi-sesion con tipos de terapia configurables
- Asignacion de recursos (salas, equipos) por sesion
- Registro de progreso por sesion con notas clinicas
- Modulo de pagos con historial de transacciones
- Estados de pago visibles en tiempo real

### Administracion de Recursos
- Gestion de salas con capacidad y equipamiento
- Control de recursos terapeuticos (equipos, materiales)
- Asignacion inteligente de recursos a sesiones
- Especialidades y tipos de terapia configurables

### Reportes y Dashboard
- Dashboard ejecutivo con indicadores clave (citas hoy, pacientes activos, ingresos)
- Reportes de productividad por terapeuta
- Historial de pagos y facturacion

### Roles y Permisos

| Rol | Acceso |
|-----|--------|
| **Admin** | Gestion completa del sistema |
| **Fisioterapeuta** | Agenda personal, pacientes, sesiones, planes |
| **Recepcionista** | Pacientes, citas, pagos, dashboard |
| **Paciente** | Portal de autogestion (citas, historial, documentos) |

### Notificaciones en Tiempo Real
- Alertas via SignalR para eventos del sistema
- Notificaciones de nuevas citas y cambios de estado
- Actualizacion en vivo del dashboard

---

## Modelo de Datos

### Entidades Principales (35+)

**Personas:** Persona > Paciente, Fisioterapeuta, Recepcionista, Administrador
**Citas:** Cita > Cita_Recursos, Diagnostico, Sesion, PlanTratamiento
**Pagos:** TransaccionPago
**Clinico:** Historial_Alergias, DocumentosClinicosPaciente, ListaEsperaDiagnostico
**Configuracion:** Especialidad, Sala, RecursoTerapia, TiposTerapia, TipoCita, Rol
**Seguridad:** Usuario

### Capas del Backend

| Capa | Contenido |
|------|-----------|
| **FisioTrackWeb.Api** | Controllers, Program.cs, appsettings, Middleware |
| **FisioTrackWeb.Application** | UseCases, DTOs, AutoMapper, Validation, Services |
| **FisioTrackWeb.Infrastructure** | EF Core DbContext, Repositories, Migrations, SignalR Hubs, JWT, Cloudinary |
| **FisioTrackWeb.Domain** | Entities, Enums, Repository Interfaces, Service Ports |

---

## Estructura del Proyecto

`
physiocare-clinic/
+-- backend/
|   +-- FisioTrackWeb.sln
|   +-- Dockerfile
|   +-- FisioTrackWeb.Api/              Punto de entrada de la API
|   |   +-- Controllers/                20 controladores REST
|   |   +-- Program.cs                  Configuracion y middleware
|   |   +-- appsettings.json            Configuracion multi-entorno
|   +-- FisioTrackWeb.Application/      Capa de aplicacion
|   |   +-- UseCases/                   Casos de uso por modulo
|   |   +-- DTOs/                       Objetos de transferencia
|   |   +-- Services/                   Servicios de aplicacion
|   |   +-- Mappings/                   Perfiles de AutoMapper
|   +-- FisioTrackWeb.Domain/           Capa de dominio
|   |   +-- Entities/                   Entidades del negocio
|   |   +-- Enums/                      Enumeraciones
|   |   +-- Common/                     Clases base (AuditableEntity)
|   |   +-- Ports/                      Interfaces de repositorios
|   +-- FisioTrackWeb.Infrastructure/   Capa de infraestructura
|   |   +-- Data/                       DbContext y configuraciones EF
|   |   +-- Repositories/               Implementaciones de repositorios
|   |   +-- Services/                   JWT, Email, Cloudinary, SignalR
|   |   +-- Migrations/                 Migraciones de base de datos
|   |   +-- Hubs/                       SignalR hubs
|   +-- FisioTrackWeb.Test/             Pruebas unitarias (xUnit)
|       +-- UnitTests/
|       |   +-- Controllers/            Tests de controladores
|       |   +-- UseCases/               Tests de casos de uso
|       |   +-- Services/               Tests de servicios
|       |   +-- DTOs/                   Tests de DTOs
|       +-- Fixtures/                   Fixtures para tests
|
+-- frontend/
    +-- src/
    |   +-- components/                 Componentes reutilizables
    |   |   +-- ui/                     Sistema de diseno (Badge, Spinner)
    |   |   +-- paciente/               Componentes del modulo paciente
    |   |   +-- pagos/                  Componentes de pagos
    |   +-- pages/                      Paginas de la aplicacion
    |   |   +-- auth/                   Login
    |   |   +-- dashboard/              Dashboard ejecutivo
    |   |   +-- pacientes/              CRUD pacientes
    |   |   +-- citas/                  Gestion de citas
    |   |   +-- agenda/                 Calendario
    |   |   +-- planes/                 Planes de tratamiento
    |   |   +-- pagos/                  Modulo de pagos
    |   |   +-- paciente/               Portal del paciente
    |   |   +-- administracion/         Configuracion del sistema
    |   +-- services/                   Capa de servicios API
    |   +-- hooks/                      Custom hooks
    |   +-- context/                    Contextos de React
    |   +-- lib/                        Utilidades (roles, signalr)
    |   +-- layouts/                    Layouts de la aplicacion
    +-- package.json
    +-- vite.config.js
    +-- tailwind.config.js
    +-- eslint.config.js
`

---

## Autenticacion y Roles

El sistema implementa autenticacion **JWT**:

1. **Login:** POST /api/Usuarios/login - devuelve token JWT firmado
2. **Almacenamiento:** Token en localStorage con verificacion de expiracion
3. **Peticiones:** Header Authorization: Bearer <token> en cada request
4. **Autorizacion:** Middleware de ASP.NET Core valida el token en endpoints protegidos
5. **Frontend:** PrivateRoute + RoleGuard protegen las rutas segun el rol

---

## Empezando

### Requisitos
- .NET 8 SDK
- Node.js 18+
- PostgreSQL 14+

### Backend

`ash
git clone https://github.com/Keiner-2006/physiocare-clinic.git
cd physiocare-clinic/backend
# Edita FisioTrackWeb.Api/appsettings.json con tu connection string
dotnet ef database update --project FisioTrackWeb.Infrastructure
dotnet run --project FisioTrackWeb.Api
`

### Frontend

`ash
cd physiocare-clinic/frontend
npm install
# Crea .env con: VITE_API_BASE_URL=http://localhost:5000/api
npm run dev
`

---

## API Endpoints

La API expone **20 controladores REST**:

| Modulo | Endpoint |
|--------|----------|
| Pacientes | /api/Pacientes |
| Citas | /api/Citas |
| Fisioterapeutas | /api/Fisioterapeutas |
| Recepcionistas | /api/Recepcionistas |
| Pagos | /api/Pagos |
| Planes Tratamiento | /api/PlanesTratamiento |
| Sesiones | /api/Sesiones |
| Diagnostico | /api/Diagnostico |
| Especialidades | /api/Especialidades |
| Salas | /api/Salas |
| Recursos | /api/Recursos |
| Usuarios | /api/Usuarios |
| Disponibilidad | /api/Disponibilidad |
| Documentos | /api/Documentos |

Documentacion interactiva en /swagger en modo desarrollo.

---

## Testing

### Backend (xUnit + Moq)
`ash
cd backend
dotnet test
`
150+ tests: controladores, casos de uso, servicios, DTOs. Moq + FluentAssertions + Coverlet.

### Frontend (Vitest + Testing Library)
`ash
cd frontend
npm test
`
Tests de componentes, servicios, hooks y utilidades.

---

## Despliegue

### Docker
`ash
cd backend
docker build -t physiocare-api .
docker run -p 8080:8080 physiocare-api
`

### Frontend
`ash
cd frontend
npm run build
# dist/ listo para deploy (Vercel soportado)
`

---

## Licencia

MIT 2025-2026 Keiner-2006