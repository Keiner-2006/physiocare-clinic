import { apiJson } from "./api";

/**
 * Servicio para gestionar diagnósticos de pacientes
 * Endpoints: /api/Diagnostico
 * 
 * Flujo:
 * 1. Crear diagnóstico PRESUNTIVO (inicial)
 * 2. Confirmar diagnóstico con evidencia y código CIE-10
 */

export const diagnosticoService = {
    /**
     * Crea un diagnóstico PRESUNTIVO
     * @param {object} data - Datos del diagnóstico
     */
    createPresuntivo: (data) => apiJson("/api/Diagnostico", {
        method: "POST",
        body: data
    }),

    /**
     * Confirma un diagnóstico con evidencia y código CIE-10
     * @param {object} data - Datos de confirmación
     */
    confirmar: (data) => apiJson("/api/Diagnostico/confirmar", {
        method: "PUT",
        body: data
    }),

    /**
     * Obtiene todos los diagnósticos de un paciente
     * @param {number} pacienteId - ID del paciente
     */
    getByPaciente: (pacienteId) => apiJson(`/api/Diagnostico/paciente/${pacienteId}`),

    /**
     * Obtiene el último diagnóstico del paciente
     * @param {number} pacienteId - ID del paciente
     */
    getUltimo: (pacienteId) => apiJson(`/api/Diagnostico/paciente/${pacienteId}/ultimo`),
};
