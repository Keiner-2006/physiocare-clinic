import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { apiJson } from "@/services/api";
import { useNavigate } from 'react-router-dom';
import { useAuth } from '@/hooks/useAuth';
import {
    Users, Search, UserPlus, Upload, Stethoscope, FileText,
    Phone, Mail, Clock, CheckCircle2, HeartPulse, Activity
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import EmptyState from "@/components/ui/EmptyState";
import { IndicadorDiagnosticoLegacy as IndicadorDiagnostico } from "@/components/diagnostico/IndicadorDiagnostico";

export default function PacientesListPage() {
    const [pacientes, setPacientes] = useState([]);
    const [pacientesMostrados, setPacientesMostrados] = useState([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [documentoModal, setDocumentoModal] = useState(null);
    const [loading, setLoading] = useState(true);
    const [filtroActivo, setFiltroActivo] = useState('todos');
    const [filtroDiagnostico, setFiltroDiagnostico] = useState('todos');

    const navigate = useNavigate();
    const { isRecepcionista } = useAuth();

    const ConsumirApiPacientes = async () => {
        setLoading(true);
        try {
            const json = await apiJson('/api/Pacientes');
            setPacientes(json);
            setPacientesMostrados(json);
        } catch (e) {
            console.error('Error cargando pacientes', e);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => { ConsumirApiPacientes(); }, []);

    useEffect(() => {
        let filtrados = pacientes;
        if (filtroDiagnostico !== 'todos') {
            filtrados = filtrados.filter(p => {
                const diag = p.estaDiagnosticado || p.fechaDiagnostico;
                return filtroDiagnostico === 'diagnosticados' ? diag : !diag;
            });
        }
        if (searchTerm.trim() !== '') {
            const term = searchTerm.toLowerCase();
            filtrados = filtrados.filter(p =>
                p.primer_Nombre?.toLowerCase().includes(term) ||
                p.segundo_Nombre?.toLowerCase().includes(term) ||
                p.primer_Apellido?.toLowerCase().includes(term) ||
                p.numero_Documento?.toLowerCase().includes(term)
            );
        }
        setPacientesMostrados(filtrados);
    }, [searchTerm, pacientes, filtroDiagnostico]);

    const contarDiagnosticados = () => pacientes.filter(p => p.estaDiagnosticado || p.fechaDiagnostico).length;
    const contarPendientes = () => pacientes.filter(p => !p.estaDiagnosticado && !p.fechaDiagnostico).length;

    const FilterBtn = ({ active, onClick, children, activeClass = "bg-teal-600 text-white border-teal-600" }) => (
        <button onClick={onClick}
            className={`px-4 py-2 text-sm font-medium rounded-xl border transition-all duration-200 ${active ? activeClass : 'bg-white border-slate-200 text-slate-600 hover:border-teal-300 hover:text-teal-700'}`}>
            {children}
        </button>
    );

    return (
        <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in" style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
            <div className="max-w-7xl mx-auto space-y-6">

                {/* ── Header ── */}
                <div className="rounded-2xl p-6 shadow-lg"
                    style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)", backdropFilter: "blur(12px)" }}>
                    <div className="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-6">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl shadow-lg"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 8px 20px rgba(13,148,136,0.3)" }}>
                                <Users className="h-7 w-7 text-white" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">Gestión de Pacientes</h1>
                                <p className="text-sm text-slate-500 mt-0.5">
                                    <span className="font-semibold text-teal-700">{pacientes.length}</span> pacientes registrados
                                </p>
                            </div>
                        </div>

                        <div className="flex flex-col sm:flex-row items-center gap-3 w-full lg:w-auto flex-1 justify-end">
                            <div className="relative w-full sm:max-w-sm group">
                                <Search className="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400 group-focus-within:text-teal-500 transition-colors" />
                                <input type="text" placeholder="Buscar por nombre o documento..."
                                    value={searchTerm} onChange={e => setSearchTerm(e.target.value)}
                                    className="w-full rounded-xl border py-2.5 pl-10 pr-4 text-sm placeholder:text-slate-400 outline-none transition-all shadow-sm"
                                    style={{ borderColor: "#e2e8f0", background: "rgba(255,255,255,0.9)" }}
                                    onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.12)"; }}
                                    onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.boxShadow = "none"; }}
                                />
                            </div>

                            <Link to="/app/pacientes/nuevo"
                                className="w-full sm:w-auto flex items-center justify-center gap-2 px-5 py-2.5 rounded-xl text-white text-sm font-semibold transition-all duration-300 hover:-translate-y-0.5"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
                                <UserPlus className="h-4 w-4" />
                                Nuevo Paciente
                            </Link>
                        </div>
                    </div>
                </div>

                {/* ── Stats mini ── */}
                <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
                    {[
                        { label: "Total", value: pacientes.length, icon: Users, color: "#0d9488", bg: "rgba(13,148,136,0.08)" },
                        { label: "Diagnosticados", value: contarDiagnosticados(), icon: CheckCircle2, color: "#10b981", bg: "rgba(16,185,129,0.08)" },
                        { label: "Pendientes", value: contarPendientes(), icon: Clock, color: "#f59e0b", bg: "rgba(245,158,11,0.08)" },
                        { label: "Mostrando", value: pacientesMostrados.length, icon: Activity, color: "#6366f1", bg: "rgba(99,102,241,0.08)" },
                    ].map(({ label, value, icon: Icon, color, bg }) => (
                        <div key={label} className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100 flex items-center gap-3">
                            <div className="h-10 w-10 rounded-xl flex items-center justify-center flex-shrink-0" style={{ background: bg }}>
                                <Icon className="h-5 w-5" style={{ color }} />
                            </div>
                            <div>
                                <p className="text-2xl font-extrabold text-slate-800">{value}</p>
                                <p className="text-xs text-slate-500 font-medium">{label}</p>
                            </div>
                        </div>
                    ))}
                </div>

                {/* ── Filters ── */}
                <div className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100">
                    <div className="flex flex-wrap items-center gap-3">
                        <span className="text-xs font-bold uppercase tracking-wider text-slate-400 mr-1">Diagnóstico:</span>
                        <FilterBtn active={filtroDiagnostico === 'todos'} onClick={() => setFiltroDiagnostico('todos')}>Todos ({pacientes.length})</FilterBtn>
                        <FilterBtn active={filtroDiagnostico === 'diagnosticados'} onClick={() => setFiltroDiagnostico('diagnosticados')} activeClass="bg-emerald-600 text-white border-emerald-600">
                            <CheckCircle2 className="w-3.5 h-3.5 inline mr-1.5" />Diagnosticados ({contarDiagnosticados()})
                        </FilterBtn>
                        <FilterBtn active={filtroDiagnostico === 'pendientes'} onClick={() => setFiltroDiagnostico('pendientes')} activeClass="bg-amber-500 text-white border-amber-500">
                            <Clock className="w-3.5 h-3.5 inline mr-1.5" />Pendientes ({contarPendientes()})
                        </FilterBtn>
                    </div>
                </div>

                {/* ── Table ── */}
                {loading ? (
                    <div className="bg-white rounded-2xl p-12 shadow-sm border border-slate-100"><LoadingSpinner /></div>
                ) : (
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-100 overflow-hidden">
                        {pacientesMostrados.length === 0 ? (
                            <div className="p-12"><EmptyState title="No se encontraron pacientes"
                                message={searchTerm ? "Intenta con otros términos de búsqueda." : "No hay pacientes registrados aún."} /></div>
                        ) : (
                            <div className="overflow-x-auto">
                                <table className="w-full">
                                    <thead>
                                        <tr style={{ background: "linear-gradient(90deg, rgba(13,148,136,0.06) 0%, rgba(99,102,241,0.04) 100%)", borderBottom: "1px solid rgba(13,148,136,0.12)" }}>
                                            {["#", "Paciente", "Documento", "Contacto", "Diagnóstico", "Acciones"].map(h => (
                                                <th key={h} className={`px-6 py-4 text-xs font-bold text-slate-500 uppercase tracking-wider ${h === "Acciones" ? "text-right" : "text-left"}`}>{h}</th>
                                            ))}
                                        </tr>
                                    </thead>
                                    <tbody className="divide-y divide-slate-50">
                                        {pacientesMostrados.map((paciente, index) => (
                                            <tr key={paciente.id || index}
                                                className="group transition-colors duration-150"
                                                style={{ ':hover': {} }}
                                                onMouseEnter={e => e.currentTarget.style.background = "rgba(13,148,136,0.03)"}
                                                onMouseLeave={e => e.currentTarget.style.background = ""}>
                                                <td className="px-6 py-4 text-sm font-mono text-slate-400">{paciente.id}</td>
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center gap-3">
                                                        <div className="h-10 w-10 rounded-xl flex items-center justify-center text-white font-bold text-sm shadow-md flex-shrink-0"
                                                            style={{ background: "linear-gradient(135deg, #0d9488, #6366f1)" }}>
                                                            {paciente.primer_Nombre?.charAt(0)}{paciente.primer_Apellido?.charAt(0)}
                                                        </div>
                                                        <div>
                                                            <p className="text-sm font-semibold text-slate-800">
                                                                {paciente.primer_Nombre} {paciente.primer_Apellido}
                                                            </p>
                                                            <p className="text-xs text-slate-400">
                                                                {paciente.segundo_Nombre} {paciente.segundo_Apellido}
                                                            </p>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center gap-2 text-sm font-mono text-slate-600 bg-slate-50 px-2.5 py-1.5 rounded-lg w-fit border border-slate-100">
                                                        <FileText className="h-3.5 w-3.5 text-slate-400" />
                                                        {paciente.numero_Documento}
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <div className="space-y-1">
                                                        {paciente.telefono && (
                                                            <div className="flex items-center gap-2 text-sm text-slate-600">
                                                                <Phone className="h-3.5 w-3.5 text-slate-400" />{paciente.telefono}
                                                            </div>
                                                        )}
                                                        {paciente.correoElectronico && (
                                                            <div className="flex items-center gap-2 text-sm text-slate-500">
                                                                <Mail className="h-3.5 w-3.5 text-slate-400" />
                                                                <span className="truncate max-w-[160px]">{paciente.correoElectronico}</span>
                                                            </div>
                                                        )}
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <IndicadorDiagnostico
                                                        estaDiagnosticado={paciente.estaDiagnosticado || !!paciente.fechaDiagnostico}
                                                        fechaDiagnostico={paciente.fechaDiagnostico}
                                                        tamaño="sm"
                                                    />
                                                </td>
                                                <td className="px-6 py-4 text-right">
                                                    <div className="flex items-center justify-end gap-1.5">
                                                        <Link to={`/app/uploadfile?pacienteId=${paciente.id}`}
                                                            className="p-2 rounded-lg text-slate-400 hover:text-teal-600 hover:bg-teal-50 transition-all" title="Subir archivo">
                                                            <Upload className="h-4 w-4" />
                                                        </Link>
                                                        {!isRecepcionista && (
                                                            <button onClick={() => navigate(`/app/pacientes/diagnosticar/${paciente.id}`)}
                                                                className="p-2 rounded-lg text-slate-400 hover:text-emerald-600 hover:bg-emerald-50 transition-all" title="Diagnosticar">
                                                                <Stethoscope className="h-4 w-4" />
                                                            </button>
                                                        )}
                                                        <button className="p-2 rounded-lg text-slate-400 hover:text-amber-600 hover:bg-amber-50 transition-all" title="Ver Documento"
                                                            onClick={() => setDocumentoModal(`/api/Documentos/Paciente/${paciente.id}/Documento/7`)}>
                                                            <FileText className="h-4 w-4" />
                                                        </button>
                                                        <button onClick={() => navigate(`/app/pacientes/historial/${paciente.id}`)}
                                                            className="px-3 py-1.5 rounded-xl text-white text-xs font-semibold transition-all hover:-translate-y-0.5"
                                                            style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 4px 10px rgba(13,148,136,0.3)" }}>
                                                            Historial
                                                        </button>
                                                    </div>
                                                </td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>

                                {/* Pagination footer */}
                                <div className="px-6 py-4 flex items-center justify-between" style={{ borderTop: "1px solid rgba(13,148,136,0.08)", background: "rgba(13,148,136,0.02)" }}>
                                    <p className="text-sm text-slate-500">
                                        Mostrando <span className="font-semibold text-slate-800">{pacientesMostrados.length}</span> de <span className="font-semibold text-slate-800">{pacientes.length}</span> pacientes
                                    </p>
                                    <div className="flex gap-2">
                                        <button className="px-3 py-1.5 text-xs font-medium rounded-lg border border-slate-200 bg-white text-slate-600 disabled:opacity-40">Anterior</button>
                                        <button className="px-3 py-1.5 text-xs font-medium rounded-lg border border-slate-200 bg-white text-slate-600 hover:bg-slate-50">Siguiente</button>
                                    </div>
                                </div>
                            </div>
                        )}
                    </div>
                )}
            </div>

            {/* PDF Modal */}
            {documentoModal && (
                <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 backdrop-blur-sm animate-fade-in">
                    <div className="relative w-full max-w-5xl h-[90vh] bg-white rounded-2xl shadow-2xl overflow-hidden m-4">
                        <div className="flex items-center justify-between p-4 border-b border-slate-100" style={{ background: "rgba(13,148,136,0.05)" }}>
                            <h2 className="text-lg font-semibold text-slate-800">Documento del Paciente</h2>
                            <button onClick={() => setDocumentoModal(null)}
                                className="px-4 py-2 rounded-xl text-white text-sm font-medium transition-colors"
                                style={{ background: "linear-gradient(135deg, #ef4444, #dc2626)" }}>
                                Cerrar
                            </button>
                        </div>
                        <iframe src={documentoModal} className="w-full h-[calc(100%-60px)]" title="Documento del paciente" />
                    </div>
                </div>
            )}
        </div>
    );
}
