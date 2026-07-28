import { useState, useEffect } from "react";
import { Calendar, Filter, Search, Clock, CheckCircle, XCircle, AlertCircle, ChevronDown } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import CitaPacienteCard from "@/components/paciente/CitaPacienteCard";
import { useSignalR, useNotifications } from "@/hooks/useSignalR";

/**
 * Página de Mis Citas - Paciente
 * Muestra el listado de citas pasadas y futuras del paciente
 */
export default function MisCitasPage() {
    const { user } = useAuth();
    const {
        citas,
        loadingCitas,
        errorCitas,
        fetchCitas,
        cancelarCita,
    } = usePaciente();

    // SignalR
    const { isConnected, connect, disconnect } = useSignalR();
    const [nuevaNotificacion, setNuevaNotificacion] = useState(false);

    // Escuchar notificaciones de SignalR
    useNotifications((message) => {
        console.log("[MisCitas] Notificación recibida:", message);
        // Refrescar citas cuando se reciba una notificación
        fetchCitas();
        setNuevaNotificacion(true);
        setTimeout(() => setNuevaNotificacion(false), 3000);
    });

    const [filtro, setFiltro] = useState("todas"); // todas, proximas, pasadas, canceladas
    const [busqueda, setBusqueda] = useState("");
    const [cancelando, setCancelando] = useState(null);

    useEffect(() => {
        fetchCitas();
        // Conectar a SignalR
        connect();

        return () => {
            disconnect();
        };
    }, [fetchCitas, connect, disconnect]);

    // Filtrar citas
    const citasFiltradas = citas.filter((cita) => {
        const ahora = new Date();
        const fechaCita = new Date(cita.fecha);

        // Filtro por tipo
        if (filtro === "proximas" && fechaCita <= ahora) return false;
        if (filtro === "pasadas" && fechaCita > ahora) return false;
        if (filtro === "canceladas" && cita.estado !== "Cancelada") return false;

        // Filtro por búsqueda
        if (busqueda) {
            const searchLower = busqueda.toLowerCase();
            return (
                (cita.fisioterapeuta?.nombre?.toLowerCase().includes(searchLower)) ||
                (cita.tipoTerapia?.toLowerCase().includes(searchLower)) ||
                (cita.notas?.toLowerCase().includes(searchLower))
            );
        }

        return true;
    });

    // Ordenar por fecha (más recientes primero)
    const citasOrdenadas = [...citasFiltradas].sort((a, b) => {
        const fechaA = new Date(a.fecha);
        const fechaB = new Date(b.fecha);
        return filtro === "pasadas" ? fechaB - fechaA : fechaA - fechaB;
    });

    const handleCancelar = async (citaId) => {
        if (!confirm("¿Estás seguro de que deseas cancelar esta cita?")) return;

        setCancelando(citaId);
        try {
            await cancelarCita(citaId);
            alert("Cita cancelada exitosamente");
        } catch (error) {
            alert("Error al cancelar la cita: " + error.message);
        } finally {
            setCancelando(null);
        }
    };

    // Contadores para badges
    const citasProximas = citas.filter((c) => new Date(c.fecha) > new Date() && c.estado !== "Cancelada");
    const citasPasadas = citas.filter((c) => new Date(c.fecha) <= new Date() && c.estado !== "Cancelada");
    const citasCanceladas = citas.filter((c) => c.estado === "Cancelada");

    if (loadingCitas && citas.length === 0) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto space-y-6">
                {/* Header */}
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <div className="p-4 bg-teal-600 rounded-xl shadow-lg shadow-teal-500/20 text-white">
                            <Calendar className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mis Citas</h1>
                            <p className="text-slate-500 text-sm mt-1">Gestiona tus citas y turnos</p>
                        </div>
                    </div>
                    {/* Indicador de conexión SignalR */}
                    <div className="flex items-center gap-2">
                        <span className={`h-2.5 w-2.5 rounded-full ${isConnected ? 'bg-green-500 animate-pulse' : 'bg-red-400'}`}></span>
                        <span className="text-xs text-slate-500">{isConnected ? 'Tiempo real activo' : 'Conectando...'}</span>
                        {nuevaNotificacion && (
                            <span className="ml-2 px-2 py-1 bg-teal-100 text-teal-700 text-xs font-medium rounded-full animate-pulse">
                                ¡Nueva cita!
                            </span>
                        )}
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
                                placeholder="Buscar por fisioterapeuta o tipo de terapia..."
                                value={busqueda}
                                onChange={(e) => setBusqueda(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none transition-all"
                            />
                        </div>

                        {/* Filtros */}
                        <div className="flex flex-wrap gap-2">
                            <button
                                onClick={() => setFiltro("todas")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "todas"
                                    ? "bg-indigo-600 text-white shadow-md"
                                    : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <Filter className="w-4 h-4" />
                                Todas ({citas.length})
                            </button>
                            <button
                                onClick={() => setFiltro("proximas")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "proximas"
                                    ? "bg-indigo-600 text-white shadow-md"
                                    : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <Clock className="w-4 h-4" />
                                Próximas ({citasProximas.length})
                            </button>
                            <button
                                onClick={() => setFiltro("pasadas")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "pasadas"
                                    ? "bg-indigo-600 text-white shadow-md"
                                    : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <CheckCircle className="w-4 h-4" />
                                Pasadas ({citasPasadas.length})
                            </button>
                            <button
                                onClick={() => setFiltro("canceladas")}
                                className={`px-4 py-2.5 rounded-lg font-medium transition-all flex items-center gap-2 ${filtro === "canceladas"
                                    ? "bg-indigo-600 text-white shadow-md"
                                    : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                                    }`}
                            >
                                <XCircle className="w-4 h-4" />
                                Canceladas ({citasCanceladas.length})
                            </button>
                        </div>
                    </div>
                </div>

                {/* Lista de Citas */}
                <div className="space-y-4">
                    {errorCitas ? (
                        <div className="bg-red-50 border border-red-200 rounded-xl p-6 text-center">
                            <AlertCircle className="w-12 h-12 text-red-600 mx-auto mb-3" />
                            <h2 className="text-lg font-bold text-red-900 mb-2">Error al cargar citas</h2>
                            <p className="text-red-700">{errorCitas}</p>
                            <button
                                onClick={fetchCitas}
                                className="mt-4 px-4 py-2 bg-red-600 hover:bg-red-700 text-white font-medium rounded-lg"
                            >
                                Reintentar
                            </button>
                        </div>
                    ) : citasOrdenadas.length > 0 ? (
                        citasOrdenadas.map((cita) => (
                            <CitaPacienteCard
                                key={cita.id}
                                cita={cita}
                                onCancelar={handleCancelar}
                                isCanceling={cancelando === cita.id}
                                showCancelButton={
                                    filtro !== "canceladas" &&
                                    filtro !== "pasadas" &&
                                    new Date(cita.fecha) > new Date() &&
                                    cita.estado !== "Cancelada"
                                }
                            />
                        ))
                    ) : (
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-12 text-center">
                            <Calendar className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                            <h3 className="text-lg font-bold text-slate-800 mb-2">
                                {busqueda ? "No se encontraron resultados" : "No hay citas"}
                            </h3>
                            <p className="text-slate-500">
                                {busqueda
                                    ? "Intenta con otros términos de búsqueda"
                                    : filtro === "proximas"
                                        ? "No tienes citas próximas programadas"
                                        : filtro === "pasadas"
                                            ? "No has tenido citas sebelumnya"
                                            : filtro === "canceladas"
                                                ? "No tienes citas canceladas"
                                                : "No hay citas disponibles"}
                            </p>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
}
