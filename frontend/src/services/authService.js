import { apiJson, setToken, clearSession } from "./api";

export const authService = {
    login: async ({ email, password }) => {
        const data = await apiJson("/api/Usuarios/login", {
            method: "POST",
            body: { email, password },
        });
        return data; // { token, rolId, personaId }
    },

    logout: () => {
        clearSession();
    },
};
