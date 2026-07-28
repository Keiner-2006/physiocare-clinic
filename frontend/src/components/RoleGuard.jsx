import { Navigate } from "react-router-dom";
import { useAuth } from "@/hooks/useAuth";

/**
 * Guard para proteger rutas basado en roles o permisos específicos
 * 
 * @param {array} roles - Lista de roles permitidos (ID numérico)
 * @param {array} permissions - Lista de funciones de permiso a verificar
 * @param {JSX} children - Componente a renderizar si tiene acceso
 * @param {string} fallback - Ruta a redirigir si no tiene acceso
 */
export default function RoleGuard({ 
  roles = [], 
  permissions = [],
  children,
  fallback = "/app/dashboard"
}) {
  const { user } = useAuth();

  // Si no hay usuario en el contexto, intentar obtener de localStorage
  const userRole = user?.rolId ?? parseInt(localStorage.getItem("rol"), 10);
  const token = localStorage.getItem("token");

  // Si no hay token o usuario autenticado, redirigir al login
  if (!token || !userRole) {
    return <Navigate to="/login" replace />;
  }

  // Verificar si el rol está permitido para esta ruta
  if (roles.length > 0 && !roles.includes(userRole)) {
    return <Navigate to={fallback} replace />;
  }

  // Verificar permisos específicos si se proporcionaron
  if (permissions.length > 0) {
    const tienePermiso = permissions.some(permissionFunc => {
      if (typeof permissionFunc === 'function') {
        return permissionFunc(userRole);
      }
      return false;
    });

    if (!tienePermiso) {
      return <Navigate to={fallback} replace />;
    }
  }

  return children;
}
