import { Pill, Clock, AlertCircle } from "lucide-react";

/**
 * Componente para mostrar medicamentos del paciente
 * Muestra dosis, frecuencia y información relevante
 */
export default function MedicamentosCard({ medicamentos = [] }) {
  if (!medicamentos || medicamentos.length === 0) {
    return null;
  }

  return (
    <div className="space-y-3">
      <div className="flex items-center gap-2 mb-4">
        <Pill className="w-5 h-5 text-indigo-600" />
        <h3 className="font-bold text-slate-800">Medicamentos Actuales</h3>
      </div>

      {medicamentos.map((med, idx) => (
        <div
          key={idx}
          className="bg-white border border-gray-200 rounded-lg p-4 hover:shadow-sm transition-shadow"
        >
          <div className="flex items-start justify-between mb-2">
            <h4 className="font-semibold text-slate-800">{med.nombre}</h4>
            {med.activo === false && (
              <span className="px-2 py-1 bg-slate-100 text-slate-600 text-xs font-medium rounded">
                Inactivo
              </span>
            )}
          </div>

          <div className="space-y-2 text-sm text-slate-600">
            {/* Dosis */}
            {med.dosis && (
              <div className="flex items-center gap-2">
                <Pill className="w-4 h-4 text-indigo-500 flex-shrink-0" />
                <span>
                  <span className="font-medium">Dosis:</span> {med.dosis}
                </span>
              </div>
            )}

            {/* Frecuencia */}
            {med.frecuencia && (
              <div className="flex items-center gap-2">
                <Clock className="w-4 h-4 text-indigo-500 flex-shrink-0" />
                <span>
                  <span className="font-medium">Frecuencia:</span> {med.frecuencia}
                </span>
              </div>
            )}

            {/* Indicaciones */}
            {med.indicaciones && (
              <div className="flex items-start gap-2">
                <AlertCircle className="w-4 h-4 text-amber-500 flex-shrink-0 mt-0.5" />
                <span>
                  <span className="font-medium">Indicaciones:</span> {med.indicaciones}
                </span>
              </div>
            )}

            {/* Observaciones */}
            {med.observaciones && (
              <p className="text-slate-500 italic bg-slate-50 p-2 rounded">
                📝 {med.observaciones}
              </p>
            )}
          </div>
        </div>
      ))}

      <p className="text-xs text-slate-500 mt-4 p-3 bg-blue-50 rounded-lg border border-blue-200">
        💡 <strong>Importante:</strong> Reporta cualquier reacción adversa a tu fisioterapeuta
        inmediatamente.
      </p>
    </div>
  );
}
