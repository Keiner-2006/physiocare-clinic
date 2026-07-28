// src/services/api.js
// Helper centralizado para peticiones con fetch que agrega el JWT automáticamente.

const BASE_URL = import.meta.env.VITE_API_BASE_URL || "";

export function getToken() {
    try {
        const token = localStorage.getItem("token");
        console.log("[API] Token retrieved:", token ? "Yes" : "No");
        return token;
    } catch {
        return null;
    }
}

export function setToken(token) {
    try {
        if (token) localStorage.setItem("token", token);
    } catch {
        // Ignorar errores de almacenamiento
    }
}

export function clearSession() {
    try {
        localStorage.clear();
    } catch {
        // Ignorar errores de almacenamiento
    }
}

export async function apiFetch(path, options = {}) {
    const token = getToken();
    const headers = new Headers(options.headers || {});

    if (token && !headers.has("Authorization")) {
        headers.set("Authorization", `Bearer ${token}`);
        console.log("[API] Adding Authorization header for:", path);
    } else {
        console.log("[API] No token or Authorization already set for:", path);
    }

    let body = options.body;
    if (body && typeof body === "object" && !(body instanceof FormData)) {
        if (!headers.has("Content-Type")) headers.set("Content-Type", "application/json");
        body = JSON.stringify(body);
    }

    console.log("[API] Fetching:", BASE_URL + path, "Method:", options.method || "GET");

    const response = await fetch(`${BASE_URL}${path}`, {
        ...options,
        headers,
        body,
    });

    console.log("[API] Response status:", response.status, "for:", path);

    // No automáticamente redirigir a login - dejar que el componente maneje el error
    // El componente puede verificar response.status === 401 y manejarlo

    return response;
}

export async function apiJson(path, options = {}) {
    const res = await apiFetch(path, options);
    const isJson = res.headers.get("content-type")?.includes("application/json");
    const data = isJson ? await res.json() : await res.text();
    if (!res.ok) {
        const message = typeof data === "string" ? data : data?.message || "Error de solicitud";
        const error = new Error(message);
        error.status = res.status;
        error.data = data;
        throw error;
    }
    return data;
}

// Export default object with get, post, put, delete methods for backward compatibility
const api = {
    get: (url) => apiFetch(url, { method: 'GET' }),
    post: (url, data) => apiFetch(url, { method: 'POST', body: data }),
    put: (url, data) => apiFetch(url, { method: 'PUT', body: data }),
    delete: (url) => apiFetch(url, { method: 'DELETE' }),
};

export default api;
