import { apiJson } from "./api";

/**
 * Servicio para gestionar la lista de espera de diagnóstico
 * Base URL: /api/ListaEsperaDiagnostico
 *
 * DTOs de retorno (ListaEsperaDiagnosticoDto):
 * {
 *   id, pacienteId, paciente (objeto),
 *   fechaRegistro, prioridad, notas, estado,
 *   fisioterapeutaAsignadoId, fisioterapeutaAsignadoNombre, fechaAsignacion
 * }
 *
 * Estados posibles: "Pendiente" | "EnEspera" | "Asignado"
 */

const BASE = "/api/ListaEsperaDiagnostico";

export const listaEsperaService = {
  /**
   * Obtiene todos los pacientes en lista de espera
   */
  getAll: async () => {
    try {
      return await apiJson(BASE);
    } catch (error) {
      console.warn("Error obteniendo lista de espera:", error);
      return [];
    }
  },

  /**
   * Obtiene un registro específico de la lista de espera
   * @param {number} id - ID del registro
   */
  getById: (id) => apiJson(`${BASE}/${id}`),

  /**
   * Obtiene entradas filtradas por estado
   * @param {"Pendiente"|"EnEspera"|"Asignado"} estado
   */
  getByEstado: (estado) => apiJson(`${BASE}/estado/${estado}`),

  /**
   * Agrega un paciente a la lista de espera
   * @param {{ pacienteId: number, prioridad: number, notas?: string }} data
   */
  agregarPaciente: (data) =>
    apiJson(BASE, {
      method: "POST",
      body: {
        pacienteId: data.pacienteId,
        prioridad: data.prioridad ?? 1,
        notas: data.notas || null,
      },
    }),

  /**
   * Asigna un fisioterapeuta a un paciente en lista de espera
   * PUT /api/ListaEsperaDiagnostico/{id}/asignar
   * @param {number} id - ID del registro en lista de espera
   * @param {number} fisioterapeutaId - ID del fisioterapeuta
   */
  asignarFisioterapeuta: (id, fisioterapeutaId) =>
    apiJson(`${BASE}/${id}/asignar`, {
      method: "PUT",
      body: { fisioterapeutaId },
    }),

  /**
   * Elimina (remueve) un paciente de la lista de espera
   * DELETE /api/ListaEsperaDiagnostico/{id}
   * @param {number} id
   */
  remover: (id) =>
    apiJson(`${BASE}/${id}`, {
      method: "DELETE",
    }),
};
