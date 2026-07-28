import { useState, useEffect } from "react";
import { salasService } from "@/services/salasService";
import {
  Plus,
  Edit2,
  Trash2,
  Save,
  X,
  AlertCircle,
  Loader,
  DoorOpen,
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

/**
 * Página para administrar salas de la clínica
 * Permite CRUD completo de salas
 */
export default function SalasAdminPage() {
  const [salas, setSalas] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [editandoId, setEditandoId] = useState(null);

  // Estado del formulario
  const [formData, setFormData] = useState({
    nombre: "",
    tipo: "",
    estado: "Disponible",
    ubicacion: "",
    capacidad: 1,
  });

  // Cargar salas
  const cargarSalas = async () => {
    setLoading(true);
    setError(null);
    try {
      const datos = await salasService.getAll();
      setSalas(datos || []);
    } catch (err) {
      console.error("Error cargando salas:", err);
      setError("Error al cargar las salas");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarSalas();
  }, []);

  // Manejar cambios en el formulario
  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  // Limpiar formulario
  const limpiarFormulario = () => {
    setFormData({
      nombre: "",
      tipo: "",
      estado: "Disponible",
      ubicacion: "",
      capacidad: 1,
    });
    setEditandoId(null);
    setShowForm(false);
  };

  // Guardar sala (crear o actualizar)
  const handleGuardar = async () => {
    // Validar campos obligatorios
    if (!formData.nombre.trim() || !formData.tipo.trim()) {
      setError("El nombre y tipo son obligatorios");
      return;
    }

    try {
      setError(null);

      if (editandoId) {
        // Actualizar
        await salasService.update(editandoId, formData);
      } else {
        // Crear
        await salasService.create(formData);
      }

      await cargarSalas();
      limpiarFormulario();
    } catch (err) {
      console.error("Error guardando sala:", err);
      setError(
        err.message || "Error al guardar la sala. Intenta de nuevo."
      );
    }
  };

  // Editar sala
  const handleEditar = (sala) => {
    setFormData({
      nombre: sala.nombre,
      tipo: sala.tipo,
      estado: sala.estado || "Disponible",
      ubicacion: sala.ubicacion || "",
      capacidad: sala.capacidad || 1,
    });
    setEditandoId(sala.id);
    setShowForm(true);
  };

  // Eliminar sala
  const handleEliminar = async (id) => {
    if (
      !confirm(
        "¿Estás seguro de que deseas eliminar esta sala? Esta acción no se puede deshacer."
      )
    ) {
      return;
    }

    try {
      setError(null);
      await salasService.delete(id);
      await cargarSalas();
    } catch (err) {
      console.error("Error eliminando sala:", err);
      setError("Error al eliminar la sala");
    }
  };

  const tiposSalas = [
    "Terapia Física",
    "Psicología",
    "Terapia Ocupacional",
    "Evaluación",
    "Consulta",
    "Rehabilitación",
    "Box de Tratamiento",
    "Gimnasio",
    "Sala de Hidroterapia",
    "Otro",
  ];

  const estados = ["Disponible", "Ocupada", "Mantenimiento"];

  if (loading) return <LoadingSpinner />;

  return (
    <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
      <div className="max-w-6xl mx-auto space-y-6">
        {/* Header */}
        <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
          <div className="flex items-center gap-4">
            <div className="p-4 bg-blue-600 rounded-xl shadow-lg shadow-blue-500/20 text-white">
              <DoorOpen className="w-8 h-8" />
            </div>
            <div>
              <h1 className="text-2xl font-bold text-slate-800">Gestión de Salas</h1>
              <p className="text-slate-500 text-sm mt-1">
                Administra las salas disponibles de la clínica
              </p>
            </div>
          </div>
          <button
            onClick={() => {
              limpiarFormulario();
              setShowForm(!showForm);
            }}
            className={`px-6 py-3 rounded-lg font-medium transition-colors flex items-center gap-2 ${showForm
              ? "bg-slate-200 text-slate-700 hover:bg-slate-300"
              : "bg-blue-600 text-white hover:bg-blue-700"
              }`}
          >
            <Plus className="w-5 h-5" />
            {showForm ? "Cancelar" : "Nueva Sala"}
          </button>
        </div>

        {/* Mensajes de error */}
        {error && (
          <div className="flex items-center gap-3 p-4 bg-red-50 border border-red-200 rounded-lg">
            <AlertCircle className="w-5 h-5 text-red-600 flex-shrink-0" />
            <p className="text-red-700">{error}</p>
          </div>
        )}

        {/* Formulario */}
        {showForm && (
          <div className="bg-white rounded-lg border border-slate-200 p-6 shadow-sm">
            <h2 className="text-lg font-bold text-slate-800 mb-4">
              {editandoId ? "Editar Sala" : "Nueva Sala"}
            </h2>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {/* Nombre */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Nombre *
                </label>
                <input
                  type="text"
                  name="nombre"
                  value={formData.nombre}
                  onChange={handleInputChange}
                  placeholder="Ej: Sala de Terapia 1"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                />
              </div>

              {/* Tipo */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Tipo *
                </label>
                <select
                  name="tipo"
                  value={formData.tipo}
                  onChange={handleInputChange}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                >
                  <option value="">Selecciona un tipo</option>
                  {tiposSalas.map((tipo) => (
                    <option key={tipo} value={tipo}>
                      {tipo}
                    </option>
                  ))}
                </select>
              </div>

              {/* Estado */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Estado
                </label>
                <select
                  name="estado"
                  value={formData.estado}
                  onChange={handleInputChange}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                >
                  {estados.map((estado) => (
                    <option key={estado} value={estado}>
                      {estado}
                    </option>
                  ))}
                </select>
              </div>

              {/* Ubicación */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Ubicación (Opcional)
                </label>
                <input
                  type="text"
                  name="ubicacion"
                  value={formData.ubicacion}
                  onChange={handleInputChange}
                  placeholder="Ej: Piso 2, Ala Norte"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                />
              </div>

              {/* Capacidad */}
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Capacidad (N° de personas)
                </label>
                <input
                  type="number"
                  name="capacidad"
                  value={formData.capacidad}
                  onChange={handleInputChange}
                  min={1}
                  max={20}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                />
              </div>
            </div>

            {/* Botones */}
            <div className="flex gap-3 mt-6">
              <button
                onClick={handleGuardar}
                className="flex-1 px-6 py-3 bg-blue-600 text-white rounded-lg font-medium hover:bg-blue-700 transition-colors flex items-center justify-center gap-2"
              >
                <Save className="w-5 h-5" />
                {editandoId ? "Actualizar" : "Crear"}
              </button>
              <button
                onClick={limpiarFormulario}
                className="px-6 py-3 border border-slate-300 text-slate-700 rounded-lg font-medium hover:bg-slate-50 transition-colors flex items-center gap-2"
              >
                <X className="w-5 h-5" />
                Cancelar
              </button>
            </div>
          </div>
        )}

        {/* Tabla de salas */}
        <div className="bg-white rounded-lg border border-slate-200 shadow-sm overflow-hidden">
          {salas.length === 0 ? (
            <div className="p-8 text-center">
              <DoorOpen className="w-12 h-12 text-slate-300 mx-auto mb-3" />
              <p className="text-slate-600">No hay salas registradas aún</p>
            </div>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead className="bg-slate-50 border-b border-slate-200">
                  <tr>
                    <th className="px-6 py-4 text-left text-sm font-semibold text-slate-700">
                      Nombre
                    </th>
                    <th className="px-6 py-4 text-left text-sm font-semibold text-slate-700">
                      Tipo
                    </th>
                    <th className="px-6 py-4 text-left text-sm font-semibold text-slate-700">
                      Ubicación
                    </th>
                    <th className="px-6 py-4 text-center text-sm font-semibold text-slate-700">
                      Capacidad
                    </th>
                    <th className="px-6 py-4 text-left text-sm font-semibold text-slate-700">
                      Estado
                    </th>
                    <th className="px-6 py-4 text-right text-sm font-semibold text-slate-700">
                      Acciones
                    </th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-200">
                  {salas.map((sala) => (
                    <tr
                      key={sala.id}
                      className="hover:bg-slate-50 transition-colors"
                    >
                      <td className="px-6 py-4">
                        <p className="font-medium text-slate-900">
                          {sala.nombre}
                        </p>
                      </td>
                      <td className="px-6 py-4">
                        <span className="px-3 py-1 rounded-full text-sm bg-blue-100 text-blue-700 font-medium">
                          {sala.tipo}
                        </span>
                      </td>
                      <td className="px-6 py-4 text-slate-600">
                        {sala.ubicacion || "-"}
                      </td>
                      <td className="px-6 py-4 text-center">
                        <span className="px-3 py-1 rounded-full text-sm bg-purple-100 text-purple-700 font-medium">
                          {sala.capacidad || 1} {sala.capacidad === 1 ? 'persona' : 'personas'}
                        </span>
                      </td>
                      <td className="px-6 py-4">
                        <span
                          className={`px-3 py-1 rounded-full text-sm font-medium ${sala.estado === "Disponible"
                            ? "bg-emerald-100 text-emerald-700"
                            : sala.estado === "Ocupada"
                              ? "bg-blue-100 text-blue-700"
                              : "bg-amber-100 text-amber-700"
                            }`}
                        >
                          {sala.estado}
                        </span>
                      </td>
                      <td className="px-6 py-4 text-right">
                        <div className="flex gap-2 justify-end">
                          <button
                            onClick={() => handleEditar(sala)}
                            title="Editar sala"
                            className="p-2 text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
                          >
                            <Edit2 className="w-5 h-5" />
                          </button>
                          <button
                            onClick={() => handleEliminar(sala.id)}
                            title="Eliminar sala"
                            className="p-2 text-red-600 hover:bg-red-50 rounded-lg transition-colors"
                          >
                            <Trash2 className="w-5 h-5" />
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
      </div>
    </div>
  );
}
