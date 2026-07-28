import { createContext, useState, useCallback } from "react";
import { authService } from "@/services/authService";
import { ROLES } from "@/lib/roles";

export const AuthContext = createContext(null);

// Rutas por defecto según el rol del usuario
const ROLE_ROUTES = {
    [ROLES.ADMIN]: "/app/dashboard",
    [ROLES.FISIO]: "/app/dashboard",
    [ROLES.RECEPCIONISTA]: "/app/dashboard",
    [ROLES.PACIENTE]: "/app/paciente/dashboard",
};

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
        const usuarioId = localStorage.getItem("usuarioId");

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
                        localStorage.removeItem("usuarioId");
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
            usuarioId: usuarioId ? parseInt(usuarioId, 10) : null,
        };
    } catch {
        return null;
    }
}

export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => checkAuthentication());

    const login = useCallback(async (credentials) => {
        const data = await authService.login(credentials);
        // El backend puede devolver 'id' o 'usuarioId' para el identificador de la cuenta
        const uId = data.usuarioId || data.id || data.personaId;

        const userData = {
            token: data.token,
            rolId: data.rolId,
            personaId: data.personaId,
            usuarioId: uId,
        };

        localStorage.setItem("token", data.token);
        localStorage.setItem("rol", String(data.rolId));
        localStorage.setItem("personaId", String(data.personaId));
        localStorage.setItem("usuarioId", String(uId));

        setUser(userData);
        return userData;
    }, []);

    const logout = useCallback(() => {
        localStorage.clear();
        setUser(null);
    }, []);

    const value = {
        user,
        isAuthenticated: !!user && !!user.token,
        isAdmin: user?.rolId === ROLES.ADMIN,
        isFisio: user?.rolId === ROLES.FISIO || user?.rolId === ROLES.ADMIN,
        isRecepcionista: user?.rolId === ROLES.RECEPCIONISTA,
        isPaciente: user?.rolId === ROLES.PACIENTE,
        getDefaultRoute: () => getDefaultRoute(user?.rolId),
        login,
        logout,
    };

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
