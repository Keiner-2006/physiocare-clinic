import { useState, useEffect } from "react";
import { Package, Plus, Search, Edit2, Trash2, X, Save, AlertTriangle, CheckCircle, XCircle } from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import { recursosService } from "@/services/recursosService";

/**
 * Página de Gestión de Recursos
 * CRUD de equipos y materiales de la clínica (solo Admin)
 * Integración Backend: /api/Recursos
 */
export default function RecursosPage() {
    const [recursos, setRecursos] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [searchTerm, setSearchTerm] = useState("");
    const [showModal, setShowModal] = useState(false);
    const [editingRecurso, setEditingRecurso] = useState(null);
    const [saving, setSaving] = useState(false);
    const [filterTipo, setFilterTipo] = useState("");

    // Estado del formulario
    const [form, setForm] = useState({
        nombreRecurso: "",
        descripcion: "",
        cantidadTotal: 0,
        tipo: "CONSUMIBLE",
        imageUrl: "",
    });

    useEffect(() => {
        fetchRecursos();
    }, []);

    const fetchRecursos = async () => {
        try {
            setLoading(true);
            const data = filterTipo
                ? await recursosService.getByTipo(filterTipo)
                : await recursosService.getAll();

            setRecursos(Array.isArray(data) ? data : []);
            setError(null);
        } catch (err) {
            console.error("Error al cargar recursos:", err);
            setRecursos([]);
            // Solo mostrar error si no es un 404 (catálogo vacío)
            if (err.status !== 404) {
                setError("No se pudieron cargar los recursos.");
            }
        } finally {
            setLoading(false);
        }
    };

    // Filtrar recursos
    const recursosFiltrados = recursos.filter((r) => {
        const search = searchTerm.toLowerCase();
        return (
            r.nombreRecurso?.toLowerCase().includes(search) ||
            r.descripcion?.toLowerCase().includes(search)
        );
    });

    // Obtener estado del stock
    const getStockStatus = (cantidad) => {
        if (cantidad === 0) return { label: "Agotado", color: "red", icon: XCircle };
        if (cantidad < 5) return { label: "Stock Bajo", color: "amber", icon: AlertTriangle };
        return { label: "Disponible", color: "green", icon: CheckCircle };
    };

    // Handlers
    const handleOpenModal = (recurso = null) => {
        if (recurso) {
            setEditingRecurso(recurso);
            setForm({
                nombreRecurso: recurso.nombreRecurso,
                descripcion: recurso.descripcion || "",
                cantidadTotal: recurso.cantidadTotal || 0,
                tipo: recurso.tipo || "CONSUMIBLE",
                imageUrl: recurso.imageUrl || "",
            });
        } else {
            setEditingRecurso(null);
            setForm({
                nombreRecurso: "",
                descripcion: "",
                cantidadTotal: 0,
                tipo: "CONSUMIBLE",
                imageUrl: "",
            });
        }
        setShowModal(true);
    };

    const handleCloseModal = () => {
        setShowModal(false);
        setEditingRecurso(null);
        setForm({
            nombreRecurso: "",
            descripcion: "",
            cantidadTotal: 0,
            tipo: "CONSUMIBLE",
            imageUrl: "",
        });
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setForm({
            ...form,
            [name]: name === "cantidadTotal" ? parseInt(value) || 0 : value
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setSaving(true);
        setError(null);

        try {
            const dataToSend = {
                ...form,
                ...(editingRecurso && { id: editingRecurso.id })
            };

            if (editingRecurso) {
                await recursosService.update(editingRecurso.id, dataToSend);
            } else {
                await recursosService.create(dataToSend);
            }

            await fetchRecursos();
            handleCloseModal();
        } catch (err) {
            console.error("Error al guardar recurso:", err);
            setError(err.message || "Error al guardar recurso");
        } finally {
            setSaving(false);
        }
    };

    const handleDelete = async (id) => {
        if (!confirm("¿Estás seguro de que deseas eliminar este recurso?")) return;

        try {
            await recursosService.delete(id);
            await fetchRecursos();
            setError(null);
        } catch (err) {
            console.error("Error al eliminar recurso:", err);
            setError(err.message || "Error al eliminar recurso");
        }
    };

    if (loading && recursos.length === 0) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-gray-50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-6xl mx-auto space-y-6">
                {/* Header - Matching fisioterapeutas design */}
                <div className="bg-gradient-to-r from-indigo-500/10 to-purple-500/10 border border-indigo-100 rounded-xl p-6 mb-8 shadow-lg backdrop-blur-sm">
                    <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl bg-white shadow-sm ring-1 ring-indigo-100">
                                <Package className="w-7 h-7 text-indigo-600" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Gestión de Recursos</h1>
                                <p className="text-slate-500 text-sm mt-1">Inventario de equipos y materiales</p>
                            </div>
                        </div>
                        <button
                            onClick={() => handleOpenModal()}
                            className="inline-flex items-center justify-center gap-2 px-5 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg hover:scale-105 hover:shadow-lg hover:shadow-indigo-500/30 transition-all duration-300"
                        >
                            <Plus className="w-4 h-4" />
                            Nuevo Recurso
                        </button>
                    </div>
                </div>

                {/* Error */}
                {error && (
                    <div className="bg-red-50 border border-red-200 rounded-lg p-4 text-red-600">
                        {error}
                    </div>
                )}

                {/* Filtros - Buscador y Filtro por Tipo */}
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div className="md:col-span-2 bg-white rounded-xl shadow-md border border-slate-200 p-4">
                        <div className="relative group">
                            <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400 group-focus-within:text-indigo-500 transition-colors" />
                            <input
                                type="text"
                                placeholder="Buscar recursos..."
                                value={searchTerm}
                                onChange={(e) => setSearchTerm(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:border-indigo-500 focus:outline-none focus:ring-4 focus:ring-indigo-500/10 transition-all duration-300 shadow-sm hover:border-indigo-300"
                            />
                        </div>
                    </div>

                    <div className="bg-white rounded-xl shadow-md border border-slate-200 p-4">
                        <select
                            value={filterTipo}
                            onChange={(e) => {
                                setFilterTipo(e.target.value);
                                setLoading(true);
                            }}
                            className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:border-indigo-500 focus:outline-none focus:ring-4 focus:ring-indigo-500/10"
                        >
                            <option value="">Todos los tipos</option>
                            <option value="CONSUMIBLE">📦 Consumible</option>
                            <option value="EQUIPO">⚙️ Equipo</option>
                            <option value="CAMILLA">🛏️ Camilla</option>
                            <option value="MAQUINA">🔌 Máquina</option>
                            <option value="MOBILIARIO">🪑 Mobiliario</option>
                            <option value="INSTRUMENTO">🎯 Instrumento</option>
                            <option value="OTRO">📋 Otro</option>
                        </select>
                    </div>
                </div>

                {/* Tabla de Recursos - Matching fisioterapeutas design */}
                <div className="bg-white border border-slate-200 rounded-xl shadow-md overflow-hidden">
                    <div className="overflow-x-auto">
                        <table className="w-full">
                            <thead className="bg-slate-50 border-b border-slate-200">
                                <tr>
                                    <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Recurso
                                    </th>
                                    <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Descripción
                                    </th>
                                    <th className="px-6 py-4 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Tipo
                                    </th>
                                    <th className="px-6 py-4 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Cantidad
                                    </th>
                                    <th className="px-6 py-4 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Estado
                                    </th>
                                    <th className="px-6 py-4 text-right text-xs font-semibold text-slate-500 uppercase tracking-wider">
                                        Acciones
                                    </th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-slate-100">
                                {recursosFiltrados.length > 0 ? (
                                    recursosFiltrados.map((recurso) => {
                                        const status = getStockStatus(recurso.cantidadDisponible || 0);
                                        const StatusIcon = status.icon;
                                        return (
                                            <tr key={recurso.id} className="group hover:bg-indigo-50/30 transition-colors duration-200">
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center gap-3">
                                                        {recurso.imageUrl ? (
                                                            <img
                                                                src={recurso.imageUrl}
                                                                alt={recurso.nombreRecurso}
                                                                className="w-10 h-10 rounded-lg object-cover"
                                                                onError={(e) => {
                                                                    e.target.style.display = 'none';
                                                                }}
                                                            />
                                                        ) : (
                                                            <div className="p-2 bg-indigo-100 rounded-lg">
                                                                <Package className="w-5 h-5 text-indigo-600" />
                                                            </div>
                                                        )}
                                                        <span className="font-medium text-slate-800">
                                                            {recurso.nombreRecurso}
                                                        </span>
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <span className="text-slate-600 text-sm">
                                                        {recurso.descripcion || "-"}
                                                    </span>
                                                </td>
                                                <td className="px-6 py-4 text-center">
                                                    <span className={`inline-flex px-3 py-1 rounded-full text-xs font-semibold 
                                                        ${recurso.tipo === 'CONSUMIBLE' ? 'bg-orange-100 text-orange-700'
                                                            : recurso.tipo === 'EQUIPO' ? 'bg-blue-100 text-blue-700'
                                                                : recurso.tipo === 'CAMILLA' ? 'bg-purple-100 text-purple-700'
                                                                    : recurso.tipo === 'MAQUINA' ? 'bg-red-100 text-red-700'
                                                                        : recurso.tipo === 'MOBILIARIO' ? 'bg-yellow-100 text-yellow-700'
                                                                            : recurso.tipo === 'INSTRUMENTO' ? 'bg-green-100 text-green-700'
                                                                                : 'bg-gray-100 text-gray-700'
                                                        }`}>
                                                        {recurso.tipo === 'CONSUMIBLE' ? '📦 Consumible'
                                                            : recurso.tipo === 'EQUIPO' ? '⚙️ Equipo'
                                                                : recurso.tipo === 'CAMILLA' ? '🛏️ Camilla'
                                                                    : recurso.tipo === 'MAQUINA' ? '🔌 Máquina'
                                                                        : recurso.tipo === 'MOBILIARIO' ? '🪑 Mobiliario'
                                                                            : recurso.tipo === 'INSTRUMENTO' ? '🎯 Instrumento'
                                                                                : '📋 Otro'}
                                                    </span>
                                                </td>
                                                <td className="px-6 py-4 text-center">
                                                    <span className="font-semibold text-slate-800">
                                                        {recurso.cantidadDisponible || 0} / {recurso.cantidadTotal || 0}
                                                    </span>
                                                </td>
                                                <td className="px-6 py-4 text-center">
                                                    <span
                                                        className={`inline-flex items-center gap-1 px-2.5 py-1 rounded-full text-xs font-medium bg-${status.color}-100 text-${status.color}-700`}
                                                    >
                                                        <StatusIcon className="w-3 h-3" />
                                                        {status.label}
                                                    </span>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center justify-end gap-2">
                                                        <button
                                                            onClick={() => handleOpenModal(recurso)}
                                                            className="p-2 text-slate-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-all duration-200"
                                                            title="Editar"
                                                        >
                                                            <Edit2 className="w-4 h-4" />
                                                        </button>
                                                        <button
                                                            onClick={() => handleDelete(recurso.id)}
                                                            className="p-2 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-all duration-200"
                                                            title="Eliminar"
                                                        >
                                                            <Trash2 className="w-4 h-4" />
                                                        </button>
                                                    </div>
                                                </td>
                                            </tr>
                                        );
                                    })
                                ) : (
                                    <tr>
                                        <td colSpan={6} className="px-6 py-12 text-center">
                                            <Package className="w-12 h-12 text-slate-300 mx-auto mb-3" />
                                            <p className="text-slate-500 font-medium">
                                                {searchTerm ? "No se encontraron recursos" : "No hay recursos registrados"}
                                            </p>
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
                    <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6 max-h-[90vh] overflow-y-auto">
                        <div className="flex items-center justify-between mb-6">
                            <h2 className="text-xl font-bold text-slate-800">
                                {editingRecurso ? "Editar Recurso" : "Nuevo Recurso"}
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
                                    Nombre del Recurso <span className="text-red-500">*</span>
                                </label>
                                <input
                                    type="text"
                                    name="nombreRecurso"
                                    value={form.nombreRecurso}
                                    onChange={handleChange}
                                    required
                                    placeholder="Ej: Banda Elástica"
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none transition-all"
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
                                    placeholder="Ej: Banda de resistencia media para ejercicios"
                                    rows={3}
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none transition-all resize-none"
                                />
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Tipo de Recurso <span className="text-red-500">*</span>
                                </label>
                                <select
                                    name="tipo"
                                    value={form.tipo}
                                    onChange={handleChange}
                                    required
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none transition-all"
                                >
                                    <option value="CONSUMIBLE">📦 Consumible - Material de un solo uso (guantes, gel, vendas)</option>
                                    <option value="EQUIPO">⚙️ Equipo - Equipos genéricos</option>
                                    <option value="CAMILLA">🛏️ Camilla - Camillas de tratamiento</option>
                                    <option value="MAQUINA">🔌 Máquina - Equipos electrónicos (láseres, electroterapia)</option>
                                    <option value="MOBILIARIO">🪑 Mobiliario - Sillas, mesas, separadores</option>
                                    <option value="INSTRUMENTO">🎯 Instrumento - Instrumentos pequeños (bandas, pelotas, pesas)</option>
                                    <option value="OTRO">📋 Otro - Recursos que no encajen en las categorías anteriores</option>
                                </select>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Cantidad Total <span className="text-red-500">*</span>
                                </label>
                                <input
                                    type="number"
                                    name="cantidadTotal"
                                    value={form.cantidadTotal}
                                    onChange={handleChange}
                                    required
                                    min={0}
                                    placeholder="0"
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none transition-all"
                                />
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    URL de Imagen
                                </label>
                                <input
                                    type="url"
                                    name="imageUrl"
                                    value={form.imageUrl}
                                    onChange={handleChange}
                                    placeholder="https://ejemplo.com/imagen.jpg"
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none transition-all"
                                />
                            </div>

                            {form.imageUrl && (
                                <div className="border border-slate-200 rounded-lg p-3 bg-slate-50">
                                    <p className="text-xs text-slate-600 mb-2">Vista previa:</p>
                                    <img
                                        src={form.imageUrl}
                                        alt="Preview"
                                        className="w-full h-32 object-cover rounded"
                                        onError={(e) => {
                                            e.target.style.display = 'none';
                                        }}
                                    />
                                </div>
                            )}

                            <div className="flex gap-3 pt-4 border-t border-slate-200">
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
