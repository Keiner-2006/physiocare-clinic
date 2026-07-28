import { apiJson } from "./api";

/**
 * Servicio para gestionar recepcionistas
 */
export const recepcionistasService = {
    /**
     * Obtiene todos los recepcionistas
     */
    getAll: () => apiJson("/api/Recepcionistas"),

    /**
     * Crea un nuevo recepcionista
     */
    create: (data) =>
        apiJson("/api/Recepcionistas", {
            method: "POST",
            body: data,
        }),

    /**
     * Actualiza un recepcionista
     */
    update: (id, data) =>
        apiJson(`/api/Recepcionistas/${id}`, {
            method: "PUT",
            body: data,
        }),
};
