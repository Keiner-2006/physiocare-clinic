import { createBrowserRouter, RouterProvider, Navigate } from "react-router-dom";
import PrivateRoute from "@/components/PrivateRoute";
import RoleGuard from "@/components/RoleGuard";
import AppLayout from "@/layouts/AppLayout";
import AuthLayout from "@/layouts/AuthLayout";
import PacienteAppLayout from "@/layouts/PacienteAppLayout";
import { ROLES } from "@/lib/roles";

// Pages
import LoginPage from "@/pages/auth/LoginPage";
import DashboardPage from "@/pages/dashboard/DashboardPage";
import PacientesListPage from "@/pages/pacientes/PacientesListPage";
import PacienteCreatePage from "@/pages/pacientes/PacienteCreatePage";
import HistorialPage from "@/pages/pacientes/HistorialPage";
import DiagnosticarPage from "@/pages/pacientes/DiagnosticarPage";
import FisioterapeutasListPage from "@/pages/fisioterapeutas/FisioterapeutasListPage";
import FisioterapeutaCreatePage from "@/pages/fisioterapeutas/FisioterapeutaCreatePage";
import RecepcionistasListPage from "@/pages/recepcionistas/RecepcionistasListPage";
import RecepcionistaCreatePage from "@/pages/recepcionistas/RecepcionistaCreatePage";
import PagosPage from "@/pages/pagos/PagosPage";
import AgendaAdminPage from "@/pages/agenda/AgendaAdminPage";
import MiAgendaPage from "@/pages/agenda/MiAgendaPage";
import CitasPage from "@/pages/citas/CitasPage";
import PlanesListaPage from "@/pages/planes/PlanesListaPage";
import PlanesPage from "@/pages/planes/PlanesPage";
import ReportesPage from "@/pages/reportes/ReportesPage";
import DocumentUploadPage from "@/pages/DocumentUploadPage";

// Páginas de Recursos
import RecursosPage from "@/pages/recursos/RecursosPage";

// Páginas de Sesiones
import RegistrarSesionPage from "@/pages/sesiones/RegistrarSesionPage";

// Páginas de Especialidades
import EspecialidadesAdminPage from "@/pages/especialidades/EspecialidadesAdminPage";

// Páginas de Salas
import SalasAdminPage from "@/pages/salas/SalasAdminPage";

// Páginas de Diagnóstico y Lista de Espera (Módulos 1-3)
import ListaEsperaDiagnosticoPage from "@/pages/diagnostico/ListaEsperaDiagnosticoPage";
import TiposCitaPage from "@/pages/administracion/TiposCitaPage";
import TiposTerapiaPage from "@/pages/administracion/TiposTerapiaPage";

// Páginas de Terapias
import TerapiasPage from "@/pages/terapias/TerapiasPage";

// Páginas de Paciente
import PacienteDashboardPage from "@/pages/paciente/PacienteDashboardPage";
import MiInformacionPage from "@/pages/paciente/MiInformacionPage";
import MiHistorialPage from "@/pages/paciente/MiHistorialPage";
import MisCitasPage from "@/pages/paciente/MisCitasPage";
import MisTratamientosPage from "@/pages/paciente/MisTratamientosPage";
import MisSesionesPage from "@/pages/paciente/MisSesionesPage";
import MisDocumentosPage from "@/pages/paciente/MisDocumentosPage";

// Landing page
import Landing from "@/landing/Landing";

