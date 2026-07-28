import { Clock, AlertCircle, Trash2, UserCheck, Stethoscope, Calendar } from "lucide-react";
import { formatDistanceToNow } from "date-fns";
import { es } from "date-fns/locale";

/**
 * Card para mostrar un paciente en la lista de espera de diagnóstico.
 *
 * DTO esperado (ListaEsperaDiagnosticoDto):
 * {
 *   id, pacienteId, paciente{}, fechaRegistro, prioridad, notas,
 *   estado ("Pendiente"|"EnEspera"|"Asignado"),
 *   fisioterapeutaAsignadoId, fisioterapeutaAsignadoNombre, fechaAsignacion
 * }
 *
 * @param {object}   item       - Registro de lista de espera (DTO real)
 * @param {function} onTomar    - Fisio: asignar/tomar al paciente
 * @param {function} onCancelar - Remover de la lista
 * @param {boolean}  isLoading  - Spinner de carga para esta card
 * @param {boolean}  esFisio    - Si el usuario es fisioterapeuta (muestra botón Tomar)
 */
export default function ListaEsperaCard({
  item,
  // retrocompatibilidad — la página pasaba 'paciente' antes
  paciente: itemLegacy,
  onTomar,
  onCancelar,
  isLoading = false,
  esFisio = false,
}) {
  // Acepta ambas props para no romper código existente
  const data = item ?? itemLegacy;
  if (!data) return null;

  const PRIORIDADES = {
    1: { label: "Normal", bg: "rgba(99,102,241,0.08)", color: "#6366f1", border: "rgba(99,102,241,0.2)" },
    2: { label: "Urgente", bg: "rgba(239,68,68,0.08)", color: "#dc2626", border: "rgba(239,68,68,0.2)" },
  };

  const ESTADOS = {
    Pendiente: { label: "Pendiente", bg: "rgba(245,158,11,0.08)", color: "#d97706", border: "rgba(245,158,11,0.2)" },
    EnEspera: { label: "En Espera", bg: "rgba(99,102,241,0.08)", color: "#6366f1", border: "rgba(99,102,241,0.2)" },
    Asignado: { label: "Asignado", bg: "rgba(16,185,129,0.08)", color: "#059669", border: "rgba(16,185,129,0.2)" },
  };

  const estado = ESTADOS[data.estado] ?? ESTADOS.Pendiente;
  const prioridad = PRIORIDADES[data.prioridad] ?? PRIORIDADES[1];
  const estaAsignado = data.estado === "Asignado" && !!data.fisioterapeutaAsignadoId;

  const fechaRegistro = data.fechaRegistro ? new Date(data.fechaRegistro) : null;
  const tiempoEnEspera = fechaRegistro
    ? formatDistanceToNow(fechaRegistro, { locale: es, addSuffix: true })
    : "–";

  // Nombre del paciente desde el objeto anidado
  const nombrePaciente = data.paciente
    ? `${data.paciente.primer_Nombre ?? ""} ${data.paciente.primer_Apellido ?? ""}`.trim()
    : `Paciente #${data.pacienteId}`;

  const docPaciente = data.paciente?.numero_Documento ?? "";

  const iniciales = nombrePaciente
    .split(" ")
    .slice(0, 2)
    .map((n) => n[0])
    .join("")
    .toUpperCase();

  return (
    <div
      className="bg-white rounded-2xl border border-slate-100 p-5 shadow-sm hover:shadow-md transition-all duration-200"
      style={{ borderLeft: `3px solid ${estaAsignado ? "#10b981" : prioridad.color}` }}
    >
      {/* ── Header ── */}
      <div className="flex items-start justify-between mb-3 gap-2">
        <div className="flex items-center gap-3 flex-1 min-w-0">
          <div
            className="h-10 w-10 rounded-xl flex items-center justify-center text-white text-sm font-bold flex-shrink-0"
            style={{ background: "linear-gradient(135deg, #0d9488, #6366f1)" }}
          >
            {iniciales}
          </div>
          <div className="min-w-0">
            <p className="font-semibold text-slate-800 truncate">{nombrePaciente}</p>
            {docPaciente && <p className="text-xs text-slate-400 font-mono">{docPaciente}</p>}
          </div>
        </div>

        {/* Badges prioridad + estado */}
        <div className="flex flex-col items-end gap-1 flex-shrink-0">
          <span
            className="px-2 py-0.5 rounded-lg text-xs font-semibold"
            style={{ background: prioridad.bg, color: prioridad.color, border: `1px solid ${prioridad.border}` }}
          >
            {prioridad.label}
          </span>
          <span
            className="px-2 py-0.5 rounded-lg text-xs font-semibold"
            style={{ background: estado.bg, color: estado.color, border: `1px solid ${estado.border}` }}
          >
            {estado.label}
          </span>
        </div>
      </div>

      {/* ── Tiempo + notas ── */}
      <div className="flex items-center gap-2 text-xs text-slate-500 mb-3">
        <Clock className="w-3.5 h-3.5 text-amber-400" />
        <span>Registrado {tiempoEnEspera}</span>
      </div>

      {data.notas && (
        <div
          className="rounded-xl px-3 py-2 mb-3 text-xs"
          style={{ background: "rgba(99,102,241,0.05)", border: "1px solid rgba(99,102,241,0.12)" }}
        >
          <span className="font-semibold text-indigo-700">Notas: </span>
          <span className="text-slate-600">{data.notas}</span>
        </div>
      )}

      {/* ── Fisio asignado ── */}
      {estaAsignado && data.fisioterapeutaAsignadoNombre && (
        <div
          className="rounded-xl px-3 py-2 mb-3 flex items-center gap-2 text-xs"
          style={{ background: "rgba(16,185,129,0.06)", border: "1px solid rgba(16,185,129,0.15)" }}
        >
          <UserCheck className="w-4 h-4 text-emerald-600 flex-shrink-0" />
          <div>
            <span className="text-emerald-700 font-medium">Asignado a </span>
            <span className="text-emerald-900 font-semibold">{data.fisioterapeutaAsignadoNombre}</span>
          </div>
        </div>
      )}

      {/* ── Actions ── */}
      <div className="flex gap-2 pt-3 border-t border-slate-50">
        {!estaAsignado ? (
          <button
            onClick={() => onTomar(data.id)}
            disabled={isLoading}
            className="flex-1 flex items-center justify-center gap-2 px-3 py-2 rounded-xl text-sm font-semibold text-white transition-all disabled:opacity-50"
            style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 4px 10px rgba(13,148,136,0.25)" }}
          >
            <Stethoscope className="w-4 h-4" />
            Tomar paciente
          </button>
        ) : (
          <button
            disabled
            className="flex-1 flex items-center justify-center gap-2 px-3 py-2 rounded-xl text-sm font-semibold"
            style={{ background: "rgba(16,185,129,0.1)", color: "#059669", border: "1px solid rgba(16,185,129,0.2)" }}
          >
            <UserCheck className="w-4 h-4" />
            Asignado
          </button>
        )}

        <button
          onClick={() => onCancelar(data.id)}
          disabled={isLoading}
          className="px-3 py-2 rounded-xl text-sm font-medium transition-all disabled:opacity-50"
          style={{ background: "rgba(239,68,68,0.06)", color: "#dc2626", border: "1px solid rgba(239,68,68,0.15)" }}
          title="Remover de la lista"
        >
          <Trash2 className="w-4 h-4" />
        </button>
      </div>
    </div>
  );
}
