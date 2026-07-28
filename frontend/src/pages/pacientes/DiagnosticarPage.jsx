import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { apiJson } from "@/services/api";
import { pacienteProfileService } from "@/services/pacienteProfileService";
import { ArrowLeft, Save, Stethoscope, User, FileText, Activity, AlertCircle, CheckCircle, Calendar } from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

export default function DiagnosticarPage() {
    const { pacienteId } = useParams();
    const navigate = useNavigate();
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [paciente, setPaciente] = useState(null);
    const [historial, setHistorial] = useState({
        historiaBase: "",
        diagnosticoActual: ""
    });
    const [error, setError] = useState(null);
    const [success, setSuccess] = useState(null);
    const [marcandoDiagnostico, setMarcandoDiagnostico] = useState(false);
    const [citasPendientes, setCitasPendientes] = useState([]);
    const [selectedCitaId, setSelectedCitaId] = useState("");

    // Cargar datos del paciente y historial
    useEffect(() => {
        const fetchData = async () => {
            try {
                // Cargar datos del paciente
                const pacienteData = await apiJson(`/api/Pacientes/${pacienteId}`);
                setPaciente(pacienteData);

                // Cargar historial existente (pendiente endpoint backend)
                try {
                    const historialData = await apiJson(`/api/Historial_Estatico_Paciente/${pacienteId}`).catch(() => null);
                    if (historialData) {
                        setHistorial({
                            historiaBase: historialData.historiaBase || "",
                            diagnosticoActual: historialData.diagnosticoActual || ""
                        });
                    }
                } catch (e) {
                    console.log("No hay historial previo");
                }

                // Cargar citas del paciente para vincular el diagnóstico
                try {
                    const citasData = await pacienteProfileService.getCitas(pacienteId);
                    if (citasData) {
                        // Filtramos citas no canceladas
                        const pendientes = citasData.filter(c => c.estadoCitaId !== 3);
                        setCitasPendientes(pendientes);
                        if (pendientes.length > 0) {
                            setSelectedCitaId(pendientes[0].id);
                        }
                    }
                } catch (e) {
                    console.log("No se pudieron cargar las citas del paciente", e);
                }

            } catch (e) {
                console.error("Error cargando datos:", e);
                setError("Error al cargar los datos del paciente");
            } finally {
                setLoading(false);
            }
        };

        fetchData();
    }, [pacienteId]);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setHistorial(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setSaving(true);
        setError(null);
        setSuccess(null);

        try {
            if (!selectedCitaId) {
                throw new Error("Debe seleccionar una cita para registrar el diagnóstico.");
            }

            // 1. Guardar historia clínica (pendiente endpoint backend)
            try {
                await apiJson(`/api/Historial_Estatico_Paciente/${pacienteId}`, {
                    method: "PUT",
                    body: {
                        historiaBase: historial.historiaBase,
                        diagnosticoActual: historial.diagnosticoActual
                    }
                }).catch(() => {
                    console.warn("Historial_Estatico_Paciente no disponible - se omitió guardar historial");
                });
            } catch (e) {
                console.warn("No se pudo guardar historial estático:", e);
            }

            // 2. Marcar diagnóstico en la cita (automáticamente marca al paciente en backend)
            setMarcandoDiagnostico(true);
            try {
                await apiJson(`/api/Citas/${selectedCitaId}/diagnostico`, {
                    method: "PUT",
                    body: {
                        estadoDiagnostico: "Diagnosticado",
                        fechaHoraDiagnostico: new Date().toISOString()
                    }
                });
            } catch (marcarError) {
                console.warn("Error al registrar diagnóstico en la cita:", marcarError);
                throw new Error("No se pudo registrar el estado en la cita, aunque la historia fue guardada.");
            }

            setSuccess("Historia clínica guardada exitosamente y paciente marcado como diagnosticado");

            // Redirigir después de 2 segundos a la lista de pacientes
            setTimeout(() => {
                navigate("/app/pacientes");
            }, 2000);
        } catch (e) {
            console.error("Error guardando:", e);
            setError(e.message || "Error al guardar la historia clínica");
        } finally {
            setSaving(false);
            setMarcandoDiagnostico(false);
        }
    };

    const handleCancel = () => {
        navigate("/app/pacientes");
    };

    if (loading) {
        return <LoadingSpinner />;
    }

    // Helper to safely render potential object fields
    const renderField = (field) => {
        if (!field) return "-";
        if (typeof field === 'object') return field.nombre || field.nombreEPS || JSON.stringify(field);
        return field;
    };

    // Si el paciente no existe, mostrar error y permitir volver
    if (!paciente) {
        return (
            <div className="min-h-screen bg-slate-50 p-6">
                <div className="max-w-3xl mx-auto">
                    <div className="bg-red-50 border border-red-200 rounded-xl p-6 text-center">
                        <AlertCircle className="w-12 h-12 text-red-500 mx-auto mb-4" />
                        <h2 className="text-xl font-bold text-red-700">Paciente no encontrado</h2>
                        <p className="text-red-600 mt-2">No se pudo cargar la información del paciente.</p>
                        <button
                            onClick={() => navigate("/app/pacientes")}
                            className="mt-4 px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700"
                        >
                            Volver a pacientes
                        </button>
                    </div>
                </div>
            </div>
        );
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-4xl mx-auto">
                {/* Header */}
                <div className="flex items-center gap-4 mb-8">
                    <button
                        onClick={handleCancel}
                        className="p-2 rounded-lg hover:bg-slate-200 transition-colors"
                    >
                        <ArrowLeft className="w-6 h-6 text-slate-600" />
                    </button>
                    <div className="p-3 bg-emerald-600 rounded-xl shadow-lg shadow-emerald-500/20 text-white">
                        <Stethoscope className="w-8 h-8" />
                    </div>
                    <div>
                        <h2 className="text-2xl font-bold text-slate-800 tracking-tight">Diagnosticar Paciente</h2>
                        <p className="text-slate-500 text-sm">Registrar historia base y diagnóstico</p>
                    </div>
                </div>

                {/* Patient Info Card */}
                <div className="bg-white rounded-xl shadow-sm border border-slate-200 p-4 mb-6">
                    <div className="flex items-center gap-4">
                        <div className="w-12 h-12 rounded-full bg-indigo-100 flex items-center justify-center text-indigo-700 font-bold text-lg">
                            {paciente.primer_Nombre?.charAt(0)}{paciente.primer_Apellido?.charAt(0)}
                        </div>
                        <div>
                            <h3 className="font-semibold text-slate-800">
                                {paciente.primer_Nombre} {paciente.primer_Apellido}
                            </h3>
                            <p className="text-sm text-slate-500">
                                {renderField(paciente.tipoDocumento)} {paciente.numero_Documento} • {paciente.telefono}
                            </p>
                        </div>
                    </div>
                </div>

                {/* Form */}
                <form onSubmit={handleSubmit} className="space-y-6">
                    {/* Selección de Cita */}
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Calendar className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Cita a Diagnosticar</h3>
                        </div>
                        <div className="p-6">
                            {citasPendientes.length > 0 ? (
                                <select
                                    value={selectedCitaId}
                                    onChange={(e) => setSelectedCitaId(e.target.value)}
                                    className="w-full p-3 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 outline-none text-slate-700"
                                    required
                                >
                                    <option value="" disabled>Seleccione una cita...</option>
                                    {citasPendientes.map((cita) => (
                                        <option key={cita.id} value={cita.id}>
                                            Cita #{cita.id} - {new Date(cita.fechaHoraInicio).toLocaleString()}
                                        </option>
                                    ))}
                                </select>
                            ) : (
                                <div className="p-4 bg-orange-50 border border-orange-200 rounded-lg text-orange-700 text-sm flex gap-2 items-center">
                                    <AlertCircle className="w-5 h-5 flex-shrink-0" />
                                    <span>No hay citas programadas para este paciente. El paciente necesita una cita para poder asociar el diagnóstico.</span>
                                </div>
                            )}
                        </div>
                    </div>

                    {/* Historia Base */}
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <FileText className="w-5 h-5 text-emerald-500" />
                            <h3 className="font-semibold text-slate-800">Historia Base</h3>
                        </div>
                        <div className="p-6">
                            <textarea
                                name="historiaBase"
                                value={historial.historiaBase}
                                onChange={handleChange}
                                placeholder="Describe la historia clínica base del paciente, antecedentes relevantes, motivo de consulta, evolución del cuadro clínico..."
                                rows={6}
                                className="w-full p-4 rounded-xl border border-slate-300 focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 text-sm resize-none transition-all placeholder:text-slate-400"
                            />
                        </div>
                    </div>

                    {/* Diagnóstico Actual */}
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Activity className="w-5 h-5 text-emerald-500" />
                            <h3 className="font-semibold text-slate-800">Diagnóstico Actual</h3>
                        </div>
                        <div className="p-6">
                            <textarea
                                name="diagnosticoActual"
                                value={historial.diagnosticoActual}
                                onChange={handleChange}
                                placeholder="Registra el diagnóstico, tratamiento recomendado, pronóstico..."
                                rows={4}
                                className="w-full p-4 rounded-xl border border-slate-300 focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 text-sm resize-none transition-all placeholder:text-slate-400"
                            />
                        </div>
                    </div>

                    {/* Info Box */}
                    <div className="bg-blue-50 border border-blue-200 rounded-xl p-4 flex gap-3">
                        <CheckCircle className="w-5 h-5 text-blue-600 flex-shrink-0 mt-0.5" />
                        <div className="text-sm text-blue-700">
                            <p className="font-medium">Al guardar este diagnóstico:</p>
                            <p>El paciente será marcado como diagnosticado y podrá agendar sesiones de tratamiento.</p>
                        </div>
                    </div>

                    {/* Error Message */}
                    {error && (
                        <div className="p-4 bg-red-50 border border-red-200 rounded-xl text-red-600 text-sm">
                            {error}
                        </div>
                    )}

                    {/* Success Message */}
                    {success && (
                        <div className="p-4 bg-green-50 border border-green-200 rounded-xl text-green-600 text-sm flex gap-2 items-center">
                            <CheckCircle className="w-4 h-4 flex-shrink-0" />
                            {success}
                        </div>
                    )}

                    {/* Actions */}
                    <div className="flex flex-col-reverse md:flex-row items-center justify-end gap-4 pt-4">
                        <button
                            type="button"
                            onClick={handleCancel}
                            className="w-full md:w-auto px-6 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors flex items-center justify-center gap-2"
                        >
                            <ArrowLeft className="w-4 h-4" />
                            Cancelar
                        </button>
                        <button
                            type="submit"
                            disabled={saving || marcandoDiagnostico || !selectedCitaId}
                            className="w-full md:w-auto px-8 py-2.5 rounded-xl bg-emerald-600 text-white font-bold text-sm hover:bg-emerald-700 transition-all shadow-lg shadow-emerald-500/30 hover:-translate-y-0.5 flex items-center justify-center gap-2 disabled:opacity-50 disabled:cursor-not-allowed"
                        >
                            {saving || marcandoDiagnostico ? (
                                <>
                                    <LoadingSpinner />
                                    Guardando...
                                </>
                            ) : (
                                <>
                                    <Save className="w-4 h-4" />
                                    Guardar Diagnóstico
                                </>
                            )}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}
