import { AlertTriangle, AlertCircle } from "lucide-react";

/**
 * Componente para mostrar alergias de forma destacada
 * Muestra alertas críticas y leves de diferente manera
 */
export default function AlergiasAlert({ alergias = [] }) {
  if (!alergias || alergias.length === 0) {
    return null;
  }

  const alergiasC = alergias.filter(a => a.nivel === "CRÍTICA" || a.nivel === "CRITICAL");
  const alergiasLeves = alergias.filter(a => a.nivel !== "CRÍTICA" && a.nivel !== "CRITICAL");

  return (
    <div className="space-y-3">
      {/* Alergias críticas */}
      {alergiasC.length > 0 && (
        <div className="border-2 border-red-200 bg-red-50 rounded-lg p-4">
          <div className="flex items-start gap-3">
            <AlertTriangle className="w-5 h-5 text-red-600 flex-shrink-0 mt-0.5" />
            <div className="flex-1">
              <h3 className="font-bold text-red-900 mb-2">⚠️ Alergias Críticas</h3>
              <ul className="space-y-1">
                {alergiasC.map((alergia, idx) => (
                  <li key={idx} className="text-sm text-red-700 font-medium flex items-center gap-2">
                    <span className="w-2 h-2 bg-red-600 rounded-full"></span>
                    {alergia.nombre}
                  </li>
                ))}
              </ul>
            </div>
          </div>
        </div>
      )}

      {/* Alergias leves */}
      {alergiasLeves.length > 0 && (
        <div className="border border-amber-200 bg-amber-50 rounded-lg p-4">
          <div className="flex items-start gap-3">
            <AlertCircle className="w-5 h-5 text-amber-600 flex-shrink-0 mt-0.5" />
            <div className="flex-1">
              <h3 className="font-semibold text-amber-900 mb-2">Otras Alergias</h3>
              <ul className="space-y-1">
                {alergiasLeves.map((alergia, idx) => (
                  <li key={idx} className="text-sm text-amber-700 flex items-center gap-2">
                    <span className="w-2 h-2 bg-amber-600 rounded-full"></span>
                    {alergia.nombre}
                  </li>
                ))}
              </ul>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
