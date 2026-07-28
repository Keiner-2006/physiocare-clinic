import { apiJson } from "./api";

/**
 * Servicio para gestionar sesiones de tratamiento
 * Endpoints: /api/Sesiones
 */

export const sesionesService = {
  /**
   * Obtiene sesiones por plan de tratamiento
   * @param {number} planId - ID del plan de tratamiento
   */
  getByPlan: async (planId) => {
    try {
      return await apiJson(`/api/Sesiones/plan/${planId}`);
    } catch (error) {
      console.warn(`Error obteniendo sesiones del plan ${planId}:`, error);
      return [];
    }
  },

  /**
   * Crea una nueva sesión (IMPORTANTE: salaId es OBLIGATORIO)
   * @param {object} data - Datos de la sesión
   */
  create: (data) => {
    if (!data.salaId) {
      throw new Error("El campo salaId es obligatorio para crear una sesión");
    }

    return apiJson("/api/Sesiones", {
      method: "POST",
      body: data,
    });
  },

  /**
   * Actualiza una sesión existente
   * @param {number} id - ID de la sesión
   * @param {object} data - Datos a actualizar
   */
  update: (id, data) =>
    apiJson(`/api/Sesiones/${id}`, {
      method: "PUT",
      body: data,
    }),

  /**
   * Finaliza una sesión de fisioterapia
   * @param {number} id - ID de la sesión
   * @param {object} data - Datos de FinalizacionSesionDto
   */
  finalize: (id, data) =>
    apiJson(`/api/Sesiones/${id}/finalizar`, {
      method: "PUT",
      body: data,
    }),

  /**
   * Finaliza una sesión con códigos de facturación (CIE-10 y procedimiento)
   * @param {number} id - ID de la sesión
   * @param {object} data - Datos de FinalizacionSesionDto
   */
  finalizeWithCodes: (id, data) =>
    apiJson(`/api/Sesiones/${id}/finalizar`, {
      method: "PUT",
      body: {
        notasSesion: data.notasSesion,
        progresoRealizado: data.progresoRealizado,
        recomendaciones: data.recomendaciones,
        realizada: data.realizada,
        recursosUtilizados: data.recursosUtilizados || [],
        codigoCie10: data.codigoCie10 || null,
        codigoProcedimiento: data.codigoProcedimiento || null
      },
    }),

  /**
   * Obtiene los recursos utilizados en una sesión
   * @param {number} sesionId - ID de la sesión
   */
  getRecursos: (sesionId) => apiJson(`/api/Sesiones/${sesionId}/recursos`),

  /**
   * Agrega un recurso a una sesión
   * @param {number} sesionId - ID de la sesión
   * @param {object} data - Datos del recurso
   */
  addRecurso: (sesionId, data) =>
    apiJson(`/api/Sesiones/${sesionId}/recursos`, {
      method: "POST",
      body: data,
    }),
};
