import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { tiposCitaService } from "@/services/tiposCitaService";
import { TIPOS_CITA_MOCK } from "@/lib/tiposCita";
import {
  ArrowLeft,
  Settings,
  AlertCircle,
  Loader,
  Plus,
  Edit,
  Trash2,
  Eye,
  EyeOff,
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import EmptyState from "@/components/ui/EmptyState";

export default function TiposCitaPage() {
  const navigate = useNavigate();
  const [tipos, setTipos] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [editingId, setEditingId] = useState(null);
  const [formData, setFormData] = useState({
    nombre: "",
    descripcion: "",
    duracion_minutos: 60,
    color_hex: "#FF9800",
    requiere_diagnostico: false,
    es_activo: true,
  });
  const [isCreating, setIsCreating] = useState(false);

  // Cargar tipos de cita
  const cargarTipos = async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await tiposCitaService.getAll();
      setTipos(data || []);
    } catch (err) {
      console.error("Error cargando tipos de cita:", err);
      setError("Error al cargar los tipos de cita");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarTipos();
  }, []);

  const handleEdit = (tipo) => {
    setEditingId(tipo.id);
    setFormData({ ...tipo });
    setIsCreating(false);
  };

  const handleCreate = () => {
    setEditingId(null);
    setFormData({
      nombre: "",
      descripcion: "",
      duracion_minutos: 60,
      color_hex: "#FF9800",
      requiere_diagnostico: false,
      es_activo: true,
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
      let result;
      if (isCreating) {
        result = await tiposCitaService.create(formData);
        setTipos([...tipos, result]);
      } else {
        result = await tiposCitaService.update(editingId, { ...formData, id: editingId });
        setTipos(tipos.map((t) => (t.id === editingId ? result : t)));
      }
      handleCancel();
    } catch (err) {
      console.error("Error guardando:", err);
      // Si el backend no está, emular persistencia local
      if (err.status === 404 || err.status === 0 || !err.status) {
        if (isCreating) {
          const newTipo = { ...formData, id: Math.max(0, ...tipos.map(t => t.id)) + 1 };
          setTipos([...tipos, newTipo]);
        } else {
          setTipos(tipos.map((t) => (t.id === editingId ? { ...formData, id: editingId } : t)));
        }
        handleCancel();
      } else {
        setError(err.message || "Error al guardar");
      }
    }
  };

  const handleDelete = async (id) => {
    if (!confirm("¿Estás seguro de que deseas eliminar este tipo de cita?")) {
      return;
    }

    try {
      await tiposCitaService.delete(id);
      setTipos(tipos.filter((t) => t.id !== id));
      setError(null);
    } catch (err) {
      console.error("Error eliminando:", err);
      if (err.status === 404 || err.status === 0 || !err.status) {
        setTipos(tipos.filter((t) => t.id !== id));
        setError(null);
      } else {
        setError("Error al eliminar");
      }
    }
  };

  const handleToggleActivo = async (tipo) => {
    try {
      const updated = { ...tipo, es_activo: !tipo.es_activo };
      await tiposCitaService.update(tipo.id, updated);
      setTipos(tipos.map((t) => (t.id === tipo.id ? updated : t)));
      setError(null);
    } catch (err) {
      console.error("Error actualizando:", err);
      if (err.status === 404 || err.status === 0 || !err.status) {
        const updated = { ...tipo, es_activo: !tipo.es_activo };
        setTipos(tipos.map((t) => (t.id === tipo.id ? updated : t)));
        setError(null);
      } else {
        setError("Error al actualizar");
      }
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 p-6 lg:p-8 font-sans animate-fade-in">
      <div className="max-w-4xl mx-auto">
        {/* Header */}
        <div className="flex items-center gap-4 mb-8">
          <button
            onClick={() => navigate("/app/dashboard")}
            className="p-2 rounded-lg hover:bg-slate-200 transition-colors"
          >
            <ArrowLeft className="w-6 h-6 text-slate-600" />
          </button>
          <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
            <Settings className="w-8 h-8" />
          </div>
          <div>
            <h1 className="text-3xl font-bold text-slate-800 tracking-tight">
              Tipos de Cita
            </h1>
            <p className="text-slate-500 text-sm mt-1">
              Gestión de tipos de cita disponibles
            </p>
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
          {!isCreating && !editingId && (
            <button
              onClick={handleCreate}
              className="px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm font-medium hover:bg-indigo-700 transition-colors flex items-center gap-2"
            >
              <Plus className="w-4 h-4" />
              Nuevo Tipo
            </button>
          )}
        </div>

        {/* Form */}
        {(isCreating || editingId) && (
          <div className="bg-white rounded-xl border border-slate-200 p-6 mb-6 shadow-sm">
            <h2 className="text-lg font-semibold text-slate-800 mb-4">
              {isCreating ? "Crear nuevo tipo de cita" : "Editar tipo de cita"}
            </h2>

            <form onSubmit={handleSubmit} className="space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {/* Nombre */}
                <div>
                  <label className="block text-sm font-medium text-slate-700 mb-1">
                    Nombre *
                  </label>
                  <input
                    type="text"
                    value={formData.nombre}
                    onChange={(e) =>
                      setFormData({ ...formData, nombre: e.target.value })
                    }
                    required
                    className="w-full px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all"
                    placeholder="Ej: Diagnóstico"
                  />
                </div>

                {/* Duración */}
                <div>
                  <label className="block text-sm font-medium text-slate-700 mb-1">
                    Duración (minutos) *
                  </label>
                  <input
                    type="number"
                    min="15"
                    step="15"
                    value={formData.duracion_minutos}
                    onChange={(e) =>
                      setFormData({
                        ...formData,
                        duracion_minutos: parseInt(e.target.value),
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
                  placeholder="Descripción del tipo de cita..."
                />
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {/* Color */}
                <div>
                  <label className="block text-sm font-medium text-slate-700 mb-1">
                    Color (Hex)
                  </label>
                  <div className="flex gap-2">
                    <input
                      type="color"
                      value={formData.color_hex}
                      onChange={(e) =>
                        setFormData({ ...formData, color_hex: e.target.value })
                      }
                      className="w-12 h-10 rounded-lg border border-slate-300 cursor-pointer"
                    />
                    <input
                      type="text"
                      value={formData.color_hex}
                      onChange={(e) =>
                        setFormData({ ...formData, color_hex: e.target.value })
                      }
                      className="flex-1 px-4 py-2 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all font-mono"
                    />
                  </div>
                </div>

                {/* Requiere diagnóstico */}
                <div>
                  <label className="block text-sm font-medium text-slate-700 mb-2">
                    Requiere diagnóstico previo
                  </label>
                  <label className="flex items-center gap-2 cursor-pointer">
                    <input
                      type="checkbox"
                      checked={formData.requiere_diagnostico}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          requiere_diagnostico: e.target.checked,
                        })
                      }
                      className="w-4 h-4 rounded border-slate-300 text-indigo-600 focus:ring-indigo-500"
                    />
                    <span className="text-sm text-slate-700">
                      Sí, requiere diagnóstico
                    </span>
                  </label>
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
                  className="flex-1 px-4 py-2 rounded-lg bg-indigo-600 text-white font-medium text-sm hover:bg-indigo-700 transition-colors"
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
              <div className="p-12">
                <EmptyState
                  title="No hay tipos de cita"
                  message="Crea el primer tipo de cita para comenzar"
                />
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
                        Duración
                      </th>
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Color
                      </th>
                      <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        Requiere Diag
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
                          <div>
                            <p className="font-semibold text-slate-800">
                              {tipo.nombre}
                            </p>
                            <p className="text-xs text-slate-500 mt-1">
                              {tipo.descripcion}
                            </p>
                          </div>
                        </td>
                        <td className="px-6 py-4">
                          <span className="text-sm text-slate-700">
                            {tipo.duracion_minutos} min
                          </span>
                        </td>
                        <td className="px-6 py-4">
                          <div className="flex items-center gap-2">
                            <div
                              className="w-4 h-4 rounded border border-slate-300"
                              style={{ backgroundColor: tipo.color_hex }}
                            />
                            <span className="text-xs font-mono text-slate-600">
                              {tipo.color_hex}
                            </span>
                          </div>
                        </td>
                        <td className="px-6 py-4">
                          <span
                            className={`inline-flex px-2 py-1 rounded-full text-xs font-medium ${tipo.requiere_diagnostico
                                ? "bg-amber-100 text-amber-700"
                                : "bg-slate-100 text-slate-700"
                              }`}
                          >
                            {tipo.requiere_diagnostico ? "Sí" : "No"}
                          </span>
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
                              className="p-2 rounded-lg text-slate-400 hover:text-indigo-600 hover:bg-indigo-50 transition-all"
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

      {/* Footer */}
      <footer className="mt-12 text-center text-sm text-slate-400">
        FisioTrack © 2024 - Administración de Tipos de Cita
      </footer>
    </div>
  );
}
