import { useEffect, useState } from "react";
import { salasService } from "@/services/salasService";
import { AlertCircle, Loader, DoorOpen } from "lucide-react";

/**
 * Selector de salas con dropdown y búsqueda
 * @param {function} onChange - Callback al seleccionar una sala (recibe el ID)
 * @param {number} selectedId - ID de la sala actualmente seleccionada
 * @param {boolean} required - Si es requerido (para sesiones, por ejemplo)
 * @param {string} className - Clases CSS adicionales
 */
export default function SalaSelector({
  onChange,
  selectedId = null,
  required = false,
  className = "",
}) {
  const [salas, setSalas] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [filtro, setFiltro] = useState("Disponible");

  // Cargar salas al montar el componente
  useEffect(() => {
    const cargarSalas = async () => {
      setLoading(true);
      setError(null);
      try {
        const datos = await salasService.getByEstado(filtro);
        setSalas(datos || []);
      } catch (err) {
        console.error("Error cargando salas:", err);
        setError("Error al cargar las salas disponibles");
        setSalas([]);
      } finally {
        setLoading(false);
      }
    };

    cargarSalas();
  }, [filtro]);

  const handleChange = (e) => {
    const id = parseInt(e.target.value);
    onChange(id || null);
  };

  const salaSeleccionada = salas.find((s) => s.id === selectedId);

  return (
    <div className={`space-y-2 ${className}`}>
      <label className="block text-sm font-medium text-slate-700">
        <div className="flex items-center gap-2">
          <DoorOpen className="w-4 h-4" />
          Sala
          {required && <span className="text-red-500">*</span>}
        </div>
      </label>

      {error && (
        <div className="flex items-center gap-2 p-3 bg-red-50 border border-red-200 rounded-lg">
          <AlertCircle className="w-4 h-4 text-red-600 flex-shrink-0" />
          <p className="text-sm text-red-700">{error}</p>
        </div>
      )}

      <div className="space-y-2">
        {/* Filtro de estado */}
        <div className="flex flex-wrap gap-2">
          {["Disponible", "Ocupada", "Mantenimiento"].map((estado) => (
            <button
              key={estado}
              type="button"
              onClick={() => setFiltro(estado)}
              className={`px-3 py-1.5 text-[10px] font-bold uppercase tracking-wider rounded-xl transition-all border ${filtro === estado
                  ? "bg-indigo-600 text-white border-indigo-600 shadow-sm"
                  : "bg-white text-slate-500 border-slate-200 hover:border-indigo-300 hover:text-indigo-600 hover:bg-slate-50"
                }`}
            >
              {estado}
            </button>
          ))}
        </div>

        {/* Selector */}
        <select
          value={selectedId || ""}
          onChange={handleChange}
          disabled={loading || error}
          className={`w-full px-4 py-2 border rounded-lg appearance-none bg-white cursor-pointer transition-colors ${error || loading
            ? "bg-slate-50 text-slate-400 border-slate-200"
            : "border-slate-300 text-slate-900 hover:border-indigo-400 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-200"
            } ${selectedId ? "border-indigo-500" : ""}`}
        >
          <option value="">
            {loading ? "Cargando salas..." : "Selecciona una sala"}
          </option>
          {salas.map((sala) => (
            <option key={sala.id} value={sala.id}>
              {sala.nombre} ({sala.tipo})
              {sala.ubicacion && ` - ${sala.ubicacion}`}
            </option>
          ))}
        </select>
      </div>

      {/* Información de la sala seleccionada */}
      {salaSeleccionada && (
        <div className="p-3 bg-indigo-50 border border-indigo-200 rounded-lg">
          <p className="text-sm font-medium text-indigo-900">
            {salaSeleccionada.nombre}
          </p>
          <div className="flex items-center gap-2 mt-1">
            <span className="text-xs text-indigo-700">
              {salaSeleccionada.tipo}
            </span>
            {salaSeleccionada.ubicacion && (
              <span className="text-xs text-indigo-600">
                • {salaSeleccionada.ubicacion}
              </span>
            )}
          </div>
          <p
            className={`text-xs font-semibold mt-2 ${salaSeleccionada.estado === "Disponible"
              ? "text-emerald-700"
              : salaSeleccionada.estado === "Ocupada"
                ? "text-blue-700"
                : "text-amber-700"
              }`}
          >
            Estado: {salaSeleccionada.estado}
          </p>
        </div>
      )}

      {!loading && !error && salas.length === 0 && (
        <div className="p-3 bg-amber-50 border border-amber-200 rounded-lg">
          <p className="text-sm text-amber-700">
            Sin salas {filtro.toLowerCase()} disponibles
          </p>
        </div>
      )}

      {required && (
        <p className="text-xs text-slate-500">
          ⚠️ Seleccionar una sala es obligatorio para crear sesiones
        </p>
      )}
    </div>
  );
}
