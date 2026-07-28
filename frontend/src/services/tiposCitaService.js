import { apiJson } from "./api";
import { TIPOS_CITA_MOCK } from "@/lib/tiposCita";

/**
 * Servicio para gestionar los tipos de cita
 * Endpoints: /api/TiposCita
 */

export const tiposCitaService = {
  /**
   * Obtiene todos los tipos de cita disponibles
   */
  getAll: async () => {
    try {
      return await apiJson("/api/TiposCita");
    } catch (error) {
      console.warn("Error obteniendo tipos de cita del backend, usando mock:", error);
      return TIPOS_CITA_MOCK;
    }
  },

  /**
   * Obtiene un tipo de cita específico por ID
   * @param {number} id - ID del tipo de cita
   */
  getById: async (id) => {
    try {
      return await apiJson(`/api/TiposCita/${id}`);
    } catch (error) {
      console.warn(`Error obteniendo tipo de cita ${id}, usando mock:`, error);
      return TIPOS_CITA_MOCK.find(t => t.id === id);
    }
  },

  /**
   * Crea un nuevo tipo de cita (Admin solo)
   * @param {object} data - Datos del tipo de cita
   */
  create: (data) =>
    apiJson("/api/TiposCita", {
      method: "POST",
      body: data,
    }),

  /**
   * Actualiza un tipo de cita existente (Admin solo)
   * @param {number} id - ID del tipo de cita
   * @param {object} data - Datos actualizados
   */
  update: (id, data) =>
    apiJson(`/api/TiposCita/${id}`, {
      method: "PUT",
      body: data,
    }),

  /**
   * Desactiva un tipo de cita (Admin solo)
   */
  delete: (id) =>
    apiJson(`/api/TiposCita/${id}`, {
      method: "DELETE",
    }),
};
