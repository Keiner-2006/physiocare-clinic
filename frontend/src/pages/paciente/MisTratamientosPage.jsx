import { useState, useEffect } from "react";
import { Activity, Filter, Search, Clock, CheckCircle, AlertCircle, Calendar, ChevronRight } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import ProgressPlan from "@/components/paciente/ProgressPlan";

/**
 * Página de Mis Tratamientos - Paciente
 * Muestra los planes de tratamiento del paciente
 */
export default function MisTratamientosPage() {
    const { user } = useAuth();
    const {
        planes,
        loadingPlanes,
        errorPlanes,
        fetchPlanes,
    } = usePaciente();

    const [filtro, setFiltro] = useState("todos"); // todos, activos, completados
    const [busqueda, setBusqueda] = useState("");

    useEffect(() => {
        fetchPlanes();
    }, [fetchPlanes]);

    // Filtrar planes
    const planesFiltrados = planes.filter((plan) => {
        // Filtro por tipo
        if (filtro === "activos" && plan.estado !== "Activo") return false;
        if (filtro === "completados" && plan.estado !== "Completado") return false;

        // Filtro por búsqueda
        if (busqueda) {
            const searchLower = busqueda.toLowerCase();
            return (
                (plan.tipoTerapia?.toLowerCase().includes(searchLower)) ||
                (plan.descripcion?.toLowerCase().includes(searchLower))
            );
        }

        return true;
    });

    // Ordenar por fecha de inicio (más recientes primero)
    const planesOrdenados = [...planesFiltrados].sort((a, b) => {
        const fechaA = new Date(a.fechaInicio || 0);
        const fechaB = new Date(b.fechaInicio || 0);
        return fechaB - fechaA;
    });

    // Contadores
    const planesActivos = planes.filter((p) => p.estado === "Activo");
    const planesCompletados = planes.filter((p) => p.estado === "Completado");

    if (loadingPlanes && planes.length === 0) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto space-y-6">
                {/* Header */}
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <div className="p-4 bg-green-600 rounded-xl shadow-lg shadow-green-500/20 text-white">
                            <Activity className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mis Tratamientos</h1>
                            <p className="text-slate-500 text-sm mt-1">Planes de tratamiento y progreso</p>
                        </div>
                    </div>
                </div>

                {/* Estadísticas Rápidas */}
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-indigo-100 rounded-lg">
                            <Activity className="w-6 h-6 text-indigo-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">{planes.length}</p>
                            <p className="text-sm text-slate-500">Total Tratamientos</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-green-100 rounded-lg">
                            <Clock className="w-6 h-6 text-green-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">{planesActivos.length}</p>
                            <p className="text-sm text-slate-500">Activos</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-blue-100 rounded-lg">
                            <CheckCircle className="w-6 h-6 text-blue-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">{planesCompletados.length}</p>
                            <p className="text-sm text-slate-500">Completados</p>
                        </div>
                    </div>
                </div>

                {/* Filtros y Búsqueda */}
                <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-4">
                    <div className="flex flex-col lg:flex-row gap-4">
                        {/* Buscador */}
                        <div className="flex-1 relative">
                            <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-5 h-5 text-slate-400" />
                            <input
                                type="text"
                                placeholder="Buscar por tipo de terapia..."
                                value={busqueda}
                                onChange={(e) => setBusqueda(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-green-500 focus:border-green-500 outline-none transition-all"
                            />
                        </div>

                        {/* Filtros */}
                        <div className="flex flex-wrap gap-2">
                            <button
                                onClick={() => setFiltro("todos")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "todos"
                                        ? "bg-green-600 text-white shadow-md"
                                        : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <Filter className="w-4 h-4" />
                                Todos ({planes.length})
                            </button>
                            <button
                                onClick={() => setFiltro("activos")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "activos"
                                        ? "bg-green-600 text-white shadow-md"
                                        : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <Clock className="w-4 h-4" />
                                Activos ({planesActivos.length})
                            </button>
                            <button
                                onClick={() => setFiltro("completados")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "completados"
                                        ? "bg-green-600 text-white shadow-md"
                                        : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <CheckCircle className="w-4 h-4" />
                                Completados ({planesCompletados.length})
                            </button>
                        </div>
                    </div>
                </div>

                {/* Lista de Planes */}
                <div className="space-y-4">
                    {errorPlanes ? (
                        <div className="bg-red-50 border border-red-200 rounded-xl p-6 text-center">
                            <AlertCircle className="w-12 h-12 text-red-600 mx-auto mb-3" />
                            <h2 className="text-lg font-bold text-red-900 mb-2">Error al cargar tratamientos</h2>
                            <p className="text-red-700">{errorPlanes}</p>
                            <button
                                onClick={fetchPlanes}
                                className="mt-4 px-4 py-2 bg-red-600 hover:bg-red-700 text-white font-medium rounded-lg"
                            >
                                Reintentar
                            </button>
                        </div>
                    ) : planesOrdenados.length > 0 ? (
                        planesOrdenados.map((plan) => (
                            <ProgressPlan key={plan.id} plan={plan} expanded />
                        ))
                    ) : (
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-12 text-center">
                            <Activity className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                            <h3 className="text-lg font-bold text-slate-800 mb-2">
                                {busqueda ? "No se encontraron resultados" : "No hay tratamientos"}
                            </h3>
                            <p className="text-slate-500">
                                {busqueda
                                    ? "Intenta con otros términos de búsqueda"
                                    : filtro === "activos"
                                        ? "No tienes tratamientos activos"
                                        : filtro === "completados"
                                            ? "No tienes tratamientos completados"
                                            : "No hay tratamientos disponibles"}
                            </p>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
}
