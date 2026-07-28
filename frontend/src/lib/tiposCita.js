/**
 * Constantes para el módulo de Tipos de Cita
 * Incluye IDs, estados, colores y nomenclatura
 */

// IDs de tipos de cita
export const TIPOS_CITA = {
  DIAGNOSTICO: 1,
  SESION: 2,
};

// Estados de Cita (estadoCitaId)
export const ESTADOS_CITA = {
  PROGRAMADA: 1,    // Pendiente/Programada
  CONFIRMADA: 2,    // Confirmada/Realizada/Completada
  CANCELADA: 3,     // Cancelada
};

// Nombres para mostrar en UI (basados en estadoCitaId)
export const NOMBRES_ESTADO_CITA = {
  1: 'Programada',
  2: 'Completada',
  3: 'Cancelada',
};

// Colores para los estados de cita
export const COLORES_ESTADO_CITA = {
  1: { bg: 'bg-blue-100', text: 'text-blue-700' },   // Programada
  2: { bg: 'bg-green-100', text: 'text-green-700' }, // Completada
  3: { bg: 'bg-red-100', text: 'text-red-700' },     // Cancelada
};

// Estados del diagnóstico
export const ESTADOS_DIAGNOSTICO = {
  PENDIENTE: "Pendiente",
  EN_ESPERA: "EnEspera",
  DIAGNOSTICADO: "Diagnosticado",
};

// Estados de la lista de espera
export const ESTADOS_LISTA_ESPERA = {
  PENDIENTE: "Pendiente",
  ASIGNADO: "Asignado",
  CANCELADO: "Cancelado",
};

// Nombres para mostrar en UI
export const NOMBRES_TIPOS_CITA = {
  1: "Diagnóstico",
  2: "Sesión",
};

// Colores para calendario y UI
export const COLORES_TIPOS_CITA = {
  1: "#FF9800",  // Naranja para diagnóstico
  2: "#4CAF50",  // Verde para sesión
};

// Duración estándar en minutos
export const DURACION_TIPOS_CITA = {
  1: 60,  // Diagnóstico: 60 minutos
  2: 45,  // Sesión: 45 minutos
};

// Datos mock para testing (cuando el backend no está disponible)
export const TIPOS_CITA_MOCK = [
  {
    id: 1,
    nombre: "Diagnóstico",
    descripcion: "Primera consulta de evaluación y diagnóstico",
    duracion_minutos: 60,
    color_hex: "#FF9800",
    requiere_diagnostico: false,
    es_activo: true,
  },
  {
    id: 2,
    nombre: "Sesión",
    descripcion: "Sesión de tratamiento fisioterapéutico",
    duracion_minutos: 45,
    color_hex: "#4CAF50",
    requiere_diagnostico: true,
    es_activo: true,
  },
];
