import { apiJson } from "./api";

export const catalogosService = {
    // Catálogos básicos
    getAlergias: () => apiJson("/api/Alergias"),
    getRecursos: () => apiJson("/api/Recursos"),
    getTiposDocumento: () => apiJson("/api/Catalogos/tipos-documento-persona"),
    getTiposSangre: () => apiJson("/api/Catalogos/tipos-sangre"),
    getGeneros: () => apiJson("/api/Catalogos/generos"),
    getEstadosCiviles: () => apiJson("/api/Catalogos/estados-civiles"),
    getEstadosCita: () => apiJson("/api/Catalogos/estados-citas"),
    getTiposTerapia: () => apiJson("/api/TiposTerapia"),

    // EPS - Solo para pacientes (hardcoded en frontend)
    getEps: () => apiJson("/api/Catalogos/eps"),

    // Catálogos para diagnósticos y facturación
    getCIE10: () => apiJson("/api/Catalogos/cie10"),
    getProcedimientos: () => apiJson("/api/Catalogos/procedimientos"),
    getEstadosPlan: () => apiJson("/api/Catalogos/estados-plan"),
};

// Catálogo de EPS (enum del backend)
export const EPS_LIST = [
    { id: 1, nombre: "Sura" },
    { id: 2, nombre: "Sanitas" },
    { id: 3, nombre: "Salud Total" },
    { id: 4, nombre: "Nueva EPS" },
    { id: 5, nombre: "Compensar" },
    { id: 6, nombre: "Famisanar" },
    { id: 7, nombre: "Coomeva" },
    { id: 8, nombre: "Medimás" },
    { id: 9, nombre: "Aliansalud" },
    { id: 10, nombre: "Cajacopi" },
    { id: 11, nombre: "Asmet Salud" },
    { id: 12, nombre: "Mutual Ser" },
    { id: 13, nombre: "Savia Salud" },
    { id: 14, nombre: "Capital Salud" },
    { id: 15, nombre: "Capresoca" },
    { id: 16, nombre: "Comfenalco Valle" },
    { id: 17, nombre: "Ecoopsos" },
    { id: 18, nombre: "Emssanar" },
    { id: 19, nombre: "EPS Familiar de Colombia" },
    { id: 20, nombre: "Mallamas" },
    { id: 21, nombre: "Pijaos Salud" },
    { id: 22, nombre: "Salud Mia" },
    { id: 23, nombre: "SOS" },
    { id: 24, nombre: "Salud Bolívar" },
    { id: 25, nombre: "Anas Wayuu" },
    { id: 26, nombre: "Dusakawi" },
    { id: 99, nombre: "Otra" },
    { id: 100, nombre: "No Tiene" },
];
