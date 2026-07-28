// Dashboard report generator that uses real API data (JavaScript, ES6+)
// Based on the API contract described in contexto_api.md

/**
 * Internal helper to fetch JSON from API with optional auth token.
 * @template T
 * @param {string} baseUrl
 * @param {string} endpoint
 * @param {string=} token
 * @returns {Promise<T>}
 */
async function fetchJson(baseUrl, endpoint, token) {
  const headers = { 'Content-Type': 'application/json' };
  if (token) headers['Authorization'] = `Bearer ${token}`;
  const res = await fetch(`${baseUrl}${endpoint}`, { headers });
  if (!res.ok) {
    throw new Error(`HTTP ${res.status} ${res.statusText} on ${endpoint}`);
  }
  return res.json();
}

/**
 * Generate a dashboard-like report from real API data.
 * Returns metrics derived from endpoints:
 *  - /api/Pacientes
 *  - /api/Citas
 *  - /api/PlanesTratamiento/paciente/{id}
 *
 * @param {string} baseUrl - Base URL of the API (e.g. https://localhost:7277)
 * @param {string=} token - Optional JWT token for authenticated requests
 * @returns {Promise<{ totalPacientes: number, totalCitas: number, citasProximas30: number, planesTotales: number, planesActivos: number }>} 
 */
async function generateDashboard(baseUrl, token) {
  // 1) Pacientes
  const pacientes = await fetchJson(baseUrl, '/api/Pacientes', token);
  const totalPacientes = Array.isArray(pacientes) ? pacientes.length : 0;

  // 2) Citas
  const citas = await fetchJson(baseUrl, '/api/Citas', token);
  const totalCitas = Array.isArray(citas) ? citas.length : 0;

  // 3) Citas en los próximos 30 días
  const now = new Date();
  const future = new Date(now);
  future.setDate(now.getDate() + 30);
  const citasProximas30 = (Array.isArray(citas) ? citas : []).filter((c) => {
    const d = new Date(c.fechaHoraInicio);
    return d >= now && d <= future;
  }).length;

  // 4) Planes por Paciente - total y activos
  // Se presume que Activo corresponde a estadoPlanTratamientoId === 1 (heurístico común)
  let planesTotales = 0;
  let planesActivos = 0;
  const pacientesList = Array.isArray(pacientes) ? pacientes : [];
  const planPromises = pacientesList.map((p) => fetchJson(baseUrl, `/api/PlanesTratamiento/paciente/${p.id}`, token));
  const planesPorPaciente = await Promise.all(planPromises);
  planesPorPaciente.forEach((lista) => {
    if (Array.isArray(lista)) {
      planesTotales += lista.length;
      planesActivos += lista.filter((pl) => pl.estadoPlanTratamientoId === 1).length;
    }
  });

  return {
    totalPacientes,
    totalCitas,
    citasProximas30,
    planesTotales,
    planesActivos
  };
}

// CommonJS export for compatibility with various module systems
module.exports = { generateDashboard };
