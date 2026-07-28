import { useState, useEffect } from "react";
import { Stethoscope, Plus, Search, Edit2, Trash2, X, Save, Clock, Package, AlertCircle, CheckCircle, RefreshCw } from "lucide-react";
import { terapiasService } from "@/services/terapiasService";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

/**
 * Página de Gestión de Tipos de Terapia
 * CRUD de terapias de la clínica (solo Admin)
 * Diseño: indigo/purple (igual que RecursosPage)
 */
export default function TerapiasPage() {
    const [terapias, setTerapias] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [searchTerm, setSearchTerm] = useState("");
    const [showModal, setShowModal] = useState(false);
    const [editingTerapia, setEditingTerapia] = useState(null);
    const [saving, setSaving] = useState(false);

    // Estado del formulario
    const [form, setForm] = useState({
        nombreTerapia: "",
        descripcion: "",
        duracion_Estandar: "00:30:00",
        materiales_Fijos: "",
    });

    // Opciones de duración predefinidas
    const DURACIONES = [
        { value: "00:15:00", label: "15 minutos" },
        { value: "00:30:00", label: "30 minutos" },
        { value: "00:45:00", label: "45 minutos" },
        { value: "01:00:00", label: "60 minutos" },
        { value: "01:30:00", label: "90 minutos" },
    ];

    useEffect(() => {
        fetchTerapias();
    }, []);

    const fetchTerapias = async () => {
        try {
            setLoading(true);
            setError(null);
            const data = await terapiasService.getAll();
            setTerapias(data || []);
        } catch (err) {
            console.error("Error fetching terapias:", err);
            // Handle different error types
            if (err.status === 401) {
                setError("Tu sesión ha expirado. Por favor, inicia sesión nuevamente.");
            } else if (err.status === 403) {
                setError("No tienes permisos para acceder a esta información.");
            } else if (err.status === 404) {
                setError("El servicio de terapias no está disponible en este momento.");
                setTerapias([]); // Empty array means "no terapias" not error
            } else {
                setError(err.message || "Error al cargar terapias. Intenta de nuevo.");
            }
        } finally {
            setLoading(false);
        }
    };

    // Filtrar terapias por búsqueda
    const terapiasFiltradas = terapias.filter((t) => {
        const search = searchTerm.toLowerCase();
        return (
            t.nombreTerapia?.toLowerCase().includes(search) ||
            t.descripcion?.toLowerCase().includes(search)
        );
    });

    // Formatear duración TimeSpan a legible
    const formatDuracion = (duracion) => {
        if (!duracion) return "-";
        // TimeSpan format: "00:30:00"
        const parts = duracion.split(":");
        if (parts.length >= 2) {
            const horas = parseInt(parts[0]);
            const minutos = parseInt(parts[1]);
            if (horas > 0) {
                return `${horas}h ${minutos > 0 ? minutos + "min" : ""}`;
            }
            return `${minutos} min`;
        }
        return duracion;
    };

    // Handlers
    const handleOpenModal = (terapia = null) => {
        if (terapia) {
            setEditingTerapia(terapia);
            setForm({
                nombreTerapia: terapia.nombreTerapia,
                descripcion: terapia.descripcion || "",
                duracion_Estandar: terapia.duracion_Estandar || "00:30:00",
                materiales_Fijos: terapia.materiales_Fijos || "",
            });
        } else {
            setEditingTerapia(null);
            setForm({
                nombreTerapia: "",
                descripcion: "",
                duracion_Estandar: "00:30:00",
                materiales_Fijos: "",
            });
        }
        setShowModal(true);
    };

    const handleCloseModal = () => {
        setShowModal(false);
        setEditingTerapia(null);
        setForm({
            nombreTerapia: "",
            descripcion: "",
            duracion_Estandar: "00:30:00",
            materiales_Fijos: "",
        });
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setForm({ ...form, [name]: value });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setSaving(true);
        setError(null);

        try {
            if (editingTerapia) {
                // Actualizar
                await terapiasService.update(editingTerapia.id, form);
            } else {
                // Crear
                await terapiasService.create(form);
            }
            await fetchTerapias();
            handleCloseModal();
        } catch (err) {
            console.error("Error saving terapia:", err);
            if (err.status === 401) {
                setError("Tu sesión ha expirado. Por favor, inicia sesión nuevamente.");
            } else {
                setError(err.message || "Error al guardar terapia");
            }
        } finally {
            setSaving(false);
        }
    };

    const handleDelete = async (id) => {
        if (!confirm("¿Estás seguro de que deseas eliminar esta terapia?")) return;

        try {
            // Nota: El backend no tiene DELETE endpoint, solo PUT para actualizar
            // Si necesitas eliminar, agrega el endpoint en el backend
            await fetchTerapias();
        } catch (err) {
            setError(err.message || "Error al eliminar terapia");
        }
    };

    if (loading && terapias.length === 0) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-gray-50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-6xl mx-auto space-y-6">
                {/* Header - Matching fisioterapeutas/recursos design */}
                <div className="bg-gradient-to-r from-indigo-500/10 to-purple-500/10 border border-indigo-100 rounded-xl p-6 mb-8 shadow-lg backdrop-blur-sm">
                    <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl bg-white shadow-sm ring-1 ring-indigo-100">
                                <Stethoscope className="w-7 h-7 text-indigo-600" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Gestión de Terapias</h1>
                                <p className="text-slate-500 text-sm mt-1">Catálogo de terapias disponibles en la clínica</p>
                            </div>
                        </div>
                        <button
                            onClick={() => handleOpenModal()}
                            className="inline-flex items-center justify-center gap-2 px-5 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg hover:scale-105 hover:shadow-lg hover:shadow-indigo-500/30 transition-all duration-300"
                        >
                            <Plus className="w-4 h-4" />
                            Nueva Terapia
                        </button>
                    </div>
                </div>

                {/* Error */}
                {error && (
                    <div className="bg-red-50 border border-red-200 rounded-xl p-4 flex flex-col sm:flex-row items-start sm:items-center gap-3">
                        <AlertCircle className="w-5 h-5 text-red-500 shrink-0 mt-0.5" />
                        <span className="text-red-700 text-sm flex-1">{error}</span>
                        <button
                            onClick={fetchTerapias}
                            className="px-3 py-1.5 bg-red-100 hover:bg-red-200 text-red-700 text-sm font-medium rounded-lg transition-colors flex items-center gap-1.5 shrink-0"
                        >
                            <RefreshCw className="w-3.5 h-3.5" />
                            Reintentar
                        </button>
                    </div>
                )}

                {/* Buscador */}
                <div className="bg-white rounded-xl shadow-md border border-slate-200 p-4">
                    <div className="relative group">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400 group-focus-within:text-indigo-500 transition-colors" />
                        <input
                            type="text"
                            placeholder="Buscar terapias..."
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                            className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:border-indigo-500 focus:outline-none focus:ring-4 focus:ring-indigo-500/10 transition-all duration-300 shadow-sm hover:border-indigo-300"
                        />
                    </div>
                </div>

                {/* Tabla de Terapias */}
                <div className="bg-white border border-slate-200 rounded-xl shadow-md overflow-hidden">
                    <div className="overflow-x-auto">
                        <table className="w-full">
                            <thead className="bg-slate-50 border-b border-slate-200">
                                <tr>
                                    <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        #
                                    </th>
                                    <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Terapia
                                    </th>
                                    <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Descripción
                                    </th>
                                    <th className="px-6 py-4 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Duración
                                    </th>
                                    <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Materiales Fijos
                                    </th>
                                    <th className="px-6 py-4 text-right text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Acciones
                                    </th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-slate-100">
                                {terapiasFiltradas.length > 0 ? (
                                    terapiasFiltradas.map((terapia, index) => (
                                        <tr key={terapia.id} className="group hover:bg-indigo-50/30 transition-colors duration-200">
                                            <td className="px-6 py-4 text-sm text-slate-500">
                                                {index + 1}
                                            </td>
                                            <td className="px-6 py-4">
                                                <div className="flex items-center gap-3">
                                                    <div className="p-2 bg-indigo-100 rounded-lg">
                                                        <Stethoscope className="w-5 h-5 text-indigo-600" />
                                                    </div>
                                                    <span className="font-medium text-slate-800">
                                                        {terapia.nombreTerapia}
                                                    </span>
                                                </div>
                                            </td>
                                            <td className="px-6 py-4">
                                                <span className="text-slate-600 text-sm">
                                                    {terapia.descripcion || "-"}
                                                </span>
                                            </td>
                                            <td className="px-6 py-4 text-center">
                                                <span className="inline-flex items-center gap-1 px-3 py-1 rounded-full text-xs font-medium bg-indigo-100 text-indigo-700">
                                                    <Clock className="w-3 h-3" />
                                                    {formatDuracion(terapia.duracion_Estandar)}
                                                </span>
                                            </td>
                                            <td className="px-6 py-4">
                                                <span className="text-slate-600 text-sm">
                                                    {terapia.materiales_Fijos || "-"}
                                                </span>
                                            </td>
                                            <td className="px-6 py-4">
                                                <div className="flex items-center justify-end gap-2">
                                                    <button
                                                        onClick={() => handleOpenModal(terapia)}
                                                        className="p-2 text-slate-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-all duration-200"
                                                        title="Editar"
                                                    >
                                                        <Edit2 className="w-4 h-4" />
                                                    </button>
                                                    <button
                                                        onClick={() => handleDelete(terapia.id)}
                                                        className="p-2 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-all duration-200"
                                                        title="Eliminar"
                                                    >
                                                        <Trash2 className="w-4 h-4" />
                                                    </button>
                                                </div>
                                            </td>
                                        </tr>
                                    ))
                                ) : (
                                    <tr>
                                        <td colSpan={6} className="px-6 py-12 text-center">
                                            <Stethoscope className="w-12 h-12 text-slate-300 mx-auto mb-3" />
                                            <p className="text-slate-500 font-medium">
                                                {searchTerm ? "No se encontraron terapias" : "No hay terapias registradas"}
                                            </p>
                                            {!searchTerm && (
                                                <button
                                                    onClick={() => handleOpenModal()}
                                                    className="mt-3 px-4 py-2 text-sm text-indigo-600 hover:text-indigo-700 font-medium"
                                                >
                                                    + Agregar primera terapia
                                                </button>
                                            )}
                                        </td>
                                    </tr>
                                )}
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>

            {/* Modal */}
            {showModal && (
                <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50">
                    <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6">
                        <div className="flex items-center justify-between mb-6">
                            <h2 className="text-xl font-bold text-slate-800">
                                {editingTerapia ? "Editar Terapia" : "Nueva Terapia"}
                            </h2>
                            <button
                                onClick={handleCloseModal}
                                className="p-2 hover:bg-slate-100 rounded-lg transition-colors"
                            >
                                <X className="w-5 h-5 text-slate-500" />
                            </button>
                        </div>

                        <form onSubmit={handleSubmit} className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Nombre de la Terapia <span className="text-red-500">*</span>
                                </label>
                                <input
                                    type="text"
                                    name="nombreTerapia"
                                    value={form.nombreTerapia}
                                    onChange={handleChange}
                                    required
                                    placeholder="Ej: Electroterapia"
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                                />
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Descripción
                                </label>
                                <textarea
                                    name="descripcion"
                                    value={form.descripcion}
                                    onChange={handleChange}
                                    placeholder="Ej: Tratamiento con corrientes eléctricas"
                                    rows={3}
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none resize-none"
                                />
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Duración Estándar <span className="text-red-500">*</span>
                                </label>
                                <select
                                    name="duracion_Estandar"
                                    value={form.duracion_Estandar}
                                    onChange={handleChange}
                                    required
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                                >
                                    {DURACIONES.map((dur) => (
                                        <option key={dur.value} value={dur.value}>
                                            {dur.label}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Materiales Fijos
                                </label>
                                <textarea
                                    name="materiales_Fijos"
                                    value={form.materiales_Fijos}
                                    onChange={handleChange}
                                    placeholder="Ej: Electrodos, Gel conductor, TENS"
                                    rows={2}
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none resize-none"
                                />
                            </div>

                            <div className="flex gap-3 pt-4">
                                <button
                                    type="button"
                                    onClick={handleCloseModal}
                                    className="flex-1 px-4 py-2.5 border border-slate-200 text-slate-700 font-medium rounded-lg hover:bg-slate-50 transition-colors"
                                >
                                    Cancelar
                                </button>
                                <button
                                    type="submit"
                                    disabled={saving}
                                    className="flex-1 px-4 py-2.5 bg-indigo-600 text-white font-medium rounded-lg hover:bg-indigo-700 transition-colors disabled:opacity-50 flex items-center justify-center gap-2"
                                >
                                    {saving ? (
                                        "Guardando..."
                                    ) : (
                                        <>
                                            <Save className="w-4 h-4" />
                                            Guardar
                                        </>
                                    )}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
}
