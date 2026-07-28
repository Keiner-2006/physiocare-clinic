import { Edit2, Trash2, Stethoscope, FileText } from 'lucide-react';

export default function EspecialidadCard({ especialidad, onEdit, onDelete, loading = false }) {
  return (
    <div
      className="group bg-white rounded-2xl shadow-sm hover:shadow-xl transition-all duration-300 overflow-hidden border border-slate-100"
      onMouseEnter={e => e.currentTarget.style.transform = "translateY(-4px)"}
      onMouseLeave={e => e.currentTarget.style.transform = "translateY(0)"}
    >
      {/* Header con gradiente teal */}
      <div
        className="h-1.5"
        style={{ background: "linear-gradient(135deg, #0d9488, #6366f1)" }}
      ></div>

      <div className="p-5">
        {/* Icono y título */}
        <div className="flex items-start justify-between mb-4">
          <div className="flex items-center gap-3 flex-1">
            <div
              className="p-3 rounded-xl group-hover:scale-110 transition-transform shadow-md"
              style={{
                background: "linear-gradient(135deg, rgba(13,148,136,0.15), rgba(99,102,241,0.1))",
                boxShadow: "0 4px 12px rgba(13,148,136,0.15)"
              }}
            >
              <Stethoscope size={22} style={{ color: "#0d9488" }} />
            </div>
            <div className="flex-1">
              <h3 className="text-lg font-bold text-slate-800 group-hover:text-teal-700 transition-colors line-clamp-1">
                {especialidad.nombreEspecialidad}
              </h3>
            </div>
          </div>
        </div>

        {/* Descripción */}
        <p className="text-slate-500 text-sm leading-relaxed mb-4 line-clamp-2">
          {especialidad.descripcion}
        </p>

        {/* Metadata - Estilo moderno */}
        <div className="flex items-center justify-between mb-5">
          <div className="flex items-center gap-2 text-xs font-mono text-slate-500 bg-slate-50 px-2.5 py-1.5 rounded-lg border border-slate-100">
            <FileText className="h-3.5 w-3.5" />
            ID: {especialidad.id}
          </div>
        </div>

        {/* Acciones - Botones modernos estilo fisioterapeutas/pacientes */}
        <div className="flex gap-2">
          <button
            onClick={() => onEdit(especialidad)}
            disabled={loading}
            className="flex-1 flex items-center justify-center gap-2 px-3 py-2.5 text-white rounded-xl text-sm font-semibold transition-all hover:-translate-y-0.5 disabled:opacity-50 group/btn"
            style={{
              background: "linear-gradient(135deg, #0d9488, #0f766e)",
              boxShadow: "0 4px 10px rgba(13,148,136,0.25)"
            }}
          >
            <Edit2 size={16} className="group-hover/btn:rotate-6 transition-transform" />
            Editar
          </button>
          <button
            onClick={() => onDelete(especialidad.id)}
            disabled={loading}
            className="flex-1 flex items-center justify-center gap-2 px-3 py-2.5 text-red-600 bg-red-50 hover:bg-red-100 rounded-xl text-sm font-semibold transition-all border border-red-100 hover:border-red-200 group/btn"
          >
            <Trash2 size={16} className="group-hover/btn:scale-110 transition-transform" />
            Eliminar
          </button>
        </div>
      </div>
    </div>
  );
}
