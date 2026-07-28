import { TrendingUp, Calendar, CheckCircle2, AlertCircle, Users, AlertTriangle } from "lucide-react";

/**
 * Componente para mostrar progreso de un plan de tratamiento
 * Incluye barra de progreso, sesiones completadas y estado general
 */
export default function ProgressPlan({ plan, sesiones = [] }) {
  if (!plan) {
    return null;
  }

  // Calcular progreso
  const totalSesiones = plan.numeroSesiones || plan.sesionesPlaneadas || 0;
  const sesionesCompletadas = sesiones.length;
  const porcentaje = totalSesiones > 0 ? Math.round((sesionesCompletadas / totalSesiones) * 100) : 0;

  const diasRestantes = plan.fechaFin
    ? Math.ceil((new Date(plan.fechaFin) - new Date()) / (1000 * 60 * 60 * 24))
    : null;

  const getEstadoColor = () => {
    if (porcentaje === 100) return "bg-emerald-600";
    if (porcentaje >= 75) return "bg-blue-600";
    if (porcentaje >= 50) return "bg-indigo-600";
    return "bg-amber-600";
  };

  const getEstadoBadge = () => {
    if (porcentaje === 100)
      return { bg: "bg-emerald-100", text: "text-emerald-700", label: "Completado" };
    if (plan.estado?.toLowerCase() === "en pausa")
      return { bg: "bg-slate-100", text: "text-slate-700", label: "En Pausa" };
    return { bg: "bg-blue-100", text: "text-blue-700", label: "En Progreso" };
  };

  const badge = getEstadoBadge();

  return (
    <div className="bg-white border border-gray-200 rounded-xl p-6 hover:shadow-md transition-shadow">
      {/* Header */}
      <div className="flex items-start justify-between mb-4">
        <div className="flex-1">
          <h3 className="text-lg font-bold text-slate-800">
            {typeof (plan.nombre || plan.titulo) === 'object'
              ? (plan.nombre?.nombre || plan.nombre?.titulo || 'Plan de Tratamiento')
              : (plan.nombre || plan.titulo || 'Plan de Tratamiento')}
          </h3>
          {plan.descripcion && (
            <p className="text-sm text-slate-600 mt-1">
              {typeof plan.descripcion === 'object' ? JSON.stringify(plan.descripcion) : plan.descripcion}
            </p>
          )}

          {/* Indicadores especiales del plan */}
          <div className="flex flex-wrap gap-2 mt-2">
            {plan.esCasoComplejo && (
              <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-amber-100 text-amber-700 text-xs font-medium rounded-full">
                <AlertTriangle className="w-3 h-3" />
                Caso Complejo
              </span>
            )}
            {plan.esMultidisciplinario && (
              <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-purple-100 text-purple-700 text-xs font-medium rounded-full">
                <Users className="w-3 h-3" />
                Multidisciplinario
              </span>
            )}
          </div>
        </div>
        <span className={`px-3 py-1 rounded-full text-xs font-semibold ${badge.bg} ${badge.text}`}>
          {badge.label}
        </span>
      </div>

      {/* Info General */}
      <div className="grid grid-cols-3 gap-3 mb-6 text-sm">
        {plan.fisioterapeuta && (
          <div className="bg-indigo-50 p-2 rounded-lg">
            <p className="text-xs text-slate-600">Fisioterapeuta</p>
            <p className="font-semibold text-indigo-700 truncate">
              {typeof plan.fisioterapeuta === 'object' ? plan.fisioterapeuta.nombre : plan.fisioterapeuta}
            </p>
          </div>
        )}
        {diasRestantes !== null && (
          <div className={`${diasRestantes < 7 ? "bg-amber-50" : "bg-blue-50"} p-2 rounded-lg`}>
            <p className="text-xs text-slate-600">Días Restantes</p>
            <p className={`font-semibold ${diasRestantes < 7 ? "text-amber-700" : "text-blue-700"}`}>
              {diasRestantes} días
            </p>
          </div>
        )}
        {plan.frecuencia && (
          <div className="bg-emerald-50 p-2 rounded-lg">
            <p className="text-xs text-slate-600">Frecuencia</p>
            <p className="font-semibold text-emerald-700">
              {typeof plan.frecuencia === 'object' ? plan.frecuencia.nombre : plan.frecuencia}
            </p>
          </div>
        )}
      </div>

      {/* Barra de Progreso */}
      <div className="mb-6">
        <div className="flex items-center justify-between mb-2">
          <label className="text-sm font-semibold text-slate-700">Progreso</label>
          <span className="text-sm font-bold text-slate-800">{porcentaje}%</span>
        </div>
        <div className="w-full h-3 bg-slate-100 rounded-full overflow-hidden border border-slate-200">
          <div
            className={`h-full ${getEstadoColor()} transition-all duration-500 flex items-center justify-end pr-1`}
            style={{ width: `${porcentaje}%` }}
          >
            {porcentaje > 5 && (
              <div className="w-2 h-2 bg-white rounded-full blur-0"></div>
            )}
          </div>
        </div>
        <p className="text-xs text-slate-600 mt-2">
          {sesionesCompletadas} de {totalSesiones} sesiones completadas
        </p>
      </div>

      {/* Objetivos (si existen) */}
      {plan.objetivos && plan.objetivos.length > 0 && (
        <div className="mb-6">
          <h4 className="font-semibold text-slate-700 mb-3 flex items-center gap-2">
            <TrendingUp className="w-4 h-4" />
            Objetivos
          </h4>
          <ul className="space-y-2">
            {plan.objetivos.map((objetivo, idx) => (
              <li key={idx} className="flex items-start gap-2 text-sm">
                <CheckCircle2 className="w-4 h-4 text-emerald-600 flex-shrink-0 mt-0.5" />
                <span className="text-slate-700">{objetivo}</span>
              </li>
            ))}
          </ul>
        </div>
      )}

      {/* Restricciones (si existen) */}
      {plan.restricciones && plan.restricciones.length > 0 && (
        <div className="mb-6 bg-amber-50 border border-amber-200 rounded-lg p-3">
          <h4 className="font-semibold text-amber-900 mb-2 flex items-center gap-2 text-sm">
            <AlertCircle className="w-4 h-4" />
            Restricciones
          </h4>
          <ul className="space-y-1 text-sm text-amber-800">
            {plan.restricciones.map((restriccion, idx) => (
              <li key={idx} className="flex items-start gap-2">
                <span className="text-amber-600 font-bold">•</span>
                <span>{restriccion}</span>
              </li>
            ))}
          </ul>
        </div>
      )}

      {/* Fechas */}
      {(plan.fechaInicio || plan.fechaFin) && (
        <div className="flex gap-3 text-sm text-slate-600 border-t border-slate-100 pt-3">
          {plan.fechaInicio && (
            <div className="flex items-center gap-1">
              <Calendar className="w-4 h-4" />
              <span>Inicio: {new Date(plan.fechaInicio).toLocaleDateString("es-ES")}</span>
            </div>
          )}
          {plan.fechaFin && (
            <div className="flex items-center gap-1">
              <Calendar className="w-4 h-4" />
              <span>Fin: {new Date(plan.fechaFin).toLocaleDateString("es-ES")}</span>
            </div>
          )}
        </div>
      )}

      {/* Ver Detalles */}
      <button className="w-full mt-4 px-4 py-2 bg-indigo-50 hover:bg-indigo-100 text-indigo-600 font-semibold rounded-lg transition-colors">
        Ver Plan Completo
      </button>
    </div>
  );
}
