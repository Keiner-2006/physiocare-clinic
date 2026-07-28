import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { listaEsperaService } from "@/services/listaEsperaService";
import { useAuth } from "@/hooks/useAuth";
import {
  Clock,
  Plus,
  ArrowLeft,
  AlertCircle,
  Loader,
  Filter,
  Users,
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import EmptyState from "@/components/ui/EmptyState";
import ListaEsperaCard from "@/components/diagnostico/ListaEsperaCard";
import AgregarAListaEsperaModal from "@/components/diagnostico/AgregarAListaEsperaModal";

export default function ListaEsperaDiagnosticoPage() {
  const navigate = useNavigate();
  const { user, isRecepcionista, isFisio, isAdmin } = useAuth();
  const [listaEspera, setListaEspera] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  // Estados reales de la API: "Pendiente", "EnEspera", "Asignado"
  const [filtro, setFiltro] = useState("todos");
  const [error, setError] = useState(null);
  const [actionLoading, setActionLoading] = useState(null);

  // Puede agregar pacientes: Recepcionista y Admin
  const puedeAgregar = isRecepcionista || isAdmin;

  // Cargar lista de espera
  const cargarLista = async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await listaEsperaService.getAll();
      setListaEspera(data || []);
    } catch (err) {
      console.error("Error cargando lista de espera:", err);
      setError("Error al cargar la lista de espera");
      setListaEspera([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarLista();
  }, []);

  // Filtrar según estado — usa los estados reales de la API
  const listaFiltrada = listaEspera.filter((item) => {
    if (filtro === "pendientes") return item.estado === "Pendiente";
    if (filtro === "enEspera") return item.estado === "EnEspera";
    if (filtro === "asignados") return item.estado === "Asignado";
    return true;
  });

  const handleTomar = async (id) => {
    setActionLoading(id);
    try {
      await listaEsperaService.asignarFisioterapeuta(id, user?.id);
      await cargarLista();
    } catch (err) {
      console.error("Error asignando paciente:", err);
      setError("Error al asignar paciente");
    } finally {
      setActionLoading(null);
    }
  };

  const handleCancelar = async (id) => {
    if (!confirm("¿Deseas cancelar este registro de lista de espera?")) {
      return;
    }

    setActionLoading(id);
    try {
      await listaEsperaService.remover(id);
      await cargarLista();
    } catch (err) {
      console.error("Error cancelando:", err);
      setError("Error al cancelar el registro");
    } finally {
      setActionLoading(null);
    }
  };

  const handleModalSuccess = () => {
    setShowModal(false);
    cargarLista();
  };

  // Contadores por estado real
  const contadores = {
    total: listaEspera.length,
    pendientes: listaEspera.filter((i) => i.estado === "Pendiente").length,
    enEspera: listaEspera.filter((i) => i.estado === "EnEspera").length,
    asignados: listaEspera.filter((i) => i.estado === "Asignado").length,
  };

  return (
    <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
      style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
      <div className="max-w-6xl mx-auto space-y-6">
        {/* Header */}
        <div className="rounded-2xl p-6 shadow-lg flex flex-col sm:flex-row sm:items-center justify-between gap-4"
          style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)" }}>
          <div className="flex items-center gap-4">
            <div className="h-14 w-14 rounded-2xl flex items-center justify-center shadow-lg"
              style={{ background: "linear-gradient(135deg, #f59e0b, #d97706)", boxShadow: "0 8px 20px rgba(245,158,11,0.3)" }}>
              <Clock className="w-7 h-7 text-white" />
            </div>
            <div>
              <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">Lista de Espera — Diagnóstico</h1>
              <p className="text-sm text-slate-500 mt-0.5">
                <span className="font-semibold text-teal-700">{contadores.pendientes}</span> pacientes pendientes de evaluación
              </p>
            </div>
          </div>
          {puedeAgregar && (
            <button onClick={() => setShowModal(true)}
              className="flex items-center gap-2 px-5 py-2.5 rounded-xl text-white font-semibold text-sm transition-all hover:-translate-y-0.5"
              style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
              <Plus className="w-4 h-4" />Agregar Paciente
            </button>
          )}
        </div>

        {/* Stats mini */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          {[
            { label: "Total en espera", value: contadores.total, icon: Users, color: "#6366f1", bg: "rgba(99,102,241,0.08)" },
            { label: "Pendientes", value: contadores.pendientes, icon: Clock, color: "#f59e0b", bg: "rgba(245,158,11,0.08)" },
            { label: "En Espera", value: contadores.enEspera, icon: Clock, color: "#6366f1", bg: "rgba(99,102,241,0.08)" },
            { label: "Asignados", value: contadores.asignados, icon: Users, color: "#10b981", bg: "rgba(16,185,129,0.08)" },
          ].map(({ label, value, icon: Icon, color, bg }) => (
            <div key={label} className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100 flex items-center gap-3">
              <div className="h-12 w-12 rounded-xl flex items-center justify-center flex-shrink-0" style={{ background: bg }}>
                <Icon className="h-6 w-6" style={{ color }} />
              </div>
              <div>
                <p className="text-2xl font-extrabold text-slate-800">{value}</p>
                <p className="text-xs text-slate-500 font-medium">{label}</p>
              </div>
            </div>
          ))}
        </div>

        {/* Filters */}
        <div className="bg-white rounded-2xl border border-slate-100 p-4 shadow-sm flex flex-wrap items-center gap-3">
          <span className="text-xs font-bold uppercase tracking-wider text-slate-400 mr-1">Filtrar:</span>
          {[
            { val: "todos", label: "Todos", activeStyle: { bg: "rgba(13,148,136,0.1)", color: "#0f766e", border: "rgba(13,148,136,0.25)" } },
            { val: "pendientes", label: "Pendientes", activeStyle: { bg: "rgba(245,158,11,0.1)", color: "#d97706", border: "rgba(245,158,11,0.25)" } },
            { val: "enEspera", label: "En Espera", activeStyle: { bg: "rgba(99,102,241,0.1)", color: "#6366f1", border: "rgba(99,102,241,0.25)" } },
            { val: "asignados", label: "Asignados", activeStyle: { bg: "rgba(16,185,129,0.1)", color: "#059669", border: "rgba(16,185,129,0.25)" } },
          ].map(({ val, label, activeStyle }) => (
            <button key={val} onClick={() => setFiltro(val)}
              className="px-4 py-1.5 text-sm font-medium rounded-xl border transition-all duration-200"
              style={filtro === val
                ? { background: activeStyle.bg, color: activeStyle.color, border: `1px solid ${activeStyle.border}` }
                : { background: "#fff", color: "#64748b", border: "1px solid #e2e8f0" }}>
              {label}
            </button>
          ))}
        </div>

        {/* Error */}
        {error && (
          <div className="p-4 rounded-2xl flex gap-2 text-sm" style={{ background: "rgba(239,68,68,0.06)", border: "1px solid rgba(239,68,68,0.2)" }}>
            <AlertCircle className="w-5 h-5 text-red-500 flex-shrink-0 mt-0.5" />
            <span className="text-red-700">{error}</span>
          </div>
        )}

        {/* Content */}
        {loading ? (
          <div className="bg-white rounded-2xl border border-slate-100 p-12"><LoadingSpinner /></div>
        ) : !loading && (
          <>
            {listaFiltrada.length === 0 ? (
              <div className="bg-white rounded-2xl border border-slate-100 p-12">
                <EmptyState title={filtro === "todos" ? "Lista de espera vacía" : `No hay pacientes ${filtro}`}
                  message="No hay pacientes en la lista de espera" />
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {listaFiltrada.map(item => (
                  // Usa prop 'item' (nuevo DTO) en lugar de 'paciente' (legacy)
                  <ListaEsperaCard
                    key={item.id}
                    item={item}
                    onTomar={handleTomar}
                    onCancelar={handleCancelar}
                    isLoading={actionLoading === item.id}
                  />
                ))}
              </div>
            )}
          </>
        )}
      </div>

      {showModal && (
        <AgregarAListaEsperaModal onClose={() => setShowModal(false)} onSuccess={handleModalSuccess} />
      )}
    </div>
  );

}
