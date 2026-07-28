import { apiJson, apiFetch } from "./api";

/**
 * Servicio para gestionar los recursos de la clínica
 * Equipos y materiales usados en terapias
 * 
 * Tipos de recurso (enum TipoRecurso):
 * - CONSUMIBLE = 1: Materiales de un solo uso (guantes, gel, vendas)
 * - EQUIPO = 2: Equipos genéricos
 * - CAMILLA = 3: Camillas de tratamiento
 * - MAQUINA = 4: Equipos electrónicos (láseres, electroterapia, ultrasonido)
 * - MOBILIARIO = 5: Sillas, mesas, separadores
 * - INSTRUMENTO = 6: Instrumentos pequeños (bandas, pelotas, pesas)
 * - OTRO = 7: Para recursos que no encajen en las categorías anteriores
 */
export const recursosService = {
    /**
     * Obtener todos los recursos
     */
    getAll: () => apiJson("/api/Recursos"),

    /**
     * Obtener recursos por tipo
     * @param {string} tipo - "CONSUMIBLE", "EQUIPO", "CAMILLA", "MAQUINA", "MOBILIARIO", "INSTRUMENTO", "OTRO"
     */
    getByTipo: (tipo) => apiJson(`/api/Recursos?tipo=${tipo}`),

    getConsumibles: () => apiJson("/api/Recursos?tipo=CONSUMIBLE"),
    getEquipos: () => apiJson("/api/Recursos?tipo=EQUIPO"),
    getCamas: () => apiJson("/api/Recursos?tipo=CAMILLA"),
    getMaquinas: () => apiJson("/api/Recursos?tipo=MAQUINA"),
    getMobiliario: () => apiJson("/api/Recursos?tipo=MOBILIARIO"),
    getInstrumentos: () => apiJson("/api/Recursos?tipo=INSTRUMENTO"),

    /**
     * Crear un nuevo recurso (solo admin)
     */
    create: (data) => apiJson("/api/Recursos", { method: "POST", body: data }),

    /**
     * Actualizar un recurso existente
     */
    update: (id, data) => apiJson(`/api/Recursos/${id}`, { method: "PUT", body: data }),

    /**
     * Obtener recursos planificados de una cita
     */
    getRecursosByCita: (citaId) => apiJson(`/api/Citas/${citaId}/recursos`),

    /**
     * Agregar recurso planificado a una cita
     */
    agregarRecursoACita: (citaId, data) => apiJson(`/api/Citas/${citaId}/recursos`, { method: "POST", body: data }),

    /**
     * Eliminar recurso planificado de una cita
     */
    eliminarRecursoDeCita: (citaId, recursoId) => apiJson(`/api/Citas/${citaId}/recursos/${recursoId}`, { method: "DELETE" }),

    /**
     * Obtener recursos utilizados en una sesión
     */
    getRecursosBySesion: (sesionId) => apiJson(`/api/Sesiones/${sesionId}/recursos`),

    /**
     * Registrar recurso utilizado en una sesión
     */
    registrarRecursoSesion: (sesionId, data) => apiJson(`/api/Sesiones/${sesionId}/recursos`, { method: "POST", body: data }),
};
