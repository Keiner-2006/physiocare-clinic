import { CheckCircle, AlertCircle, Clock } from "lucide-react";

/**
 * Badge visual para mostrar el estado de pago
 * @param {string} estadoPago - "Pendiente", "Parcial", "Pagado"
 * @param {number} saldoPendiente - Monto pendiente (para mostrar en tooltip)
 * @param {boolean} compact - Si es true, muestra versión más pequeña
 */
export default function EstadoPagoBadge({
  estadoPago = "Pendiente",
  saldoPendiente = 0,
  compact = false,
}) {
  const configs = {
    Pagado: {
      bg: "bg-emerald-100",
      text: "text-emerald-700",
      icon: CheckCircle,
      label: "Pagado",
    },
    Parcial: {
      bg: "bg-amber-100",
      text: "text-amber-700",
      icon: AlertCircle,
      label: "Parcial",
    },
    Pendiente: {
      bg: "bg-red-100",
      text: "text-red-700",
      icon: Clock,
      label: "Pendiente",
    },
  };

  const config = configs[estadoPago] || configs.Pendiente;
  const IconComponent = config.icon;

  if (compact) {
    return (
      <div className={`${config.bg} ${config.text} px-2 py-1 rounded-full text-xs font-semibold flex items-center gap-1 w-fit`}>
        <IconComponent className="w-3 h-3" />
        {config.label}
      </div>
    );
  }

  return (
    <div
      title={
        saldoPendiente > 0
          ? `Pendiente: $${saldoPendiente.toFixed(2)}`
          : "Completamente pagado"
      }
      className={`${config.bg} ${config.text} px-3 py-2 rounded-lg flex items-center gap-2 w-fit font-medium text-sm`}
    >
      <IconComponent className="w-4 h-4" />
      {config.label}
    </div>
  );
}
