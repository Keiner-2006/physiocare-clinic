import { apiJson } from "./api";

/**
 * Servicio para gestionar citas
   * Endpoints: /api/Citas
 */

export const citasService = {
  /**
   * Obtiene todas las citas
   */
  getAll: () => apiJson("/api/Citas"),

  /**
   * Obtiene una cita específica por ID
   * @param {number} id - ID de la cita
   */
  getById: (id) => apiJson(`/api/Citas/${id}`),

  /**
   * Crea una nueva cita
   * @param {object} data - Datos de la cita (CreateCitaDto)
   */
  create: (data) =>
    apiJson("/api/Citas", { method: "POST", body: data }),

  /**
   * Cancela una cita (usa PATCH status con estadoCitaId=3)
   * @param {number} id - ID de la cita
   * @param {string} motivoCancelacion - Motivo de cancelación
   */
  cancel: (id, motivoCancelacion) =>
    apiJson(`/api/Citas/${id}/status`, {
      method: "PATCH",
      body: { estadoCitaId: 3, motivoCancelacion }
    }),

  /**
   * Actualiza el estado de una cita
   * @param {number} id - ID de la cita
   * @param {number} estadoCitaId - ID del nuevo estado (1: Pendiente, 2: Realizada, 3: Cancelada)
   * @param {string|null} motivoCancelacion - Motivo si el estado es cancelada
   */
  updateStatus: (id, estadoCitaId, motivoCancelacion = null) =>
    apiJson(`/api/Citas/${id}/status`, {
      method: "PATCH",
      body: { estadoCitaId, motivoCancelacion }
    }),
};
