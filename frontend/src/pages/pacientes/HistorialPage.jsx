import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { PDFDownloadLink } from "@react-pdf/renderer";
import { apiJson } from "@/services/api";
import HistorialClinicoPDF from "@/pdf/HistorialClinicoPDF";
import { Printer, Activity, CreditCard, Download, FileText, FolderOpen, History, Mail, Phone, ScrollText, User, Users, ArrowLeft } from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

export default function HistorialPage() {
    const { pacienteId } = useParams();
    const navigate = useNavigate();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        async function fetchHistorial() {
            try {
                const json = await apiJson(`/api/Historial_Estatico_Paciente/${pacienteId}`).catch(() => null);
                if (json) {
                    setData(json);
                } else {
                    // Si no hay historial, cargar datos básicos del paciente
                    const paciente = await apiJson(`/api/Pacientes/${pacienteId}`);
                    setData({ paciente });
                }
            } catch (err) {
                console.error("Error obteniendo historial:", err);
                navigate(`/app/pacientes/diagnosticar/${pacienteId}`);
            } finally {
                setLoading(false);
            }
        }

        fetchHistorial();
    }, [pacienteId, navigate]);

    // Si está cargando, mostrar spinner
    if (loading) {
        return <LoadingSpinner />;
    }

    // Si no hay datos (el paciente no tiene historial), el useEffect ya habrá redirigido
    // Este renderizado es solo por seguridad mientras ocurre la redirección
    if (!data) {
        return <LoadingSpinner />;
    }

    const p = data.paciente;

    // Helper to safely render potential object fields
    const renderField = (field) => {
        if (!field) return "-";
        if (typeof field === 'object') return field.nombre || field.nombreEPS || JSON.stringify(field);
        return field;
    };

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto space-y-6">

                {/* --- HEADER --- */}
                <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <button
                            onClick={() => navigate("/app/pacientes")}
                            className="p-2 rounded-lg hover:bg-slate-100 transition-colors"
                            title="Volver a pacientes"
                        >
                            <ArrowLeft className="w-6 h-6 text-slate-600" />
                        </button>
                        <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
                            <History className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Historial Clínico</h1>
                            <p className="text-slate-500 text-sm flex items-center gap-1">
                                Paciente: <span className="font-semibold text-indigo-600">{p.primer_Nombre} {p.primer_Apellido}</span>
                            </p>
                        </div>
                    </div>
                    <div className="flex gap-2">
                        <button
                            onClick={() => window.print()}
                            className="px-4 py-2 bg-white border border-slate-200 text-slate-600 rounded-lg hover:bg-slate-50 hover:text-indigo-600 text-sm font-medium transition-all flex items-center gap-2 shadow-sm"
                        >
                            <Printer className="w-4 h-4" /> Imprimir
                        </button>

                        <PDFDownloadLink
                            document={<HistorialClinicoPDF data={data} />}
                            fileName={`Historial_${p.numero_Documento}.pdf`}
                            className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 text-sm font-medium transition-all flex items-center gap-2 shadow-md hover:shadow-indigo-500/20"
                        >
                            {({ loading }) => (
                                <>
                                    <Download className="w-4 h-4" />
                                    {loading ? "Generando..." : "Descargar PDF"}
                                </>
                            )}
                        </PDFDownloadLink>
                    </div>
                </div>

                <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">

                    {/* --- COLUMNA IZQUIERDA: DATOS PACIENTE --- */}
                    <div className="lg:col-span-1 space-y-6">
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden h-full">
                            <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                                <User className="w-5 h-5 text-indigo-500" />
                                <h2 className="font-semibold text-slate-800">Datos del Paciente</h2>
                            </div>

                            <div className="p-6 space-y-5">
                                {/* Nombre */}
                                <div className="flex items-start gap-3">
                                    <div className="p-2 bg-indigo-50 text-indigo-600 rounded-lg shrink-0 mt-0.5">
                                        <User className="w-4 h-4" />
                                    </div>
                                    <div>
                                        <p className="text-xs text-slate-400 uppercase font-bold tracking-wider">Nombre Completo</p>
                                        <p className="text-sm font-medium text-slate-700">{p.primer_Nombre} {p.primer_Apellido}</p>
                                    </div>
                                </div>

                                {/* Documento */}
                                <div className="flex items-start gap-3">
                                    <div className="p-2 bg-indigo-50 text-indigo-600 rounded-lg shrink-0 mt-0.5">
                                        <CreditCard className="w-4 h-4" />
                                    </div>
                                    <div>
                                        <p className="text-xs text-slate-400 uppercase font-bold tracking-wider">Identificación</p>
                                        <p className="text-sm font-medium text-slate-700">{renderField(p.tipoDocumento)} {p.numero_Documento}</p>
                                    </div>
                                </div>

                                {/* Género */}
                                <div className="flex items-start gap-3">
                                    <div className="p-2 bg-indigo-50 text-indigo-600 rounded-lg shrink-0 mt-0.5">
                                        <Users className="w-4 h-4" />
                                    </div>
                                    <div>
                                        <p className="text-xs text-slate-400 uppercase font-bold tracking-wider">Género</p>
                                        <p className="text-sm font-medium text-slate-700">{renderField(p.genero)}</p>
                                    </div>
                                </div>

                                <div className="h-px bg-slate-100 my-2"></div>

                                {/* Teléfono */}
                                <div className="flex items-start gap-3">
                                    <div className="p-2 bg-emerald-50 text-emerald-600 rounded-lg shrink-0 mt-0.5">
                                        <Phone className="w-4 h-4" />
                                    </div>
                                    <div>
                                        <p className="text-xs text-slate-400 uppercase font-bold tracking-wider">Teléfono</p>
                                        <p className="text-sm font-medium text-slate-700">{p.telefono}</p>
                                    </div>
                                </div>

                                {/* Email */}
                                <div className="flex items-start gap-3">
                                    <div className="p-2 bg-emerald-50 text-emerald-600 rounded-lg shrink-0 mt-0.5">
                                        <Mail className="w-4 h-4" />
                                    </div>
                                    <div className="overflow-hidden">
                                        <p className="text-xs text-slate-400 uppercase font-bold tracking-wider">Email</p>
                                        <p className="text-sm font-medium text-slate-700 truncate" title={p.correoElectronico}>{p.correoElectronico}</p>
                                    </div>
                                </div>
                            </div>
                        </section>
                    </div>

                    {/* --- COLUMNA DERECHA: INFO CLÍNICA --- */}
                    <div className="lg:col-span-2 space-y-6">

                        {/* Historia Base */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                            <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                                <ScrollText className="w-5 h-5 text-indigo-500" />
                                <h2 className="font-semibold text-slate-800">Historia Base</h2>
                            </div>
                            <div className="p-6">
                                <div className="p-4 bg-slate-50 rounded-xl border border-slate-100 text-slate-700 text-sm leading-relaxed">
                                    {data.historiaBase || <span className="text-slate-400 italic">No se ha registrado historia base.</span>}
                                </div>
                            </div>
                        </section>

                        {/* Diagnóstico Actual */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                            <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                                <Activity className="w-5 h-5 text-indigo-500" />
                                <h2 className="font-semibold text-slate-800">Diagnóstico Actual</h2>
                            </div>
                            <div className="p-6">
                                <div className="p-4 bg-indigo-50/50 rounded-xl border border-indigo-100 text-indigo-900 text-sm leading-relaxed font-medium">
                                    {data.diagnosticoActual || <span className="text-indigo-400 italic font-normal">No hay diagnóstico activo.</span>}
                                </div>
                            </div>
                        </section>

                        {/* Documentos Clínicos */}
                        <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                            <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                                <FolderOpen className="w-5 h-5 text-indigo-500" />
                                <h2 className="font-semibold text-slate-800">Documentos Adjuntos</h2>
                                <span className="ml-auto bg-slate-200 text-slate-600 text-xs font-bold px-2 py-0.5 rounded-full">
                                    {data.documentosClinicos?.length || 0}
                                </span>
                            </div>

                            <div className="p-2">
                                {!data.documentosClinicos || data.documentosClinicos.length === 0 ? (
                                    <div className="flex flex-col items-center justify-center py-8 text-slate-400">
                                        <FolderOpen className="w-12 h-12 opacity-20 mb-2" />
                                        <p className="text-sm">No hay documentos registrados.</p>
                                    </div>
                                ) : (
                                    <ul className="space-y-1">
                                        {data.documentosClinicos.map(doc => (
                                            <li key={doc.id} className="flex items-center justify-between p-3 hover:bg-slate-50 rounded-lg group transition-colors border border-transparent hover:border-slate-100">
                                                <div className="flex items-center gap-3 overflow-hidden">
                                                    <div className="p-2 bg-blue-50 text-blue-600 rounded-lg group-hover:bg-white group-hover:shadow-sm transition-all">
                                                        <FileText className="w-5 h-5" />
                                                    </div>
                                                    <div className="flex flex-col min-w-0">
                                                        <span className="text-sm font-semibold text-slate-700 truncate">{doc.nombreArchivo}</span>
                                                        <span className="text-xs text-slate-500 truncate">{renderField(doc.tipoDocumentoClinico)}</span>
                                                    </div>
                                                </div>
                                                <button className="p-2 text-slate-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-full transition-all opacity-0 group-hover:opacity-100">
                                                    <Download className="w-4 h-4" />
                                                </button>
                                            </li>
                                        ))}
                                    </ul>
                                )}
                            </div>
                        </section>

                    </div>
                </div>
            </div>
        </div>
    );
}
