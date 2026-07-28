import { Calendar, Clock, MapPin, User, CheckCircle, AlertCircle, ChevronRight } from "lucide-react";

/**
 * Componente para mostrar una cita del paciente de forma simple
 * Diseñado para dashboard y lista de citas
 */
export default function CitaPacienteCard({ cita, onCancel, onCancelar, isCanceling, showCancelButton, isCompact = false }) {
  const fechaCita = new Date(cita.fecha);
  const ahora = new Date();
  const esPasada = fechaCita < ahora;
  const esPendiente = cita.estado?.toLowerCase() === "pendiente";

  const formatoFecha = fechaCita.toLocaleDateString("es-ES", {
    weekday: "short",
    day: "numeric",
    month: "short",
    year: "numeric",
  });

  const formatoHora = fechaCita.toLocaleTimeString("es-ES", {
    hour: "2-digit",
    minute: "2-digit",
  });

  const getEstadoClasses = () => {
    if (esPasada) return "bg-slate-50 border-slate-200 opacity-75";
    if (esPendiente) return "bg-amber-50 border-amber-200";
    return "bg-emerald-50 border-emerald-200";
  };

  const getEstadoBadgeClasses = () => {
    if (esPasada) return "bg-slate-100 text-slate-600";
    if (esPendiente) return "bg-amber-100 text-amber-700";
    return "bg-emerald-100 text-emerald-700";
  };

  const getEstadoIcon = () => {
    if (esPasada) return "✓";
    if (esPendiente) return "!";
    return "✓";
  };

  if (isCompact) {
    return (
      <div className={`border-l-4 border-indigo-600 bg-white p-4 rounded-lg hover:shadow-md transition-shadow`}>
        <div className="flex items-start justify-between">
          <div className="flex-1">
            <p className="font-semibold text-slate-800">{cita.tipo || "Cita Médica"}</p>
            <p className="text-sm text-slate-600 flex items-center gap-1 mt-1">
              <Calendar className="w-4 h-4" />
              {formatoFecha} • {formatoHora}
            </p>
            {cita.fisioterapeuta && (
              <p className="text-sm text-slate-600 flex items-center gap-1 mt-1">
                <User className="w-4 h-4" />
                {typeof cita.fisioterapeuta === 'object' ? cita.fisioterapeuta.nombre : cita.fisioterapeuta}
              </p>
            )}
          </div>
          <span className={`px-2 py-1 rounded text-xs font-medium ${getEstadoBadgeClasses()}`}>
            {esPasada ? "Completada" : esPendiente ? "Pendiente" : cita.estado}
          </span>
        </div>
      </div>
    );
  }

  return (
    <div
      className={`border border-gray-200 rounded-xl p-5 transition-all hover:shadow-md ${getEstadoClasses()}`}
    >
      <div className="flex items-start justify-between mb-3">
        <div className="flex-1">
          <h3 className="font-bold text-slate-800">{cita.tipo || "Cita Médica"}</h3>
          <p className="text-sm text-slate-600 mt-1">{cita.especialidad || "Fisioterapia"}</p>
        </div>

        <span
          className={`inline-flex items-center gap-1 px-3 py-1 rounded-full text-xs font-medium ${getEstadoBadgeClasses()}`}
        >
          {esPasada ? (
            <>
              <CheckCircle className="w-3 h-3" />
              Completada
            </>
          ) : esPendiente ? (
            <>
              <AlertCircle className="w-3 h-3" />
              Pendiente
            </>
          ) : (
            <>
              <CheckCircle className="w-3 h-3" />
              Confirmada
            </>
          )}
        </span>
      </div>

      <div className="space-y-2 text-sm text-slate-600">
        {/* Fecha y Hora */}
        <div className="flex items-center gap-2">
          <Calendar className="w-4 h-4 text-indigo-600 flex-shrink-0" />
          <span>
            {formatoFecha} • {formatoHora}
          </span>
        </div>

        {/* Duracion */}
        {cita.duracion && (
          <div className="flex items-center gap-2">
            <Clock className="w-4 h-4 text-indigo-600 flex-shrink-0" />
            <span>Duración: {cita.duracion} minutos</span>
          </div>
        )}

        {/* Terapeuta */}
        {cita.fisioterapeuta && (
          <div className="flex items-center gap-2">
            <User className="w-4 h-4 text-indigo-600 flex-shrink-0" />
            <span>{typeof cita.fisioterapeuta === 'object' ? cita.fisioterapeuta.nombre : cita.fisioterapeuta}</span>
          </div>
        )}

        {/* Ubicación */}
        {cita.consultorio && (
          <div className="flex items-center gap-2">
            <MapPin className="w-4 h-4 text-indigo-600 flex-shrink-0" />
            <span>{cita.consultorio}</span>
          </div>
        )}
      </div>

      {/* Acciones */}
      {(!esPasada || showCancelButton) && (
        <div className="mt-4 flex gap-2">
          <button className="flex-1 inline-flex items-center justify-center gap-1 px-3 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-medium rounded-lg transition-colors">
            <ChevronRight className="w-4 h-4" />
            Ver Detalles
          </button>

          {(showCancelButton || esPendiente) && (onCancel || onCancelar) && (
            <button
              onClick={() => (onCancel || onCancelar)(cita.id)}
              disabled={isCanceling}
              className="flex-1 px-3 py-2 bg-red-50 hover:bg-red-100 text-red-600 text-sm font-medium rounded-lg transition-colors border border-red-200 disabled:opacity-50"
            >
              {isCanceling ? 'Cancelando...' : 'Cancelar'}
            </button>
          )}
        </div>
      )}
    </div>
  );
}
