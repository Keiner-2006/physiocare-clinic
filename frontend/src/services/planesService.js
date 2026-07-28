import { apiJson } from "./api";

/**
 * Servicio para gestionar Planes de Tratamiento
 * Endpoints: /api/PlanesTratamiento
 * 
 * Campos del backend:
 * - fisioterapeutaResponsableId: ID del fisioterapeuta responsable
 * - esCasoComplejo: Boolean para casos complejos
 * - esMultidisciplinario: Boolean para tratamiento multidisciplinario
 */

export const planesService = {
    /**
     * Crea un nuevo plan de tratamiento
     * @param {object} data - Datos del plan
     */
    create: (data) => apiJson("/api/PlanesTratamiento", {
        method: "POST",
        body: data
    }),

    /**
     * Actualiza un plan de tratamiento
     * @param {number} id - ID del plan
     * @param {object} data - Datos a actualizar
     */
    update: (id, data) => apiJson(`/api/PlanesTratamiento/${id}`, {
        method: "PUT",
        body: data
    }),

    /**
     * Cierra un plan de tratamiento
     * @param {number} id - ID del plan
     */
    cerrar: (id) => apiJson(`/api/PlanesTratamiento/${id}/cerrar`, {
        method: "PUT"
    }),

    /**
     * Obtiene planes que requieren reevaluación
     */
    getReevaluacion: () => apiJson("/api/PlanesTratamiento/reevaluacion"),

    /**
     * Obtiene planes por fisioterapeuta responsable
     * @param {number} fisioterapeutaId - ID del fisioterapeuta
     */
    getByFisioterapeuta: (fisioterapeutaId) =>
        apiJson(`/api/PlanesTratamiento/fisioterapeuta/${fisioterapeutaId}`),

    /**
     * Obtiene planes por paciente
     * @param {number} pacienteId - ID del paciente
     */
    getByPaciente: (pacienteId) =>
        apiJson(`/api/PlanesTratamiento/paciente/${pacienteId}`),

    /**
     * Obtiene todos los planes (para admin)
     */
    getAll: () => apiJson("/api/PlanesTratamiento"),
};

// Aliases para compatibilidad con código existente
export const planesServiceLegacy = {
    create: planesService.create,
    getByPaciente: planesService.getByPaciente,
};
