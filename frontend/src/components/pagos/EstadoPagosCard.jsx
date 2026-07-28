import { useState } from "react";
import { CreditCard, DollarSign, TrendingDown, CheckCircle } from "lucide-react";
import RegistrarPagoModal from "./RegistrarPagoModal";

/**
 * Componente para mostrar el estado de pagos de un plan de tratamiento
 * Incluye información financiera y botón para registrar pagos
 * @param {object} plan - Datos del plan de tratamiento
 * @param {function} onPagoRegistrado - Callback al registrar pago
 */
export default function EstadoPagosCard({ plan, onPagoRegistrado }) {
  const [showModalPago, setShowModalPago] = useState(false);

  // Validar datos
  if (!plan) {
    return null;
  }

  const {
    id: planId,
    valorTotal = 0,
    saldoPendiente = 0,
    estadoPago = "Pendiente",
    tiposTerapia = {},
  } = plan;

  // Calcular porcentaje pagado
  const montoPagado = valorTotal - saldoPendiente;
  const porcentajePagado = valorTotal > 0 ? (montoPagado / valorTotal) * 100 : 0;

  // Determinar color según estado de pago
  const getEstadoConfig = () => {
    switch (estadoPago) {
      case "Pagado":
        return {
          color: "bg-emerald-50",
          borderColor: "border-emerald-200",
          badgeColor: "bg-emerald-100 text-emerald-700",
          icon: CheckCircle,
          textColor: "text-emerald-700",
        };
      case "Parcial":
        return {
          color: "bg-amber-50",
          borderColor: "border-amber-200",
          badgeColor: "bg-amber-100 text-amber-700",
          icon: TrendingDown,
          textColor: "text-amber-700",
        };
      default: // Pendiente
        return {
          color: "bg-red-50",
          borderColor: "border-red-200",
          badgeColor: "bg-red-100 text-red-700",
          icon: DollarSign,
          textColor: "text-red-700",
        };
    }
  };

  const config = getEstadoConfig();
  const IconComponent = config.icon;

  return (
    <>
      <div
        className={`${config.color} border ${config.borderColor} rounded-xl p-6 space-y-4`}
      >
        {/* Header */}
        <div className="flex items-start justify-between">
          <div className="flex items-center gap-3">
            <div className={`p-3 rounded-lg ${config.badgeColor}`}>
              <CreditCard className="w-6 h-6" />
            </div>
            <div>
              <h3 className="text-sm font-semibold text-slate-700">
                Estado de Pagos
              </h3>
              <p
                className={`text-xl font-bold ${config.textColor} flex items-center gap-2`}
              >
                <IconComponent className="w-5 h-5" />
                {estadoPago}
              </p>
            </div>
          </div>
        </div>

        {/* Información Financiera */}
        <div className="grid grid-cols-3 gap-3">
          {/* Valor Total */}
          <div className="bg-white rounded-lg p-3 border border-slate-200">
            <p className="text-xs text-slate-500 font-medium mb-1">
              VALOR TOTAL
            </p>
            <p className="text-lg font-bold text-slate-900">
              ${valorTotal.toFixed(2)}
            </p>
            <p className="text-xs text-slate-500 mt-1">
              {tiposTerapia?.nombre && `${tiposTerapia.nombre}`}
            </p>
          </div>

          {/* Pagado */}
          <div className="bg-white rounded-lg p-3 border border-slate-200">
            <p className="text-xs text-emerald-600 font-medium mb-1">
              PAGADO
            </p>
            <p className="text-lg font-bold text-emerald-700">
              ${montoPagado.toFixed(2)}
            </p>
            <p className="text-xs text-emerald-600 mt-1">
              {porcentajePagado.toFixed(0)}%
            </p>
          </div>

          {/* Saldo Pendiente */}
          <div className="bg-white rounded-lg p-3 border border-slate-200">
            <p className="text-xs text-red-600 font-medium mb-1">
              PENDIENTE
            </p>
            <p className="text-lg font-bold text-red-700">
              ${saldoPendiente.toFixed(2)}
            </p>
            <p className="text-xs text-slate-500 mt-1">
              {saldoPendiente === 0 ? "Completado" : "Pendiente"}
            </p>
          </div>
        </div>

        {/* Barra de Progreso */}
        <div className="space-y-2">
          <div className="flex justify-between items-center">
            <p className="text-xs font-medium text-slate-600">Progreso</p>
            <p className="text-xs font-semibold text-slate-700">
              {porcentajePagado.toFixed(1)}%
            </p>
          </div>
          <div className="w-full h-2 bg-slate-200 rounded-full overflow-hidden">
            <div
              className={`h-full transition-all duration-500 ${
                estadoPago === "Pagado"
                  ? "bg-emerald-500"
                  : estadoPago === "Parcial"
                    ? "bg-amber-500"
                    : "bg-red-500"
              }`}
              style={{ width: `${porcentajePagado}%` }}
            />
          </div>
        </div>

        {/* Botones de Acción */}
        {estadoPago !== "Pagado" && (
          <button
            onClick={() => setShowModalPago(true)}
            className="w-full px-4 py-2 bg-blue-600 text-white rounded-lg font-medium hover:bg-blue-700 transition-colors flex items-center justify-center gap-2"
          >
            <DollarSign className="w-4 h-4" />
            Registrar Pago
          </button>
        )}

        {estadoPago === "Pagado" && (
          <div className="flex items-center justify-center gap-2 p-3 bg-emerald-100 rounded-lg">
            <CheckCircle className="w-5 h-5 text-emerald-600" />
            <p className="text-sm font-medium text-emerald-700">
              Plan completamente pagado
            </p>
          </div>
        )}
      </div>

      {/* Modal para registrar pago */}
      <RegistrarPagoModal
        isOpen={showModalPago}
        onClose={() => setShowModalPago(false)}
        planId={planId}
        valorTotal={valorTotal}
        saldoPendiente={saldoPendiente}
        onPagoRegistrado={onPagoRegistrado}
      />
    </>
  );
}
