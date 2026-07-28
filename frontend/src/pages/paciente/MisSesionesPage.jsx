import { useState, useEffect } from "react";
import { Activity, Filter, Search, Clock, CheckCircle, AlertCircle, Calendar, User } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import SesionCard from "@/components/paciente/SesionCard";

/**
 * Página de Mis Sesiones - Paciente
 * Muestra el historial de sesiones completadas
 */
export default function MisSesionesPage() {
    const { user } = useAuth();
    const {
        sesiones,
        planes,
        loadingSesiones,
        loadingPlanes,
        errorSesiones,
        fetchPlanes,
    } = usePaciente();

    const [filtroPlan, setFiltroPlan] = useState("todos");
    const [busqueda, setBusqueda] = useState("");

    useEffect(() => {
        fetchPlanes();
    }, [fetchPlanes]);

    // Función para obtener sesiones por plan
    const getSesionesByPlan = (planId) => {
        return sesiones.filter((sesion) => sesion.planId === planId);
    };

    // Filtrar sesiones
    const sesionesFiltradas = sesiones.filter((sesion) => {
        // Filtro por plan
        if (filtroPlan !== "todos" && sesion.planId !== parseInt(filtroPlan)) return false;

        // Filtro por búsqueda
        if (busqueda) {
            const searchLower = busqueda.toLowerCase();
            return (
                (sesion.notas?.toLowerCase().includes(searchLower)) ||
                (sesion.fisioterapeuta?.toLowerCase().includes(searchLower)) ||
                (sesion.tipo?.toLowerCase().includes(searchLower))
            );
        }

        return true;
    });

    // Ordenar por fecha (más recientes primero)
    const sesionesOrdenadas = [...sesionesFiltradas].sort((a, b) => {
        const fechaA = new Date(a.fecha || 0);
        const fechaB = new Date(b.fecha || 0);
        return fechaB - fechaA;
    });

    if (loadingSesiones && sesiones.length === 0) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto space-y-6">
                {/* Header */}
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <div className="p-4 bg-blue-600 rounded-xl shadow-lg shadow-blue-500/20 text-white">
                            <Activity className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mis Sesiones</h1>
                            <p className="text-slate-500 text-sm mt-1">Historial de sesiones completadas</p>
                        </div>
                    </div>
                </div>

                {/* Estadísticas Rápidas */}
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-blue-100 rounded-lg">
                            <CheckCircle className="w-6 h-6 text-blue-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">{sesiones.length}</p>
                            <p className="text-sm text-slate-500">Total Sesiones</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-green-100 rounded-lg">
                            <Clock className="w-6 h-6 text-green-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">
                                {sesiones.filter((s) => {
                                    const fecha = new Date(s.fecha);
                                    const ahora = new Date();
                                    return fecha.getMonth() === ahora.getMonth() && fecha.getFullYear() === ahora.getFullYear();
                                }).length}
                            </p>
                            <p className="text-sm text-slate-500">Este Mes</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-indigo-100 rounded-lg">
                            <Activity className="w-6 h-6 text-indigo-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">{planes.length}</p>
                            <p className="text-sm text-slate-500">Planes con Sesiones</p>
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
                                placeholder="Buscar en notas o fisioterapeuta..."
                                value={busqueda}
                                onChange={(e) => setBusqueda(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none transition-all"
                            />
                        </div>

                        {/* Filtro por Plan */}
                        <div className="flex items-center gap-2">
                            <Filter className="w-5 h-5 text-slate-400" />
                            <select
                                value={filtroPlan}
                                onChange={(e) => setFiltroPlan(e.target.value)}
                                className="px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none bg-white"
                            >
                                <option value="todos">Todos los planes</option>
                                {planes.map((plan) => (
                                    <option key={plan.id} value={plan.id}>
                                        {plan.tipoTerapia || `Plan #${plan.id}`}
                                    </option>
                                ))}
                            </select>
                        </div>
                    </div>
                </div>

                {/* Lista de Sesiones */}
                <div className="space-y-4">
                    {errorSesiones ? (
                        <div className="bg-red-50 border border-red-200 rounded-xl p-6 text-center">
                            <AlertCircle className="w-12 h-12 text-red-600 mx-auto mb-3" />
                            <h2 className="text-lg font-bold text-red-900 mb-2">Error al cargar sesiones</h2>
                            <p className="text-red-700">{errorSesiones}</p>
                        </div>
                    ) : sesionesOrdenadas.length > 0 ? (
                        sesionesOrdenadas.map((sesion) => (
                            <SesionCard key={sesion.id} sesion={sesion} expanded />
                        ))
                    ) : (
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-12 text-center">
                            <Activity className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                            <h3 className="text-lg font-bold text-slate-800 mb-2">
                                {busqueda ? "No se encontraron resultados" : "No hay sesiones"}
                            </h3>
                            <p className="text-slate-500">
                                {busqueda
                                    ? "Intenta con otros términos de búsqueda"
                                    : "Aún no has tenido sesiones completadas"}
                            </p>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
}
