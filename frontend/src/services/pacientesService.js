import { apiJson } from "./api";

export const pacientesService = {
    getAll: () => apiJson("/api/Pacientes"),
    getById: (id) => apiJson(`/api/Pacientes/${id}`),
    create: (data) => apiJson("/api/Pacientes", { method: "POST", body: data }),
    update: (id, data) => apiJson(`/api/Pacientes/${id}`, { method: "PUT", body: data }),
    getCitas: (id) => apiJson(`/api/Pacientes/${id}/citas`),
    getPlanes: (id) => apiJson(`/api/Pacientes/${id}/planes`),
    getDocumentos: (id) => apiJson(`/api/Pacientes/${id}/documentos`),
};
