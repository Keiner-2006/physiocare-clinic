import { useEffect } from "react";
import { Calendar, Activity, FileText, Clock, ArrowRight, CheckCircle, AlertCircle } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import StatCard from "@/components/ui/StatCard";
import CitaPacienteCard from "@/components/paciente/CitaPacienteCard";
import ProgressPlan from "@/components/paciente/ProgressPlan";

/**
 * Dashboard del paciente - Página principal
 * Muestra resumen de citas próximas, sesiones completadas y tratamientos activos
 */
export default function PacienteDashboardPage() {
    const { user } = useAuth();
    const {
        paciente,
        citas,
        citasProximas,
        planesActivos,
        sesiones,
        loadingCitas,
        loadingPlanes,
        loadingSesiones,
        loadingPerfil,
        errorCitas,
        errorPlanes,
        fetchCitas,
        fetchPlanes,
    } = usePaciente();

    // Cargar datos al montar
    useEffect(() => {
        fetchCitas();
        fetchPlanes();
    }, [fetchCitas, fetchPlanes]);

    const isLoading = loadingCitas || loadingPlanes || loadingSesiones || loadingPerfil;

    if (isLoading && !paciente) {
        return <LoadingSpinner />;
    }

    // Calcular sesiones completadas del mes actual
    const sesionesCompletadasEsteMes = sesiones.filter((sesion) => {
        const fecha = new Date(sesion.fecha);
        const ahora = new Date();
        return (
            fecha.getMonth() === ahora.getMonth() &&
            fecha.getFullYear() === ahora.getFullYear()
        );
    }).length;

    // Obtener las próximas 3 citas
    const proximasCitas = citasProximas.slice(0, 3);

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-7xl mx-auto space-y-6">
                {/* Header de Bienvenida */}
                <div className="bg-gradient-to-r from-indigo-600 to-indigo-800 rounded-2xl p-6 text-white shadow-lg">
                    <h1 className="text-2xl lg:text-3xl font-bold mb-2">
                        ¡Bienvenido, {paciente?.primerNombre || "Paciente"}!
                    </h1>
                    <p className="text-indigo-100">
                        Aquí está el resumen de tu progreso en PhysioCare
                    </p>
                </div>

                {/* Estadísticas Rápidas */}
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                    <StatCard
                        title="Citas Próximas"
                        value={citasProximas.length}
                        icon={Calendar}
                        color="indigo"
                    />
                    <StatCard
                        title="Tratamientos Activos"
                        value={planesActivos.length}
                        icon={Activity}
                        color="green"
                    />
                    <StatCard
                        title="Sesiones Este Mes"
                        value={sesionesCompletadasEsteMes}
                        icon={CheckCircle}
                        color="blue"
                    />
                    <StatCard
                        title="Documentos"
                        value={0}
                        icon={FileText}
                        color="orange"
                    />
                </div>

                {/* Contenido Principal */}
                <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
                    {/* Columna Izquierda: Citas Próximas */}
                    <div className="lg:col-span-2 space-y-6">
                        {/* Citas Próximas */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                            <div className="flex items-center justify-between mb-6">
                                <h2 className="text-xl font-bold text-slate-800 flex items-center gap-2">
                                    <Calendar className="w-5 h-5 text-indigo-600" />
                                    Próximas Citas
                                </h2>
                                <a
                                    href="/paciente/citas"
                                    className="text-sm text-indigo-600 hover:text-indigo-700 font-medium flex items-center gap-1"
                                >
                                    Ver todas <ArrowRight className="w-4 h-4" />
                                </a>
                            </div>

                            {errorCitas ? (
                                <div className="bg-red-50 border border-red-200 rounded-lg p-4 text-center">
                                    <AlertCircle className="w-6 h-6 text-red-600 mx-auto mb-2" />
                                    <p className="text-red-700">{errorCitas}</p>
                                </div>
                            ) : proximasCitas.length > 0 ? (
                                <div className="space-y-4">
                                    {proximasCitas.map((cita) => (
                                        <CitaPacienteCard key={cita.id} cita={cita} />
                                    ))}
                                </div>
                            ) : (
                                <div className="text-center py-8 bg-slate-50 rounded-lg">
                                    <Calendar className="w-12 h-12 text-slate-300 mx-auto mb-3" />
                                    <p className="text-slate-500 font-medium">
                                        No tienes citas próximas programadas
                                    </p>
                                    <p className="text-slate-400 text-sm mt-1">
                                        Contacta a tu fisioterapeuta para agendar una cita
                                    </p>
                                </div>
                            )}
                        </section>

                        {/* Tratamientos Activos */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                            <div className="flex items-center justify-between mb-6">
                                <h2 className="text-xl font-bold text-slate-800 flex items-center gap-2">
                                    <Activity className="w-5 h-5 text-green-600" />
                                    Tratamientos Activos
                                </h2>
                                <a
                                    href="/paciente/tratamientos"
                                    className="text-sm text-indigo-600 hover:text-indigo-700 font-medium flex items-center gap-1"
                                >
                                    Ver todos <ArrowRight className="w-4 h-4" />
                                </a>
                            </div>

                            {errorPlanes ? (
                                <div className="bg-red-50 border border-red-200 rounded-lg p-4 text-center">
                                    <AlertCircle className="w-6 h-6 text-red-600 mx-auto mb-2" />
                                    <p className="text-red-700">{errorPlanes}</p>
                                </div>
                            ) : planesActivos.length > 0 ? (
                                <div className="space-y-4">
                                    {planesActivos.slice(0, 3).map((plan) => (
                                        <ProgressPlan key={plan.id} plan={plan} />
                                    ))}
                                </div>
                            ) : (
                                <div className="text-center py-8 bg-slate-50 rounded-lg">
                                    <Activity className="w-12 h-12 text-slate-300 mx-auto mb-3" />
                                    <p className="text-slate-500 font-medium">
                                        No tienes tratamientos activos
                                    </p>
                                    <p className="text-slate-400 text-sm mt-1">
                                        Tu fisioterapeuta te asignará un plan de tratamiento
                                    </p>
                                </div>
                            )}
                        </section>
                    </div>

                    {/* Columna Derecha: Accesos Rápidos */}
                    <div className="space-y-6">
                        {/* Accesos Rápidos */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                            <h2 className="text-lg font-bold text-slate-800 mb-4">
                                Accesos Rápidos
                            </h2>
                            <div className="space-y-3">
                                <a
                                    href="/paciente/informacion"
                                    className="flex items-center gap-3 p-3 rounded-lg hover:bg-slate-50 transition-colors"
                                >
                                    <div className="p-2 bg-indigo-100 rounded-lg">
                                        <Clock className="w-5 h-5 text-indigo-600" />
                                    </div>
                                    <div>
                                        <p className="font-medium text-slate-800">Mi Información</p>
                                        <p className="text-sm text-slate-500">Ver y editar perfil</p>
                                    </div>
                                </a>
                                <a
                                    href="/paciente/sesiones"
                                    className="flex items-center gap-3 p-3 rounded-lg hover:bg-slate-50 transition-colors"
                                >
                                    <div className="p-2 bg-green-100 rounded-lg">
                                        <CheckCircle className="w-5 h-5 text-green-600" />
                                    </div>
                                    <div>
                                        <p className="font-medium text-slate-800">Mis Sesiones</p>
                                        <p className="text-sm text-slate-500">Ver historial de sesiones</p>
                                    </div>
                                </a>
                                <a
                                    href="/paciente/documentos"
                                    className="flex items-center gap-3 p-3 rounded-lg hover:bg-slate-50 transition-colors"
                                >
                                    <div className="p-2 bg-orange-100 rounded-lg">
                                        <FileText className="w-5 h-5 text-orange-600" />
                                    </div>
                                    <div>
                                        <p className="font-medium text-slate-800">Mis Documentos</p>
                                        <p className="text-sm text-slate-500">Ver documentos clínicos</p>
                                    </div>
                                </a>
                            </div>
                        </section>

                        {/* Información de Contacto */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                            <h2 className="text-lg font-bold text-slate-800 mb-4">
                                ¿Necesitas Ayuda?
                            </h2>
                            <div className="bg-indigo-50 rounded-lg p-4">
                                <p className="text-indigo-800 text-sm">
                                    Si tienes preguntas sobre tu tratamiento o necesitas agendar una cita, contacta a tu fisioterapeuta o llama a nuestra línea de atención.
                                </p>
                                <button className="mt-3 w-full py-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg transition-colors">
                                    Contactar Soporte
                                </button>
                            </div>
                        </section>
                    </div>
                </div>
            </div>
        </div>
    );
}
