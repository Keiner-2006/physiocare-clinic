import { Outlet, Navigate, useLocation } from "react-router-dom";
import { ROLES } from "@/lib/roles";

// Rutas por defecto según el rol del usuario
const ROLE_ROUTES = {
    [ROLES.ADMIN]: "/app/dashboard",
    [ROLES.FISIO]: "/app/dashboard",
    [ROLES.RECEPCIONISTA]: "/app/dashboard",
    [ROLES.PACIENTE]: "/app/paciente/dashboard",
};

// Rutas que requieren rol de Admin
const ADMIN_ONLY_ROUTES = [
    "/app/fisioterapeutas",
    "/app/especialidades",
    "/app/agenda",
    "/app/reportes",
    "/app/recursos",
    "/app/terapias",
];

// Rutas que requieren rol de Admin o Fisio
const FISIO_ADMIN_ROUTES = [
    "/app/dashboard",
    "/app/pacientes",
    "/app/citas",
    "/app/planes",
    "/app/mi-agenda",
    "/app/upload",
];

// Función para obtener la ruta por defecto según el rol
function getDefaultRoute(rolId) {
    return ROLE_ROUTES[rolId] || "/dashboard";
}

// Función helper más robusta para verificar autenticación
function checkAuthentication() {
    try {
        const token = localStorage.getItem("token");
        const rolId = localStorage.getItem("rol");
        const personaId = localStorage.getItem("personaId");

        if (!token || !rolId) {
            return null;
        }

        // Verificar si el token JWT ha expirado
        try {
            const [, payloadB64] = token.split(".");
            if (payloadB64) {
                const payload = JSON.parse(atob(payloadB64.replace(/-/g, "+").replace(/_/g, "/")));
                if (payload?.exp) {
                    const nowSec = Math.floor(Date.now() / 1000);
                    if (payload.exp < nowSec) {
                        // Token expirado, limpiar storage
                        localStorage.removeItem("token");
                        localStorage.removeItem("rol");
                        localStorage.removeItem("personaId");
                        return null;
                    }
                }
            }
        } catch (e) {
            // Si no se puede parsear el token, asumimos que es válido
            // ya que el backend validará
        }

        return {
            token,
            rolId: parseInt(rolId, 10),
            personaId: personaId ? parseInt(personaId, 10) : null,
        };
    } catch {
        return null;
    }
}

export default function PrivateRoute({ allowPatient = false }) {
    const location = useLocation();
    const user = checkAuthentication();

    // Si no está autenticado, redirigir a login
    if (!user || !user.token) {
        return <Navigate to="/login" replace />;
    }

    // Si allowPatient es true, solo permitir acceso a pacientes
    if (allowPatient) {
        if (user.rolId !== ROLES.PACIENTE) {
            // Si no es paciente, redirigir a su dashboard correspondiente
            const defaultRoute = getDefaultRoute(user.rolId);
            return <Navigate to={defaultRoute} replace />;
        }
        return <Outlet />;
    }

    // Obtener la ruta por defecto según el rol
    const defaultRoute = getDefaultRoute(user.rolId);

    // Si es paciente, redirigir a su propia sección
    if (user.rolId === ROLES.PACIENTE) {
        return <Navigate to="/app/paciente/dashboard" replace />;
    }

    // Si está en la ruta raíz "/", redirigir según el rol
    if (location.pathname === "/") {
        return <Navigate to={defaultRoute} replace />;
    }

    // Verificar acceso a rutas de admin
    const isAdminRoute = ADMIN_ONLY_ROUTES.some(route => location.pathname.startsWith(route));
    if (isAdminRoute && user.rolId !== ROLES.ADMIN) {
        return <Navigate to={defaultRoute} replace />;
    }

    // Verificar acceso a rutas de fisioterapeuta
    const isFisioAdminRoute = FISIO_ADMIN_ROUTES.some(route => location.pathname.startsWith(route));
    if (isFisioAdminRoute &&
        user.rolId !== ROLES.ADMIN &&
        user.rolId !== ROLES.FISIO &&
        user.rolId !== ROLES.RECEPCIONISTA) {
        return <Navigate to={defaultRoute} replace />;
    }

    return <Outlet />;
}
