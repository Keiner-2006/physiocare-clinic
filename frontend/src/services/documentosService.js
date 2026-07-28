import { apiJson, apiFetch } from "./api";

export const documentosService = {
    getByPaciente: (id) => apiJson(`/api/Documentos/paciente/${id}`),
    upload: async (formData) => {
        const res = await apiFetch("/api/Documentos", {
            method: "POST",
            body: formData, // FormData — no JSON
        });
        if (!res.ok) {
            const text = await res.text();
            throw new Error(text || "Error al subir documento");
        }
        return res.json();
    },
};