const router = createBrowserRouter([
  // Landing page pública - sin autenticación
  {
    path: "/",
    element: <Landing />
  },
  {
    path: "/login",
    element: <AuthLayout />,
    children: [
      { index: true, element: <LoginPage /> }
    ]
  },
  // Rutas privadas - Admin, Fisio, Recepcionista
  {
    path: "/app",
    element: <PrivateRoute />,
    children: [
      {
        element: <AppLayout />,
        children: [
          { index: true, element: <Navigate to="/app/dashboard" replace /> },
          { path: "dashboard", element: <DashboardPage /> },

          // Pacientes — roles [Admin, Fisio, Recepcionista]
          { path: "pacientes", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><PacientesListPage /></RoleGuard> },
          { path: "pacientes/nuevo", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.RECEPCIONISTA]}><PacienteCreatePage /></RoleGuard> },
          // Recepcionista puede ver historial para consultar datos del paciente (no diagnosticar)
          { path: "pacientes/historial/:pacienteId", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><HistorialPage /></RoleGuard> },
          { path: "pacientes/diagnosticar/:pacienteId", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO]}><DiagnosticarPage /></RoleGuard> },

          // Fisioterapeutas — solo admin [1]
          { path: "fisioterapeutas", element: <RoleGuard roles={[ROLES.ADMIN]}><FisioterapeutasListPage /></RoleGuard> },
          { path: "fisioterapeutas/nuevo", element: <RoleGuard roles={[ROLES.ADMIN]}><FisioterapeutaCreatePage /></RoleGuard> },

          // Recepcionistas — solo admin [1]
          { path: "recepcionistas", element: <RoleGuard roles={[ROLES.ADMIN]}><RecepcionistasListPage /></RoleGuard> },
          { path: "recepcionistas/nuevo", element: <RoleGuard roles={[ROLES.ADMIN]}><RecepcionistaCreatePage /></RoleGuard> },
          { path: "recepcionistas/editar/:id", element: <RoleGuard roles={[ROLES.ADMIN]}><RecepcionistaCreatePage /></RoleGuard> },

          { path: "especialidades", element: <RoleGuard roles={[ROLES.ADMIN]}><EspecialidadesAdminPage /></RoleGuard> },

          // Salas — solo admin [1]
          { path: "administracion/salas", element: <RoleGuard roles={[ROLES.ADMIN]}><SalasAdminPage /></RoleGuard> },

          // Diagnóstico y Lista de Espera — Recepcionista puede ver y agregar a lista de espera
          { path: "diagnostico/lista-espera", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><ListaEsperaDiagnosticoPage /></RoleGuard> },

          // Administración - Tipos de Cita y Terapia (Módulo 1)
          { path: "administracion/tipos-cita", element: <RoleGuard roles={[ROLES.ADMIN]}><TiposCitaPage /></RoleGuard> },
          { path: "administracion/tipos-terapias", element: <RoleGuard roles={[ROLES.ADMIN]}><TiposTerapiaPage /></RoleGuard> },

          // Agenda
          { path: "agenda", element: <RoleGuard roles={[ROLES.ADMIN]}><AgendaAdminPage /></RoleGuard> },
          { path: "mi-agenda", element: <RoleGuard roles={[ROLES.FISIO]}><MiAgendaPage /></RoleGuard> },

          // Citas — Admin, Fisio, Recepcionista
          { path: "citas", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><CitasPage /></RoleGuard> },

          // Pagos — Recepcionista también registra pagos en mostrador
          { path: "pagos", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><PagosPage /></RoleGuard> },

          // Planes — Recepcionista puede consultar (ver) planes activos del paciente
          { path: "planes", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><PlanesListaPage /></RoleGuard> },
          { path: "planes/crear", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO]}><PlanesPage /></RoleGuard> },

          // Sesiones — Recepcionista puede consultar evolución de sesiónes del paciente
          { path: "sesiones/registrar", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><RegistrarSesionPage /></RoleGuard> },

          // Upload — Recepcionista puede subir documentos del paciente (órdenes médicas, etc.)
          { path: "upload", element: <RoleGuard roles={[ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA]}><DocumentUploadPage /></RoleGuard> },
          { path: "reportes", element: <RoleGuard roles={[ROLES.ADMIN]}><ReportesPage /></RoleGuard> },
          { path: "recursos", element: <RoleGuard roles={[ROLES.ADMIN]}><RecursosPage /></RoleGuard> },
          { path: "terapias", element: <RoleGuard roles={[ROLES.ADMIN]}><TerapiasPage /></RoleGuard> },
        ]
      }
    ]
  },
  // Rutas privadas - Solo Pacientes
  {
    path: "/app/paciente",
    element: <PrivateRoute allowPatient={true} />,
    children: [
      {
        element: <PacienteAppLayout />,
        children: [
          { index: true, element: <Navigate to="/app/paciente/dashboard" replace /> },
          { path: "dashboard", element: <PacienteDashboardPage /> },
          { path: "informacion", element: <MiInformacionPage /> },
          { path: "historial", element: <MiHistorialPage /> },
          { path: "citas", element: <MisCitasPage /> },
          { path: "tratamientos", element: <MisTratamientosPage /> },
          { path: "sesiones", element: <MisSesionesPage /> },
          { path: "documentos", element: <MisDocumentosPage /> },
        ]
      }
    ]
  },
  { path: "*", element: <Navigate to="/login" replace /> }
]);

export default function App() {
  return <RouterProvider router={router} />;
}
