import { useEffect, useState } from "react";
import { pagosService } from "@/services/pagosService";
import { Loader, AlertCircle, BarChart3, DollarSign } from "lucide-react";
import { formatDistance } from "date-fns";
import { es } from "date-fns/locale";

/**
 * Componente para mostrar el historial de transacciones de un plan
 * @param {number} planId - ID del plan de tratamiento
 * @param {boolean} compact - Si es true, muestra versión compacta (últimas 5)
 */
export default function HistorialTransacciones({ planId, compact = false }) {
  const [transacciones, setTransacciones] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Cargar transacciones
  useEffect(() => {
    const cargarTransacciones = async () => {
      setLoading(true);
      setError(null);
      try {
        const datos = await pagosService.getHistorialPlan(planId);
        setTransacciones(datos || []);
      } catch (err) {
        console.error("Error cargando transacciones:", err);
        setError("Error al cargar el historial de transacciones");
        setTransacciones([]);
      } finally {
        setLoading(false);
      }
    };

    if (planId) {
      cargarTransacciones();
    }
  }, [planId]);

  // Filtrar transacciones si es modo compacto
  const transaccionesVisibles = compact
    ? transacciones.slice(0, 5)
    : transacciones;

  // Agrupar por mes (para modo no compacto)
  const agruparPorMes = () => {
    const grupos = {};
    transacciones.forEach((t) => {
      const fecha = new Date(t.fechaCreacion);
      const mesAño = fecha.toLocaleDateString("es-ES", {
        month: "long",
        year: "numeric",
      });
      if (!grupos[mesAño]) {
        grupos[mesAño] = [];
      }
      grupos[mesAño].push(t);
    });
    return grupos;
  };

  // Calcular total pagado
  const totalPagado = transacciones.reduce((sum, t) => sum + t.monto, 0);

  if (loading) {
    return (
      <div className="flex items-center justify-center p-8">
        <Loader className="w-5 h-5 text-slate-400 animate-spin" />
      </div>
    );
  }

  if (error) {
    return (
      <div className="flex items-center gap-3 p-4 bg-red-50 border border-red-200 rounded-lg">
        <AlertCircle className="w-5 h-5 text-red-600 flex-shrink-0" />
        <p className="text-sm text-red-700">{error}</p>
      </div>
    );
  }

  if (transacciones.length === 0) {
    return (
      <div className="p-8 text-center">
        <BarChart3 className="w-12 h-12 text-slate-300 mx-auto mb-3" />
        <p className="text-slate-600 font-medium">Sin transacciones registradas</p>
        <p className="text-sm text-slate-500 mt-1">
          Los pagos apareceran aquí cuando se registren
        </p>
      </div>
    );
  }

  const metodoPagoConfig = {
    Efectivo: { color: "bg-blue-100 text-blue-700", icon: "💵" },
    Transferencia: { color: "bg-purple-100 text-purple-700", icon: "🏦" },
    Tarjeta: { color: "bg-cyan-100 text-cyan-700", icon: "💳" },
  };

  return (
    <div className="space-y-4">
      {/* Resumen */}
      {!compact && (
        <div className="bg-gradient-to-r from-green-50 to-emerald-50 border border-green-200 rounded-lg p-4">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-xs text-green-600 font-medium mb-1">
                TOTAL PAGADO
              </p>
              <p className="text-2xl font-bold text-green-900">
                ${totalPagado.toFixed(2)}
              </p>
            </div>
            <DollarSign className="w-8 h-8 text-green-400 opacity-50" />
          </div>
        </div>
      )}

      {/* Lista de transacciones */}
      {compact ? (
        // Modo compacto: lista simple
        <div className="space-y-2">
          <h4 className="text-sm font-semibold text-slate-700 mb-3">
            Últimas Transacciones
          </h4>
          {transaccionesVisibles.map((transaccion) => {
            const config =
              metodoPagoConfig[transaccion.metodoPago] ||
              metodoPagoConfig.Efectivo;
            const fecha = new Date(transaccion.fechaCreacion);
            const fechaFormato = formatDistance(fecha, new Date(), {
              addSuffix: true,
              locale: es,
            });

            return (
              <div
                key={transaccion.id}
                className="flex items-center justify-between p-3 bg-white rounded-lg border border-slate-200 hover:shadow-sm transition-shadow"
              >
                <div className="flex items-center gap-3 flex-1">
                  <span className="text-2xl">{config.icon}</span>
                  <div className="flex-1">
                    <p className="text-sm font-medium text-slate-900">
                      {transaccion.metodoPago}
                    </p>
                    <p className="text-xs text-slate-500">{fechaFormato}</p>
                  </div>
                </div>
                <p className="font-semibold text-emerald-700">
                  +${transaccion.monto.toFixed(2)}
                </p>
              </div>
            );
          })}
          {transacciones.length > 5 && (
            <p className="text-xs text-slate-500 text-center pt-2">
              +{transacciones.length - 5} más
            </p>
          )}
        </div>
      ) : (
        // Modo completo: agrupado por mes
        <div className="space-y-6">
          {Object.entries(agruparPorMes()).map(([mes, transaccionesMes]) => (
            <div key={mes}>
              <h4 className="text-sm font-semibold text-slate-700 mb-3 capitalize">
                {mes}
              </h4>
              <div className="space-y-2">
                {transaccionesMes.map((transaccion) => {
                  const config =
                    metodoPagoConfig[transaccion.metodoPago] ||
                    metodoPagoConfig.Efectivo;
                  const fecha = new Date(transaccion.fechaCreacion);
                  const fechaFormato = fecha.toLocaleDateString("es-ES", {
                    weekday: "short",
                    day: "numeric",
                    month: "short",
                    year: "numeric",
                    hour: "2-digit",
                    minute: "2-digit",
                  });

                  return (
                    <div
                      key={transaccion.id}
                      className="p-4 bg-white rounded-lg border border-slate-200 hover:shadow-md transition-shadow"
                    >
                      <div className="flex items-start justify-between">
                        <div className="flex items-start gap-4 flex-1">
                          {/* Método de pago */}
                          <div
                            className={`px-3 py-1 rounded-full text-sm font-medium ${config.color} whitespace-nowrap`}
                          >
                            {config.icon} {transaccion.metodoPago}
                          </div>

                          {/* Información */}
                          <div className="flex-1">
                            <p className="text-sm font-medium text-slate-900">
                              Transacción #{transaccion.id}
                            </p>
                            <p className="text-xs text-slate-500 mt-1">
                              {fechaFormato}
                            </p>
                            {transaccion.usuarioCreacion && (
                              <p className="text-xs text-slate-500 mt-1">
                                Registrado por: {transaccion.usuarioCreacion}
                              </p>
                            )}
                            {transaccion.referencia && (
                              <div className="mt-2 p-2 bg-slate-50 rounded border border-slate-200">
                                <p className="text-xs text-slate-600">
                                  <strong>Referencia:</strong>{" "}
                                  {transaccion.referencia}
                                </p>
                              </div>
                            )}
                            {transaccion.notas && (
                              <div className="mt-2 p-2 bg-blue-50 rounded border border-blue-200">
                                <p className="text-xs text-blue-700">
                                  <strong>Notas:</strong> {transaccion.notas}
                                </p>
                              </div>
                            )}
                          </div>
                        </div>

                        {/* Monto */}
                        <div className="text-right">
                          <p className="text-lg font-bold text-emerald-700">
                            +${transaccion.monto.toFixed(2)}
                          </p>
                        </div>
                      </div>
                    </div>
                  );
                })}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
