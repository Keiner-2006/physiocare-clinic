import { apiJson } from "./api";

/**
 * Servicio específico para obtener datos del perfil del paciente
 * Utiliza personaId del token JWT para obtener información personalizada
 */
export const pacienteProfileService = {
  /**
   * Obtiene el perfil completo del paciente actual
   * @param {number} pacienteId - ID del paciente (personaId del token)
   */
  getPerfilCompleto: (pacienteId) =>
    apiJson(`/api/Pacientes/${pacienteId}`),

  /**
   * Obtiene citas del paciente
   */
  getCitas: (pacienteId) =>
    apiJson(`/api/Pacientes/${pacienteId}/citas`),

  /**
   * Obtiene planes de tratamiento del paciente
   */
  getPlanes: (pacienteId) =>
    apiJson(`/api/PlanesTratamiento/paciente/${pacienteId}`),

  /**
   * Obtiene sesiones de un plan específico
   */
  getSesiones: (planId) =>
    apiJson(`/api/Sesiones/plan/${planId}`),

  /**
   * Obtiene documentos clínicos del paciente
   */
  getDocumentos: (pacienteId) =>
    apiJson(`/api/Pacientes/${pacienteId}/documentos`),

  /**
   * Actualiza información del perfil del paciente
   */
  actualizarPerfil: (pacienteId, data) =>
    apiJson(`/api/Pacientes/${pacienteId}`, {
      method: "PUT",
      body: data,
    }),
};
