import { useState, useEffect } from "react";
import { History, Printer, Download, FileText, Calendar, User, Activity, Pill, AlertCircle } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import AlergiasAlert from "@/components/paciente/AlergiasAlert";
import MedicamentosCard from "@/components/paciente/MedicamentosCard";

/**
 * Página de Mi Historial - Paciente
 * Muestra el historial clínico completo del paciente
 */
export default function MiHistorialPage() {
    const { user } = useAuth();
    const {
        paciente,
        historial,
        loadingHistorial,
        loadingPerfil,
        errorHistorial,
        fetchHistorial,
        fetchPerfil,
    } = usePaciente();

    useEffect(() => {
        fetchPerfil();
        fetchHistorial();
    }, [fetchPerfil, fetchHistorial]);

    // Función auxiliar para formatear valores que pueden ser objetos o strings
    const formatValue = (value) => {
        if (!value) return "No establecido";
        if (typeof value === "object") {
            if (value.nombre) return value.nombre;
            if (value.nombreEPS) return value.nombreEPS;
            return JSON.stringify(value);
        }
        return value;
    };

    const isLoading = loadingHistorial || loadingPerfil;

    // Verificar si el historial está vacío (paciente sin historial)
    // Error 404 también cuenta como "sin historial"
    const noTieneHistorial = (!historial && !loadingHistorial) ||
        (errorHistorial && errorHistorial.status === 404);

    if (isLoading) {
        return <LoadingSpinner />;
    }

    // Si no tiene historial o hay error 404, mostrar mensaje amigable
    if (noTieneHistorial) {
        return (
            <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
                <div className="max-w-5xl mx-auto space-y-6">
                    {/* Header */}
                    <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                        <div className="flex items-center gap-4">
                            <div className="p-4 bg-purple-600 rounded-xl shadow-lg shadow-purple-500/20 text-white">
                                <History className="w-8 h-8" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mi Historial</h1>
                                <p className="text-slate-500 text-sm mt-1">Resumen de tu información clínica</p>
                            </div>
                        </div>
                    </div>

                    {/* Mensaje de Sin Historial */}
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                        <div className="text-center py-12">
                            <History className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                            <h2 className="text-xl font-bold text-slate-700 mb-2">No tienes historial clínico</h2>
                            <p className="text-slate-500 mb-4">
                                Cuando un fisioterapeuta registre tu diagnóstico, podrás ver tu historial clínico aquí.
                            </p>
                            <p className="text-sm text-slate-400">
                                Por favor, agenda una cita para obtener tu diagnóstico inicial.
                            </p>
                            <a
                                href="/paciente/citas"
                                className="mt-6 inline-flex items-center gap-2 px-6 py-3 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg transition-colors"
                            >
                                <Calendar className="w-4 h-4" />
                                Agendar Cita
                            </a>
                        </div>
                    </div>

                    {/* Información del Paciente */}
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                        <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
                            <User className="w-5 h-5 text-indigo-600" />
                            Datos Personales
                        </h2>

                        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div>
                                <label className="block text-sm font-semibold text-slate-700 mb-1">Nombre Completo</label>
                                <p className="text-slate-800 font-medium">
                                    {paciente?.primerNombre} {paciente?.segundoNombre || ""} {paciente?.primerApellido}{" "}
                                    {paciente?.segundoApellido || ""}
                                </p>
                            </div>
                            <div>
                                <label className="block text-sm font-semibold text-slate-700 mb-1">Documento</label>
                                <p className="text-slate-800 font-medium">
                                    {formatValue(paciente?.tipoDocumento)} {paciente?.numeroDocumento}
                                </p>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        );
    }

    if (errorHistorial) {
        return (
            <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans">
                <div className="max-w-5xl mx-auto">
                    <div className="bg-red-50 border border-red-200 rounded-xl p-6 text-center">
                        <AlertCircle className="w-12 h-12 text-red-600 mx-auto mb-3" />
                        <h2 className="text-lg font-bold text-red-900 mb-2">Error al cargar historial</h2>
                        <p className="text-red-700">{errorHistorial}</p>
                        <button
                            onClick={fetchHistorial}
                            className="mt-4 px-4 py-2 bg-red-600 hover:bg-red-700 text-white font-medium rounded-lg"
                        >
                            Reintentar
                        </button>
                    </div>
                </div>
            </div>
        );
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto space-y-6">
                {/* Header */}
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <div className="p-4 bg-purple-600 rounded-xl shadow-lg shadow-purple-500/20 text-white">
                            <History className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mi Historial</h1>
                            <p className="text-slate-500 text-sm mt-1">Resumen de tu información clínica</p>
                        </div>
                    </div>
                    <button className="inline-flex items-center justify-center gap-2 px-4 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg transition-colors">
                        <Printer className="w-4 h-4" />
                        Imprimir
                    </button>
                </div>

                {/* Información del Paciente */}
                <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                    <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
                        <User className="w-5 h-5 text-indigo-600" />
                        Datos Personales
                    </h2>

                    <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                        <div>
                            <label className="block text-sm font-semibold text-slate-700 mb-1">Nombre Completo</label>
                            <p className="text-slate-800 font-medium">
                                {paciente?.primerNombre} {paciente?.segundoNombre || ""} {paciente?.primerApellido}{" "}
                                {paciente?.segundoApellido || ""}
                            </p>
                        </div>
                        <div>
                            <label className="block text-sm font-semibold text-slate-700 mb-1">Documento</label>
                            <p className="text-slate-800 font-medium">
                                {formatValue(paciente?.tipoDocumento)} {paciente?.numeroDocumento}
                            </p>
                        </div>
                        <div>
                            <label className="block text-sm font-semibold text-slate-700 mb-1">Fecha de Nacimiento</label>
                            <p className="text-slate-800 font-medium">
                                {paciente?.fechaNacimiento
                                    ? new Date(paciente.fechaNacimiento).toLocaleDateString("es-ES", {
                                        year: "numeric",
                                        month: "long",
                                        day: "numeric",
                                    })
                                    : "No especificada"}
                            </p>
                        </div>
                        <div>
                            <label className="block text-sm font-semibold text-slate-700 mb-1">Tipo de Sangre</label>
                            <p className="text-slate-800 font-medium">{paciente?.tipoDeSangre || "No especificado"}</p>
                        </div>
                    </div>
                </section>

                {/* Alergias */}
                {paciente?.alergias && paciente.alergias.length > 0 && (
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                        <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
                            <AlertCircle className="w-5 h-5 text-red-600" />
                            Alergias
                        </h2>
                        <AlergiasAlert alergias={paciente.alergias} />
                    </section>
                )}

                {/* Medicamentos */}
                {paciente?.medicamentos && paciente.medicamentos.length > 0 && (
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                        <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
                            <Pill className="w-5 h-5 text-blue-600" />
                            Medicamentos Actuales
                        </h2>
                        <MedicamentosCard medicamentos={paciente.medicamentos} />
                    </section>
                )}

                {/* Tratamientos */}
                <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                    <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
                        <Activity className="w-5 h-5 text-green-600" />
                        Tratamientos Realizados
                    </h2>
                    <div className="text-center py-8 bg-slate-50 rounded-lg">
                        <Activity className="w-12 h-12 text-slate-300 mx-auto mb-3" />
                        <p className="text-slate-500 font-medium">
                            Consulta tus tratamientos en la sección de Mis Tratamientos
                        </p>
                        <a
                            href="/paciente/tratamientos"
                            className="mt-3 inline-flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg transition-colors"
                        >
                            Ver Mis Tratamientos
                        </a>
                    </div>
                </section>

                {/* Citas */}
                <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                    <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
                        <Calendar className="w-5 h-5 text-purple-600" />
                        Historial de Citas
                    </h2>
                    <div className="text-center py-8 bg-slate-50 rounded-lg">
                        <Calendar className="w-12 h-12 text-slate-300 mx-auto mb-3" />
                        <p className="text-slate-500 font-medium">
                            Consulta tu historial de citas en la sección de Mis Citas
                        </p>
                        <a
                            href="/paciente/citas"
                            className="mt-3 inline-flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg transition-colors"
                        >
                            Ver Mis Citas
                        </a>
                    </div>
                </section>
            </div>
        </div>
    );
}
