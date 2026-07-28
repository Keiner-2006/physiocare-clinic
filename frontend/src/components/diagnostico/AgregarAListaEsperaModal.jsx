import { useState, useEffect } from "react";
import { X, Search, AlertCircle, Loader, CheckCircle, HelpCircle } from "lucide-react";
import { apiJson } from "@/services/api";
import { listaEsperaService } from "@/services/listaEsperaService";

const LOCALSTORAGE_KEY = 'fisiotrack_pacientes_cache';

/**
 * Modal para agregar un paciente a la lista de espera
 * @param {function} onClose - Callback para cerrar el modal
 * @param {function} onSuccess - Callback cuando se agrega exitosamente
 */
export default function AgregarAListaEsperaModal({ onClose, onSuccess }) {
  const [pacientes, setPacientes] = useState([]);
  const [pacientesEnEspera, setPacientesEnEspera] = useState([]);
  const [searchTerm, setSearchTerm] = useState("");
  const [selectedPaciente, setSelectedPaciente] = useState(null);
  const [prioridad, setPrioridad] = useState(1);
  const [notas, setNotas] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);

  // Estado para el modal de confirmación
  const [showConfirmModal, setShowConfirmModal] = useState(false);
  const [pendingPaciente, setPendingPaciente] = useState(null);
  const [pendingPrioridad, setPendingPrioridad] = useState(1);
  const [pendingNotas, setPendingNotas] = useState("");

  // Función para guardar pacientes en localStorage
  const savePacientesToLocal = (data) => {
    try {
      const cacheData = {
        pacientes: data,
        timestamp: new Date().getTime()
      };
      localStorage.setItem(LOCALSTORAGE_KEY, JSON.stringify(cacheData));
    } catch (e) {
      console.warn("Error guardando en localStorage:", e);
    }
  };

  // Función para obtener pacientes de localStorage
  const getPacientesFromLocal = () => {
    try {
      const cached = localStorage.getItem(LOCALSTORAGE_KEY);
      if (cached) {
        const { pacientes, timestamp } = JSON.parse(cached);
        // Usar cache si tiene menos de 1 hora
        if (new Date().getTime() - timestamp < 3600000) {
          return pacientes;
        }
      }
    } catch (e) {
      console.warn("Error leyendo localStorage:", e);
    }
    return null;
  };

  // Cargar pacientes sin diagnóstico y lista de espera actual
  useEffect(() => {
    const fetchData = async () => {
      setLoading(true);

      // Primero intentar cargar desde localStorage
      const cachedPacientes = getPacientesFromLocal();
      if (cachedPacientes && cachedPacientes.length > 0) {
        console.log("Cargando pacientes desde localStorage:", cachedPacientes.length);
        setPacientes(cachedPacientes);
      }

      try {
        // Intentar obtener pacientes desde el API
        let pacientesData = [];
        try {
          pacientesData = await apiJson("/api/Pacientes");
          console.log("Pacientes obtenidos del API:", pacientesData.length);

          // Guardar en localStorage
          savePacientesToLocal(pacientesData);
          setPacientes(pacientesData);
        } catch (e) {
          console.warn("Error del API, usando localStorage:", e);
          // Si falla el API pero tenemos cache, usarlo
          if (cachedPacientes && cachedPacientes.length > 0) {
            setPacientes(cachedPacientes);
          }
        }

        // Obtener lista de espera actual para saber quiénes ya están
        try {
          const enEspera = await listaEsperaService.getAll();
          setPacientesEnEspera(enEspera.map(e => e.pacienteId));
        } catch (e) {
          console.warn("Error obteniendo lista de espera:", e);
        }
      } catch (e) {
        console.error("Error cargando datos:", e);
        setError("Error al cargar pacientes");
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  const filteredPacientes = pacientes.filter((p) => {
    // Excluir pacientes que ya están en la lista de espera
    if (pacientesEnEspera.includes(p.id)) return false;

    const searchLower = searchTerm.toLowerCase();
    return (
      p.primer_Nombre?.toLowerCase().includes(searchLower) ||
      p.segundo_Nombre?.toLowerCase().includes(searchLower) ||
      p.primer_Apellido?.toLowerCase().includes(searchLower) ||
      p.segundo_Apellido?.toLowerCase().includes(searchLower) ||
      p.numero_Documento?.toLowerCase().includes(searchLower)
    );
  });

  // Preparar para mostrar el modal de confirmación
  const handlePrepararAgregar = (e) => {
    e.preventDefault();
    if (!selectedPaciente) {
      setError("Debe seleccionar un paciente");
      return;
    }
    // Guardar los datos pendientes y mostrar modal de confirmación
    setPendingPaciente(selectedPaciente);
    setPendingPrioridad(prioridad);
    setPendingNotas(notas);
    setShowConfirmModal(true);
    setError(null);
  };

  // Confirmar y agregar a la lista de espera
  const handleConfirmarAgregar = async () => {
    setSaving(true);
    setError(null);

    try {
      await listaEsperaService.agregarPaciente({
        pacienteId: pendingPaciente.id,
        prioridad: parseInt(pendingPrioridad),
        notas: pendingNotas || null,
      });

      setSelectedPaciente(null);
      setSearchTerm("");
      setPrioridad(1);
      setNotas("");
      setShowConfirmModal(false);
      onSuccess?.();
    } catch (err) {
      console.error("Error agregando paciente a lista:", err);
      setError(err.message || "Error al agregar paciente a la lista");
      setShowConfirmModal(false);
    } finally {
      setSaving(false);
    }
  };

  // Cancelar y cerrar modal de confirmación
  const handleCancelarConfirmacion = () => {
    setShowConfirmModal(false);
    // El usuario puede agregar manualmente desde la lista de espera
  };

  return (
    <>
      <div className="fixed inset-0 bg-black/50 flex items-center justify-center p-4 z-50 animate-fade-in">
        <div className="bg-white rounded-2xl shadow-2xl max-w-md w-full max-h-[90vh] flex flex-col overflow-hidden">
          {/* Header */}
          <div className="flex items-center justify-between p-6 border-b border-slate-200 bg-slate-50">
            <div>
              <h2 className="text-xl font-bold text-slate-800">Agregar a Lista de Espera</h2>
              <p className="text-sm text-slate-500 mt-1">Diagnóstico pendiente</p>
            </div>
            <button
              onClick={onClose}
              className="p-2 hover:bg-slate-200 rounded-lg transition-colors"
            >
              <X className="w-5 h-5 text-slate-600" />
            </button>
          </div>

          {/* Content */}
          <div className="flex-1 overflow-y-auto p-6">
            <form onSubmit={handlePrepararAgregar} className="space-y-4">
              {/* Búsqueda de paciente */}
              <div className="relative">
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Seleccionar Paciente
                </label>
                <div className="relative">
                  <Search className="absolute left-3 top-3 w-4 h-4 text-slate-400" />
                  <input
                    type="text"
                    placeholder="Buscar por nombre o documento..."
                    value={searchTerm}
                    onChange={(e) => setSearchTerm(e.target.value)}
                    className="w-full pl-10 pr-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all"
                  />
                </div>

                {/* Dropdown de pacientes */}
                {searchTerm && (
                  <div className="absolute left-0 right-0 mt-1 bg-white border border-slate-300 rounded-lg shadow-lg z-10 max-h-48 overflow-y-auto">
                    {loading && (
                      <div className="p-4 text-center text-slate-500 flex items-center justify-center gap-2">
                        <Loader className="w-4 h-4 animate-spin" />
                        Cargando...
                      </div>
                    )}
                    {!loading && filteredPacientes.length === 0 && (
                      <div className="p-4 text-center text-slate-500 text-sm">
                        No se encontraron pacientes disponibles
                      </div>
                    )}
                    {filteredPacientes.map((p) => (
                      <button
                        key={p.id}
                        type="button"
                        onClick={() => {
                          setSelectedPaciente(p);
                          setSearchTerm("");
                        }}
                        className="w-full text-left px-4 py-2 hover:bg-indigo-50 transition-colors border-b border-slate-100 last:border-0"
                      >
                        <p className="font-medium text-slate-800">
                          {p.primer_Nombre} {p.primer_Apellido}
                        </p>
                        <p className="text-xs text-slate-500">{p.numero_Documento}</p>
                      </button>
                    ))}
                  </div>
                )}
              </div>

              {/* Paciente seleccionado */}
              {selectedPaciente && (
                <div className="bg-indigo-50 rounded-lg p-3 border border-indigo-200">
                  <p className="font-medium text-indigo-900 text-sm">
                    {selectedPaciente.primer_Nombre} {selectedPaciente.primer_Apellido}
                  </p>
                  <p className="text-xs text-indigo-700">{selectedPaciente.numero_Documento}</p>
                </div>
              )}

              {/* Prioridad */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Prioridad
                </label>
                <select
                  value={prioridad}
                  onChange={(e) => setPrioridad(e.target.value)}
                  className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all"
                >
                  <option value={1}>Normal</option>
                  <option value={2}>Urgente</option>
                </select>
              </div>

              {/* Notas */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Notas (opcional)
                </label>
                <textarea
                  value={notas}
                  onChange={(e) => setNotas(e.target.value)}
                  placeholder="Motivo de consulta, observaciones..."
                  rows={3}
                  className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm resize-none transition-all placeholder:text-slate-400"
                />
              </div>

              {/* Error */}
              {error && (
                <div className="p-3 bg-red-50 border border-red-200 rounded-lg flex gap-2 text-sm text-red-700">
                  <AlertCircle className="w-4 h-4 flex-shrink-0 mt-0.5" />
                  {error}
                </div>
              )}

              {/* Buttons */}
              <div className="flex gap-3 pt-4 border-t border-slate-200">
                <button
                  type="button"
                  onClick={onClose}
                  className="flex-1 px-4 py-2 rounded-lg border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors"
                >
                  Cancelar
                </button>
                <button
                  type="submit"
                  disabled={!selectedPaciente || saving}
                  className="flex-1 px-4 py-2 rounded-lg bg-indigo-600 text-white font-medium text-sm hover:bg-indigo-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
                >
                  {saving ? (
                    <>
                      <Loader className="w-4 h-4 animate-spin" />
                      Agregando...
                    </>
                  ) : (
                    "Continuar"
                  )}
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>

      {/* Modal de Confirmación */}
      {showConfirmModal && (
        <div className="fixed inset-0 bg-black/60 backdrop-blur-sm flex items-center justify-center p-4 z-[60] animate-fade-in">
          <div className="bg-white rounded-2xl shadow-2xl max-w-sm w-full p-6 animate-in zoom-in-95 duration-200">
            {/* Icono de confirmación */}
            <div className="flex justify-center mb-4">
              <div className="h-16 w-16 rounded-full flex items-center justify-center"
                style={{ background: "rgba(13,148,136,0.1)" }}>
                <HelpCircle className="h-8 w-8" style={{ color: "#0d9488" }} />
              </div>
            </div>

            {/* Título y descripción */}
            <div className="text-center mb-6">
              <h3 className="text-lg font-bold text-slate-800 mb-2">
                ¿Agregar a Lista de Espera?
              </h3>
              <p className="text-sm text-slate-500">
                El paciente <span className="font-semibold text-slate-700">{pendingPaciente?.primer_Nombre} {pendingPaciente?.primer_Apellido}</span> será agregado a la lista de espera para diagnóstico.
              </p>
              {pendingNotas && (
                <p className="text-xs text-slate-400 mt-2 italic">
                  Nota: {pendingNotas}
                </p>
              )}
            </div>

            {/* Botones */}
            <div className="flex gap-3">
              <button
                onClick={handleCancelarConfirmacion}
                disabled={saving}
                className="flex-1 px-4 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors"
              >
                No, agregar después
              </button>
              <button
                onClick={handleConfirmarAgregar}
                disabled={saving}
                className="flex-1 px-4 py-2.5 rounded-xl text-white font-medium text-sm transition-all flex items-center justify-center gap-2 disabled:opacity-50"
                style={{
                  background: "linear-gradient(135deg, #0d9488, #0f766e)",
                  boxShadow: "0 4px 12px rgba(13,148,136,0.35)"
                }}
              >
                {saving ? (
                  <>
                    <Loader className="w-4 h-4 animate-spin" />
                    Agregando...
                  </>
                ) : (
                  <>
                    <CheckCircle className="w-4 h-4" />
                    Sí, agregar
                  </>
                )}
              </button>
            </div>
          </div>
        </div>
      )}
    </>
  );
}
