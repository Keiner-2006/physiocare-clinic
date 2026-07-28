import { useState } from "react";
import { X, Save, AlertCircle, CheckCircle, DollarSign } from "lucide-react";
import { pagosService, METODOS_PAGO } from "@/services/pagosService";

/**
 * Modal para registrar un pago/abono a un plan de tratamiento
 * @param {boolean} isOpen - Si el modal está abierto
 * @param {function} onClose - Callback al cerrar
 * @param {number} planId - ID del plan
 * @param {number} saldoPendiente - Monto pendiente (para referencia)
 * @param {number} valorTotal - Valor total del plan (para calcular 50%)
 * @param {function} onPagoRegistrado - Callback al registrar pago exitosamente
 */
export default function RegistrarPagoModal({
  isOpen,
  onClose,
  planId,
  saldoPendiente = 0,
  valorTotal = 0,
  onPagoRegistrado,
}) {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [success, setSuccess] = useState(false);

  // Estado del formulario
  const [formData, setFormData] = useState({
    monto: "",
    metodoPago: 0, // 0=Efectivo, 1=Transferencia, 2=Tarjeta
    nota: "",
  });

  // Resetear formulario
  const resetForm = () => {
    setFormData({
      monto: "",
      metodoPago: 0,
      nota: "",
    });
    setError(null);
    setSuccess(false);
  };

  // Manejar cambios en inputs
  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === "metodoPago" ? parseInt(value, 10) : value,
    }));
  };

  // Suggest 50% of total
  const suggestHalfPayment = () => {
    if (valorTotal > 0) {
      const half = valorTotal / 2;
      setFormData((prev) => ({
        ...prev,
        monto: half.toFixed(2),
      }));
    }
  };

  // Validar y registrar pago
  const handleRegistrarPago = async () => {
    setError(null);

    // Validaciones
    const monto = parseFloat(formData.monto);
    if (!formData.monto || monto <= 0) {
      setError("El monto debe ser mayor a $0");
      return;
    }

    if (monto > saldoPendiente) {
      setError(
        `El monto no puede ser mayor al saldo pendiente ($${saldoPendiente.toFixed(2)})`
      );
      return;
    }

    setLoading(true);

    try {
      // Preparar datos según el contrato del API
      const datoPago = {
        planTratamientoId: planId,
        monto: monto,
        metodoPago: formData.metodoPago, // 0, 1, o 2
        ...(formData.nota && { nota: formData.nota }),
      };

      // Registrar pago
      const resultado = await pagosService.registrarPago(datoPago);

      if (resultado) {
        setSuccess(true);
        resetForm();

        // Llamar callback después de 2 segundos
        setTimeout(() => {
          if (onPagoRegistrado) {
            onPagoRegistrado(resultado);
          }
          onClose();
          setSuccess(false);
        }, 2000);
      }
    } catch (err) {
      console.error("Error registrando pago:", err);
      setError(err.message || "Error al registrar el pago. Intenta de nuevo.");
    } finally {
      setLoading(false);
    }
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-lg shadow-2xl max-w-md w-full animate-in">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b border-slate-200">
          <div className="flex items-center gap-3">
            <div className="p-2 bg-blue-100 rounded-lg">
              <DollarSign className="w-5 h-5 text-blue-600" />
            </div>
            <h2 className="text-xl font-bold text-slate-800">Registrar Pago</h2>
          </div>
          <button
            onClick={onClose}
            className="p-2 hover:bg-slate-100 rounded-lg transition-colors"
          >
            <X className="w-5 h-5 text-slate-500" />
          </button>
        </div>

        {/* Contenido */}
        <div className="p-6 space-y-4">
          {/* Mensaje de éxito */}
          {success && (
            <div className="flex items-center gap-3 p-4 bg-emerald-50 border border-emerald-200 rounded-lg">
              <CheckCircle className="w-5 h-5 text-emerald-600 flex-shrink-0" />
              <p className="text-sm text-emerald-700 font-medium">
                ¡Pago registrado exitosamente!
              </p>
            </div>
          )}

          {/* Mensaje de error */}
          {error && (
            <div className="flex items-center gap-3 p-4 bg-red-50 border border-red-200 rounded-lg">
              <AlertCircle className="w-5 h-5 text-red-600 flex-shrink-0" />
              <p className="text-sm text-red-700">{error}</p>
            </div>
          )}

          {/* Información de saldo */}
          <div className="bg-blue-50 border border-blue-200 rounded-lg p-4">
            <div className="flex justify-between items-center mb-2">
              <p className="text-xs text-blue-600 font-medium">
                SALDO PENDIENTE
              </p>
              {valorTotal > 0 && (
                <button
                  type="button"
                  onClick={suggestHalfPayment}
                  className="text-xs text-blue-600 hover:text-blue-800 underline"
                >
                  Sugerir 50% (${(valorTotal / 2).toFixed(2)})
                </button>
              )}
            </div>
            <p className="text-2xl font-bold text-blue-900">
              ${saldoPendiente.toFixed(2)}
            </p>
            {valorTotal > 0 && (
              <p className="text-xs text-blue-600 mt-1">
                Valor total del plan: ${valorTotal.toFixed(2)}
              </p>
            )}
          </div>

          {/* Monto */}
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-2">
              Monto a Pagar *
            </label>
            <div className="flex items-center gap-2">
              <span className="text-lg font-semibold text-slate-600">$</span>
              <input
                type="number"
                name="monto"
                value={formData.monto}
                onChange={handleChange}
                placeholder="0.00"
                step="0.01"
                min="0"
                max={saldoPendiente}
                disabled={loading}
                className="flex-1 px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent disabled:bg-slate-50"
              />
            </div>
            {formData.monto && (
              <p className="text-xs text-slate-500 mt-1">
                Monto ingresado: ${parseFloat(formData.monto).toFixed(2)}
              </p>
            )}
          </div>

          {/* Método de Pago */}
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-2">
              Método de Pago *
            </label>
            <select
              name="metodoPago"
              value={formData.metodoPago}
              onChange={handleChange}
              disabled={loading}
              className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent disabled:bg-slate-50"
            >
              {METODOS_PAGO.map((metodo) => (
                <option key={metodo.id} value={metodo.id}>
                  {metodo.nombre}
                </option>
              ))}
            </select>
          </div>

          {/* Notas */}
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-2">
              Nota (Opcional)
            </label>
            <textarea
              name="nota"
              value={formData.nota}
              onChange={handleChange}
              placeholder="Ej: Abono inicial 50%"
              disabled={loading}
              rows={2}
              className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent resize-none disabled:bg-slate-50"
            />
          </div>
        </div>

        {/* Footer */}
        <div className="flex gap-3 p-6 border-t border-slate-200 bg-slate-50">
          <button
            onClick={onClose}
            disabled={loading}
            className="flex-1 px-4 py-2 border border-slate-300 text-slate-700 rounded-lg font-medium hover:bg-slate-50 transition-colors disabled:opacity-50"
          >
            Cancelar
          </button>
          <button
            onClick={handleRegistrarPago}
            disabled={loading || success}
            className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg font-medium hover:bg-blue-700 transition-colors disabled:opacity-50 flex items-center justify-center gap-2"
          >
            <Save className="w-4 h-4" />
            {loading ? "Registrando..." : "Registrar Pago"}
          </button>
        </div>
      </div>
    </div>
  );
}
