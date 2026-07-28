import { apiJson } from "./api";

export const fisioterapeutasService = {
    getAll: () => apiJson("/api/Fisioterapeutas"),
    getById: (id) => apiJson(`/api/Fisioterapeutas/${id}`),
    getEspecialidades: () => apiJson("/api/Especialidades"),
    getDisponibilidad: (id) => apiJson(`/api/Disponibilidad/fisioterapeuta/${id}`),
    create: (data) => apiJson("/api/Fisioterapeutas", { method: "POST", body: data }),

    // Usuario associado
    createUsuario: (data) => apiJson("/api/Usuarios", { method: "POST", body: data }),
};
