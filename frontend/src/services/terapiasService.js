/**
 * Servicio para gestionar Tipos de Terapia
 * Endpoints del backend: /api/TiposTerapia
 */
import { apiJson } from "./api";

export const terapiasService = {
    /**
     * Obtener todos los tipos de terapia
     */
    getAll: () => apiJson("/api/TiposTerapia"),

    /**
     * Crear un nuevo tipo de terapia (solo admin)
     * @param {Object} data - { nombreTerapia, descripcion, duracion_Estandar, materiales_Fijos }
     */
    create: (data) => apiJson("/api/TiposTerapia", { method: "POST", body: data }),

    /**
     * Actualizar un tipo de terapia (solo admin)
     * @param {number} id - ID del tipo de terapia
     * @param {Object} data - { nombreTerapia, descripcion, duracion_Estandar, materiales_Fijos }
     */
    update: (id, data) => apiJson(`/api/TiposTerapia/${id}`, { method: "PUT", body: data }),
};

export default terapiasService;
