import { apiJson } from "./api";

/**
 * Servicio para gestionar salas de la clínica
 * Endpoints: /api/Salas
 */

export const salasService = {
  /**
   * Obtiene todas las salas disponibles
   */
  getAll: async () => {
    try {
      return await apiJson("/api/Salas");
    } catch (error) {
      console.warn("Error obteniendo salas:", error);
      return [];
    }
  },

  /**
   * Obtiene una sala específica por ID
   * @param {number} id - ID de la sala
   */
  getById: (id) =>
    apiJson(`/api/Salas/${id}`),

  /**
   * Obtiene salas filtradas por estado (Filtrado en cliente para mayor fiabilidad)
   * @param {string} estado - Estado de la sala (Ej: "Disponible", "Mantenimiento", "Ocupada")
   */
  getByEstado: async (estado = "Disponible") => {
    try {
      const todas = await apiJson("/api/Salas");
      if (!Array.isArray(todas)) return [];
      // Filtrar por el estado solicitado
      return todas.filter(s => s.estado === estado);
    } catch (error) {
      console.warn(`Error obteniendo salas con estado ${estado}:`, error);
      return [];
    }
  },

  /**
   * Crea una nueva sala (Admin)
   * @param {object} data - Datos de la sala
   *   - nombre: string
   *   - tipo: string
   *   - estado: string
   *   - ubicacion: string (opcional)
   */
  create: (data) =>
    apiJson("/api/Salas", {
      method: "POST",
      body: data,
    }),

  /**
   * Actualiza una sala existente
   * @param {number} id - ID de la sala
   * @param {object} data - Datos a actualizar
   */
  update: (id, data) =>
    apiJson(`/api/Salas/${id}`, {
      method: "PUT",
      body: data,
    }),

  /**
   * Elimina una sala
   * @param {number} id - ID de la sala
   */
  delete: (id) =>
    apiJson(`/api/Salas/${id}`, {
      method: "DELETE",
    }),
};
