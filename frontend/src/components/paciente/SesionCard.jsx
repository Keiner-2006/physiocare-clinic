import { Calendar, Clock, User, CheckCircle2, MessageSquare, Zap } from "lucide-react";

/**
 * Componente para mostrar información de una sesión completada
 * Incluye fecha, duración, notas y evolución
 */
export default function SesionCard({ sesion, expanded = false }) {
  if (!sesion) {
    return null;
  }

  const fecha = new Date(sesion.fecha);
  const formatoFecha = fecha.toLocaleDateString("es-ES", {
    weekday: "short",
    day: "numeric",
    month: "short",
    year: "numeric",
  });

  const formatoHora = fecha.toLocaleTimeString("es-ES", {
    hour: "2-digit",
    minute: "2-digit",
  });

  return (
    <div className="bg-white border border-gray-200 rounded-xl p-5 hover:shadow-md transition-shadow">
      <div className="flex items-start gap-4">
        {/* Indicador de sesión */}
        <div className="flex-shrink-0 mt-1">
          <div className="w-12 h-12 rounded-full bg-emerald-100 flex items-center justify-center">
            <CheckCircle2 className="w-6 h-6 text-emerald-600" />
          </div>
        </div>

        {/* Contenido */}
        <div className="flex-1 min-w-0">
          <div className="flex items-start justify-between mb-3">
            <div>
              <h3 className="font-semibold text-slate-800">Sesión #{sesion.numero || sesion.id}</h3>
              <p className="text-sm text-slate-600">{sesion.tipo || "Sesión de Tratamiento"}</p>
            </div>
            {sesion.calificacion && (
              <div className="flex items-center gap-1 bg-yellow-50 px-3 py-1 rounded-lg">
                <span className="text-yellow-500">⭐</span>
                <span className="text-sm font-semibold text-yellow-700">{sesion.calificacion}/5</span>
              </div>
            )}
          </div>

          {/* Información de la sesión */}
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 mb-3 text-sm">
            <div className="flex items-center gap-2 text-slate-600">
              <Calendar className="w-4 h-4 text-indigo-600 flex-shrink-0" />
              <span>{formatoFecha}</span>
            </div>

            {sesion.duracion && (
              <div className="flex items-center gap-2 text-slate-600">
                <Clock className="w-4 h-4 text-indigo-600 flex-shrink-0" />
                <span>{sesion.duracion} minutos</span>
              </div>
            )}

            {sesion.fisioterapeuta && (
              <div className="flex items-center gap-2 text-slate-600">
                <User className="w-4 h-4 text-indigo-600 flex-shrink-0" />
                <span className="truncate">{typeof sesion.fisioterapeuta === 'object' ? sesion.fisioterapeuta.nombre : sesion.fisioterapeuta}</span>
              </div>
            )}
          </div>

          {/* Notas de la sesión */}
          {sesion.notas && (
            <div className="mb-3 bg-blue-50 border border-blue-200 rounded-lg p-3">
              <div className="flex items-start gap-2">
                <MessageSquare className="w-4 h-4 text-blue-600 flex-shrink-0 mt-0.5" />
                <div className="flex-1 min-w-0">
                  <p className="text-xs font-medium text-blue-900 mb-1">Notas del Terapeuta</p>
                  <p className="text-sm text-blue-800">{sesion.notas}</p>
                </div>
              </div>
            </div>
          )}

          {/* Ejercicios realizados */}
          {sesion.ejercicios && sesion.ejercicios.length > 0 && (
            <div className="mb-3">
              <h4 className="text-xs font-semibold text-slate-700 mb-2 flex items-center gap-1">
                <Zap className="w-4 h-4" />
                Ejercicios Realizados
              </h4>
              <ul className="space-y-1">
                {sesion.ejercicios.map((ejercicio, idx) => (
                  <li key={idx} className="text-sm text-slate-600 flex items-center gap-2">
                    <span className="w-1.5 h-1.5 bg-indigo-600 rounded-full"></span>
                    {ejercicio}
                  </li>
                ))}
              </ul>
            </div>
          )}

          {/* Indicadores de progreso */}
          {(sesion.dolor !== undefined || sesion.movilidad !== undefined) && (
            <div className="grid grid-cols-2 gap-2 pt-3 border-t border-slate-100">
              {sesion.dolor !== undefined && (
                <div className="text-sm">
                  <span className="text-slate-600">Nivel de Dolor: </span>
                  <span className="font-semibold text-slate-800">{sesion.dolor}/10</span>
                </div>
              )}
              {sesion.movilidad !== undefined && (
                <div className="text-sm">
                  <span className="text-slate-600">Movilidad: </span>
                  <span className="font-semibold text-slate-800">{sesion.movilidad}%</span>
                </div>
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
