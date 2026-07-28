import { useState, useEffect, useCallback } from "react";
import { useNavigate } from "react-router-dom";
import { terapiasService } from "@/services/terapiasService";
import {
  ArrowLeft,
  Settings,
  AlertCircle,
  Plus,
  Edit,
  Trash2,
  Eye,
  EyeOff,
  Activity,
  CheckCircle,
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import especialidadesService from "@/services/especialidadesService";

// Helper to convert HH:mm:ss to minutes
const timeToMinutes = (timeString) => {
  if (!timeString || typeof timeString !== 'string') return 0;
  const parts = timeString.split(':');
  if (parts.length < 2) return parseInt(timeString) || 0;
  const hours = parseInt(parts[0]) || 0;
  const minutes = parseInt(parts[1]) || 0;
  return hours * 60 + minutes;
};

// Helper to convert minutes to HH:mm:ss
const minutesToTime = (minutos) => {
  const mins = parseInt(minutos) || 0;
  const hours = Math.floor(mins / 60);
  const remainingMins = mins % 60;
  return `${String(hours).padStart(2, '0')}:${String(remainingMins).padStart(2, '0')}:00`;
};

export default function TiposTerapiaPage() {
  const navigate = useNavigate();
  const [tipos, setTipos] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [editingId, setEditingId] = useState(null);
  const [formData, setFormData] = useState({
    nombreTerapia: "",
    descripcion: "",
    duracion_Estandar: 60,
    materiales_Fijos: "",
    es_activo: true,
    especialidadesIds: [],
  });
  const [especialidades, setEspecialidades] = useState([]);
  const [isCreating, setIsCreating] = useState(false);

  // Cargar tipos de terapia y especialidades
  const cargarDatos = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [tiposData, espData] = await Promise.all([
        terapiasService.getAll(),
        especialidadesService.getAll()
      ]);
      setTipos(tiposData || []);
      if (espData.success) {
        setEspecialidades(espData.data || []);
      }
    } catch (err) {
      console.error("Error cargando datos:", err);
      // ... error handling
    } finally {
      setLoading(false);
    }
  }, [navigate]);

  useEffect(() => {
    cargarDatos();
  }, [cargarDatos]);

  const handleEdit = (tipo) => {
    setEditingId(tipo.id);
    setFormData({
      ...tipo,
      duracion_Estandar: timeToMinutes(tipo.duracion_Estandar),
      especialidadesIds: tipo.especialidades?.map(e => e.id) || []
    });
    setIsCreating(false);
  };

  const handleCreate = () => {
    setEditingId(null);
    setFormData({
      nombreTerapia: "",
      descripcion: "",
      duracion_Estandar: 60,
      materiales_Fijos: "",
      es_activo: true,
      especialidadesIds: [],
    });
    setIsCreating(true);
  };

  const handleCancel = () => {
    setEditingId(null);
    setIsCreating(false);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError(null);

    try {
      // Convertir minutos a formato HH:mm:ss usando el helper
      const duracionFormato = minutesToTime(formData.duracion_Estandar);

      const dataToSend = {
        nombreTerapia: formData.nombreTerapia,
        descripcion: formData.descripcion,
        duracion_Estandar: duracionFormato, // Formato HH:mm:ss
        materiales_Fijos: formData.materiales_Fijos,
        es_activo: formData.es_activo ?? true,
        especialidadesIds: formData.especialidadesIds || [], // Nueva relación
        ...(editingId && { id: editingId }) // Importante para el backend PUT
      };

      let result;
      if (isCreating) {
        result = await terapiasService.create(dataToSend);
        setTipos([...tipos, result]);
      } else {
        result = await terapiasService.update(editingId, dataToSend);
        setTipos(tipos.map((t) => (t.id === editingId ? result : t)));
      }

      handleCancel();
    } catch (err) {
      console.error("Error guardando:", err);
      setError(err.message || `Error al ${isCreating ? 'crear' : 'actualizar'} la terapia`);
    }
  };

  const handleDelete = async (id) => {
    if (!confirm("¿Estás seguro de que deseas eliminar este tipo de terapia?")) {
      return;
    }

    try {
      await terapiasService.delete(id);
      setTipos(tipos.filter((t) => t.id !== id));
      setError(null);
    } catch (err) {
      console.error("Error eliminando:", err);
      setError("No se pudo eliminar la terapia. Intenta de nuevo.");
    }
  };

  const handleToggleActivo = async (tipo) => {
    try {
      const updated = { ...tipo, es_activo: !tipo.es_activo };
      await terapiasService.update(tipo.id, updated);
      setTipos(tipos.map((t) => (t.id === tipo.id ? updated : t)));
      setError(null);
    } catch (err) {
      console.error("Error actualizando:", err);
      setError("No se pudo cambiar el estado de la terapia");
    }
  };

  return (
    <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
      <div className="max-w-5xl mx-auto">
        {/* Header Section - Matching project design */}
        <div className="bg-gradient-to-r from-teal-600 to-teal-700 rounded-xl p-6 mb-8 shadow-lg shadow-teal-500/20">
          <div className="flex items-center gap-4">
            <button
              onClick={() => navigate("/app/dashboard")}
              className="p-2 rounded-lg hover:bg-white/20 transition-colors"
            >
              <ArrowLeft className="w-6 h-6 text-white" />
            </button>
            <div className="p-3 bg-white/20 rounded-xl">
              <Activity className="w-8 h-8 text-white" />
            </div>
            <div>
              <h1 className="text-2xl font-bold text-white tracking-tight">
                Tipos de Terapia
              </h1>
              <p className="text-teal-100 text-sm mt-1">
                Gestión de tipos de terapia disponibles en FisioTrack
              </p>
            </div>
          </div>
        </div>

        {/* Error */}
        {error && (
          <div className="p-4 bg-red-50 border border-red-200 rounded-xl text-red-700 text-sm flex gap-2 mb-6">
            <AlertCircle className="w-5 h-5 flex-shrink-0 mt-0.5" />
            {error}
          </div>
        )}

        {/* Actions */}
        <div className="mb-6 flex justify-end">
          <button
            onClick={handleCreate}
            className="px-4 py-2 bg-teal-600 text-white rounded-lg text-sm font-medium hover:bg-teal-700 transition-colors flex items-center gap-2 shadow-md hover:shadow-lg"
          >
            <Plus className="w-4 h-4" />
            Nuevo Tipo de Terapia
          </button>
        </div>

        {/* Form */}
        {(isCreating || editingId) && (
          <div className="bg-white rounded-xl border border-slate-200 p-6 mb-6 shadow-sm">
            <h2 className="text-lg font-semibold text-slate-800 mb-4">
              {isCreating ? "Crear nuevo tipo de terapia" : "Editar tipo de terapia"}
            </h2>

            <form onSubmit={handleSubmit} className="space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {/* Nombre de Terapia */}
                <div>
                  <label className="block text-sm font-medium text-slate-700 mb-1">
                    Nombre de Terapia *
                  </label>
                  <input
                    type="text"
                    value={formData.nombreTerapia}
                    onChange={(e) =>
                      setFormData({ ...formData, nombreTerapia: e.target.value })
                    }
                    required
                    className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all"
                    placeholder="Ej: Fisioterapia Deportiva"
                  />
                </div>

                {/* Duración Estándar */}
                <div>
                  <label className="block text-sm font-medium text-slate-700 mb-1">
                    Duración Estándar (minutos) *
                  </label>
                  <input
                    type="number"
                    min="15"
                    step="15"
                    value={formData.duracion_Estandar}
                    onChange={(e) =>
                      setFormData({
                        ...formData,
                        duracion_Estandar: parseInt(e.target.value),
                      })
                    }
                    required
                    className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all"
                  />
                </div>
              </div>

              {/* Descripción */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-1">
                  Descripción
                </label>
                <textarea
                  value={formData.descripcion}
                  onChange={(e) =>
                    setFormData({ ...formData, descripcion: e.target.value })
                  }
                  rows={3}
                  className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm resize-none transition-all"
                  placeholder="Descripción detallada del tipo de terapia..."
                />
              </div>

              {/* Materiales Fijos */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-1">
                  Materiales Fijos
                </label>
                <textarea
                  value={formData.materiales_Fijos}
                  onChange={(e) =>
                    setFormData({ ...formData, materiales_Fijos: e.target.value })
                  }
                  rows={2}
                  className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm resize-none transition-all"
                  placeholder="Ej: Camilla, Bandas elásticas, Pesas, etc."
                />
              </div>

              {/* Especialidades (Relación TerapiaEspecialidad) */}
              <div className="bg-slate-50/50 rounded-xl p-5 border border-slate-200">
                <label className="block text-sm font-bold text-slate-700 mb-3 border-b border-slate-200 pb-2">
                  Especialidades que pueden atender esta terapia
                </label>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                  {especialidades.map(esp => (
                    <label key={esp.id} className="flex items-center gap-3 p-3 bg-white rounded-lg border border-slate-100 cursor-pointer hover:bg-teal-50/50 transition-all select-none">
                      <input
                        type="checkbox"
                        checked={formData.especialidadesIds?.includes(esp.id)}
                        onChange={(e) => {
                          const ids = formData.especialidadesIds || [];
                          if (e.target.checked) {
                            setFormData({ ...formData, especialidadesIds: [...ids, esp.id] });
                          } else {
                            setFormData({ ...formData, especialidadesIds: ids.filter(id => id !== esp.id) });
                          }
                        }}
                        className="w-4 h-4 rounded text-teal-600 focus:ring-teal-500"
                      />
                      <div>
                        <p className="text-sm font-semibold text-slate-800 leading-none">{esp.nombreEspecialidad}</p>
                        <p className="text-[10px] text-slate-500 mt-1 line-clamp-1">{esp.descripcion}</p>
                      </div>
                    </label>
                  ))}
                  {especialidades.length === 0 && (
                    <p className="text-xs text-slate-400 italic col-span-2">No se encontraron especialidades registradas.</p>
                  )}
                </div>
              </div>

              {/* Botones */}
              <div className="flex gap-3 pt-4 border-t border-slate-200">
                <button
                  type="button"
                  onClick={handleCancel}
                  className="flex-1 px-4 py-2 rounded-lg border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors"
                >
                  Cancelar
                </button>
                <button
                  type="submit"
                  className="flex-1 px-4 py-2 rounded-lg bg-teal-600 text-white font-medium text-sm hover:bg-teal-700 transition-colors"
                >
                  {isCreating ? "Crear" : "Guardar cambios"}
                </button>
              </div>
            </form>
          </div>
        )}

        {/* Loading State */}
        {loading && (
          <div className="bg-white rounded-xl border border-slate-200 p-12">
            <LoadingSpinner />
          </div>
        )}

        {/* Table */}
        {!loading && (
          <div className="bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden">
            {tipos.length === 0 ? (
              <div className="p-16 text-center">
                <div className="inline-flex items-center justify-center w-20 h-20 rounded-2xl bg-teal-100 mb-6">
                  <Settings className="w-10 h-10 text-teal-600" />
                </div>
                <h3 className="text-2xl font-bold text-slate-800 mb-2">
                  No hay terapias registradas
                </h3>
                <p className="text-slate-500 text-sm mb-8 max-w-xs mx-auto">
                  Comienza agregando el primer tipo de terapia para que los fisioterapeutas puedan utilizarlo
                </p>
                <button
                  onClick={handleCreate}
                  className="inline-flex items-center gap-2 px-6 py-3 bg-teal-600 text-white rounded-lg font-medium hover:bg-teal-700 transition-all hover:shadow-lg shadow-teal-500/20"
                >
                  <Plus className="w-5 h-5" />
                  Crear Primera Terapia
                </button>
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full">
                  <thead>
                    <tr className="bg-slate-50 border-b border-slate-200">
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Nombre
                      </th>
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Descripción
                      </th>
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Duración
                      </th>
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Materiales
                      </th>
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Estado
                      </th>
                      <th className="px-6 py-4 text-right text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Acciones
                      </th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {tipos.map((tipo) => (
                      <tr
                        key={tipo.id}
                        className="hover:bg-slate-50 transition-colors"
                      >
                        <td className="px-6 py-4">
                          <p className="font-semibold text-slate-800">
                            {tipo.nombreTerapia}
                          </p>
                          <div className="flex flex-wrap gap-1 mt-1">
                            {tipo.especialidades?.map(e => (
                              <span key={e.id} className="px-1.5 py-0.5 bg-teal-50 text-teal-600 border border-teal-100 rounded text-[9px] font-bold uppercase">
                                {e.nombreEspecialidad}
                              </span>
                            ))}
                          </div>
                        </td>
                        <td className="px-6 py-4">
                          <p className="text-sm text-slate-600 max-w-xs truncate">
                            {tipo.descripcion || "-"}
                          </p>
                        </td>
                        <td className="px-6 py-4">
                          <span className="text-sm text-slate-700 font-medium">
                            {timeToMinutes(tipo.duracion_Estandar)} min
                          </span>
                        </td>
                        <td className="px-6 py-4">
                          <p className="text-sm text-slate-600 max-w-xs truncate">
                            {tipo.materiales_Fijos || "-"}
                          </p>
                        </td>
                        <td className="px-6 py-4">
                          <button
                            onClick={() => handleToggleActivo(tipo)}
                            className={`p-2 rounded-lg transition-colors ${tipo.es_activo
                              ? "bg-emerald-100 text-emerald-600 hover:bg-emerald-200"
                              : "bg-red-100 text-red-600 hover:bg-red-200"
                              }`}
                            title={
                              tipo.es_activo ? "Desactivar" : "Activar"
                            }
                          >
                            {tipo.es_activo ? (
                              <Eye className="w-4 h-4" />
                            ) : (
                              <EyeOff className="w-4 h-4" />
                            )}
                          </button>
                        </td>
                        <td className="px-6 py-4 text-right">
                          <div className="flex items-center justify-end gap-2">
                            <button
                              onClick={() => handleEdit(tipo)}
                              className="p-2 rounded-lg text-slate-400 hover:text-teal-600 hover:bg-teal-50 transition-all"
                              title="Editar"
                            >
                              <Edit className="w-4 h-4" />
                            </button>
                            <button
                              onClick={() => handleDelete(tipo.id)}
                              className="p-2 rounded-lg text-slate-400 hover:text-red-600 hover:bg-red-50 transition-all"
                              title="Eliminar"
                            >
                              <Trash2 className="w-4 h-4" />
                            </button>
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        )}
      </div>

      <footer className="mt-12 text-center text-sm text-slate-400">
        FisioTrack © 2024 - Administración de Tipos de Terapia
      </footer>
    </div>
  );
}
