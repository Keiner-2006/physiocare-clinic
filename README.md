# PhysioCare Clinic

[![.NET](https://img.shields.io/badge/.NET-8.0-512bd4.svg)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18.0-61dafb.svg)](https://react.dev/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-3.0-38b2ac.svg)](https://tailwindcss.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Sistema de gestión integral para clínicas de fisioterapia. Backend robusto con .NET 8 + frontend moderno con React 18.

## Estructura

physiocare-clinic/
├── backend/          # API REST .NET 8 (Clean Architecture)
│   ├── FisioTrackWeb.Api
│   ├── FisioTrackWeb.Application
│   ├── FisioTrackWeb.Domain
│   └── FisioTrackWeb.Infrastructure
└── frontend/         # App React 18 + Vite + Tailwind CSS
    └── src/

## Características

- Gestión de pacientes con historial clínico
- Agendamiento dinámico de citas
- Planes de tratamiento multi-sesión
- Documentos clínicos (PDF, imágenes)
- Control de acceso por roles (Admin, Terapeuta, Recepcionista)
- Dashboard con vista diaria de citas
- Calendario interactivo de terapeutas
- Diseño responsive

## Stack

| Capa | Tecnología |
|------|-----------|
| Backend | .NET 8, EF Core, SQL Server, JWT |
| Frontend | React 18, Vite, Tailwind CSS, Axios |

## Licencia

MIT
