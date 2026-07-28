import { apiJson } from "./api";

/**
 * Servicio para gestionar pagos de planes de tratamiento
 */
export const pagosService = {
  /**
   * Registra un nuevo pago
   * @param {number} planTratamientoId - ID del plan de tratamiento
   * @param {object} data - Datos del pago { monto, metodoPago, nota }
   */
  registrarPago: (planTratamientoId, data) =>
    apiJson("/api/Pagos", {
      method: "POST",
      body: {
        planTratamientoId,
        monto: data.monto,
        metodoPago: data.metodoPago,
        nota: data.nota || "",
      },
    }),
};

/**
 * Enum de métodos de pago
 */
export const METODOS_PAGO = {
  1: { nombre: "Efectivo", icono: "💵", color: "emerald" },
  2: { nombre: "Tarjeta", icono: "💳", color: "blue" },
  3: { nombre: "Transferencia", icono: "🏦", color: "indigo" },
};

/**
 * Enum de estados de pago
 */
export const ESTADOS_PAGO = {
  Pendiente: { nombre: "Pendiente", color: "amber", clase: "bg-amber-100 text-amber-700 border-amber-200" },
  Parcial: { nombre: "Parcial", color: "blue", clase: "bg-blue-100 text-blue-700 border-blue-200" },
  Pagado: { nombre: "Pagado", color: "green", clase: "bg-green-100 text-green-700 border-green-200" },
  Cancelado: { nombre: "Cancelado", color: "red", clase: "bg-red-100 text-red-700 border-red-200" },
};
