import { useState, useEffect } from "react";
import { Link, useNavigate } from "react-router-dom";
import { recepcionistasService } from "@/services/recepcionistasService";
import {
    Search, UserPlus, Mail, Phone, Edit2,
    Shield, CheckCircle, XCircle
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import EmptyState from "@/components/ui/EmptyState";

export default function RecepcionistasListPage() {
    const [recepcionistas, setRecepcionistas] = useState([]);
    const [recepcionistasMostrados, setRecepcionistasMostrados] = useState([]);
    const [searchTerm, setSearchTerm] = useState("");
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [filtroActivo, setFiltroActivo] = useState("todos");

    const navigate = useNavigate();

    useEffect(() => {
        (async () => {
            setLoading(true);
            try {
                const json = await recepcionistasService.getAll();
                setRecepcionistas(json);
                setRecepcionistasMostrados(json);
            } catch (e) {
                setError(e.message || "Error al cargar recepcionistas");
            } finally {
                setLoading(false);
            }
        })();
    }, []);

    useEffect(() => {
        let filtrados = recepcionistas;
        if (filtroActivo === "activos") filtrados = filtrados.filter(r => r.estado === "Activo" || !r.estado);
        else if (filtroActivo === "inactivos") filtrados = filtrados.filter(r => r.estado === "Inactivo" || r.estado === false);
        if (searchTerm.trim()) {
            const term = searchTerm.toLowerCase();
            filtrados = filtrados.filter(r =>
                r.primer_Nombre?.toLowerCase().includes(term) ||
                r.primer_Apellido?.toLowerCase().includes(term) ||
                r.numero_Documento?.toLowerCase().includes(term) ||
                r.correoElectronico?.toLowerCase().includes(term)
            );
        }
        setRecepcionistasMostrados(filtrados);
    }, [searchTerm, recepcionistas, filtroActivo]);

    const contarActivos = () => recepcionistas.filter(r => r.estado === "Activo" || !r.estado).length;
    const contarInactivos = () => recepcionistas.filter(r => r.estado === "Inactivo" || r.estado === false).length;

    const FilterBtn = ({ val, activeClass, children }) => (
        <button onClick={() => setFiltroActivo(val)}
            className="px-4 py-1.5 text-sm font-medium rounded-xl border transition-all duration-200"
            style={filtroActivo === val
                ? { background: activeClass.bg, color: activeClass.color, border: `1px solid ${activeClass.border}` }
                : { background: "#fff", color: "#64748b", border: "1px solid #e2e8f0" }}>
            {children}
        </button>
    );

    return (
        <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
            style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
            <div className="max-w-7xl mx-auto space-y-6">

                {/* ── Header ── */}
                <div className="rounded-2xl p-6 shadow-lg"
                    style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)" }}>
                    <div className="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-6">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl shadow-lg"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 8px 20px rgba(13,148,136,0.3)" }}>
                                <Shield className="h-7 w-7 text-white" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">Recepcionistas</h1>
                                <p className="text-sm text-slate-500 mt-0.5">
                                    <span className="font-semibold text-teal-700">{recepcionistas.length}</span> registrados
                                </p>
                            </div>
                        </div>
                        <div className="flex flex-col sm:flex-row items-center gap-3 w-full lg:w-auto flex-1 justify-end">
                            <div className="relative w-full sm:max-w-sm group">
                                <Search className="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400 group-focus-within:text-teal-500 transition-colors" />
                                <input type="text" placeholder="Buscar por nombre o documento..."
                                    value={searchTerm} onChange={e => setSearchTerm(e.target.value)}
                                    className="w-full rounded-xl py-2.5 pl-10 pr-4 text-sm placeholder:text-slate-400 outline-none transition-all shadow-sm"
                                    style={{ border: "1.5px solid #e2e8f0", background: "rgba(255,255,255,0.9)" }}
                                    onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.12)"; }}
                                    onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.boxShadow = "none"; }}
                                />
                            </div>
                            <Link to="/app/recepcionistas/nuevo"
                                className="w-full sm:w-auto flex items-center justify-center gap-2 px-5 py-2.5 rounded-xl text-white text-sm font-semibold transition-all hover:-translate-y-0.5"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
                                <UserPlus className="h-4 w-4" />Nuevo Recepcionista
                            </Link>
                        </div>
                    </div>
                </div>

                {/* ── Filters ── */}
                <div className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100">
                    <div className="flex flex-wrap items-center gap-2">
                        <span className="text-xs font-bold uppercase tracking-wider text-slate-400 mr-1">Filtrar:</span>
                        <FilterBtn val="todos" activeClass={{ bg: "rgba(13,148,136,0.1)", color: "#0f766e", border: "rgba(13,148,136,0.25)" }}>
                            Todos ({recepcionistas.length})
                        </FilterBtn>
                        <FilterBtn val="activos" activeClass={{ bg: "rgba(16,185,129,0.1)", color: "#059669", border: "rgba(16,185,129,0.25)" }}>
                            Activos ({contarActivos()})
                        </FilterBtn>
                        <FilterBtn val="inactivos" activeClass={{ bg: "rgba(239,68,68,0.1)", color: "#dc2626", border: "rgba(239,68,68,0.25)" }}>
                            Inactivos ({contarInactivos()})
                        </FilterBtn>
                    </div>
                </div>

                {/* ── Content ── */}
                {loading ? (
                    <div className="bg-white rounded-2xl p-12 shadow-sm border border-slate-100"><LoadingSpinner /></div>
                ) : error ? (
                    <div className="bg-white rounded-2xl p-12 shadow-sm border border-slate-100"><EmptyState title="Error al cargar" message={error} /></div>
                ) : (
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-100 overflow-hidden">
                        {recepcionistasMostrados.length === 0 ? (
                            <div className="p-12"><EmptyState title="No se encontraron recepcionistas"
                                message={searchTerm ? "Intenta con otros términos." : "No hay recepcionistas registrados aún."} /></div>
                        ) : (
                            <div className="overflow-x-auto">
                                <table className="w-full">
                                    <thead>
                                        <tr style={{ background: "linear-gradient(90deg, rgba(13,148,136,0.06) 0%, rgba(99,102,241,0.04) 100%)", borderBottom: "1px solid rgba(13,148,136,0.12)" }}>
                                            {["#", "Recepcionista", "Documento", "Contacto", "Estado", "Acciones"].map(h => (
                                                <th key={h} className={`px-6 py-4 text-xs font-bold text-slate-500 uppercase tracking-wider ${h === "Acciones" ? "text-right" : "text-left"}`}>{h}</th>
                                            ))}
                                        </tr>
                                    </thead>
                                    <tbody className="divide-y divide-slate-50">
                                        {recepcionistasMostrados.map((r, idx) => {
                                            const isActivo = r.estado === "Activo" || !r.estado;
                                            return (
                                                <tr key={r.id || idx}
                                                    className="transition-colors duration-150"
                                                    onMouseEnter={e => e.currentTarget.style.background = "rgba(13,148,136,0.03)"}
                                                    onMouseLeave={e => e.currentTarget.style.background = ""}>
                                                    <td className="px-6 py-4 text-sm font-mono text-slate-400">{r.id}</td>
                                                    <td className="px-6 py-4">
                                                        <div className="flex items-center gap-3">
                                                            <div className="h-10 w-10 rounded-xl flex items-center justify-center text-white font-bold text-sm shadow-md flex-shrink-0"
                                                                style={{ background: "linear-gradient(135deg, #0d9488, #6366f1)" }}>
                                                                {r.primer_Nombre?.charAt(0)}{r.primer_Apellido?.charAt(0)}
                                                            </div>
                                                            <div>
                                                                <p className="text-sm font-semibold text-slate-800">{r.primer_Nombre} {r.primer_Apellido}</p>
                                                                <p className="text-xs text-slate-400">{r.segundo_Nombre} {r.segundo_Apellido}</p>
                                                            </div>
                                                        </div>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <div className="flex items-center gap-2 text-sm font-mono text-slate-600 bg-slate-50 px-2.5 py-1.5 rounded-lg w-fit border border-slate-100">
                                                            <span className="text-[10px] font-bold text-slate-400">{r.tipoDocumento || "DOC"}</span>
                                                            {r.numero_Documento}
                                                        </div>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <div className="space-y-1">
                                                            {r.telefono && <div className="flex items-center gap-2 text-sm text-slate-600"><Phone className="h-3.5 w-3.5 text-slate-400" />{r.telefono}</div>}
                                                            {r.correoElectronico && <div className="flex items-center gap-2 text-sm text-slate-500"><Mail className="h-3.5 w-3.5 text-slate-400" /><span className="truncate max-w-[180px]">{r.correoElectronico}</span></div>}
                                                        </div>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-xl text-xs font-semibold"
                                                            style={isActivo
                                                                ? { background: "rgba(16,185,129,0.1)", color: "#059669", border: "1px solid rgba(16,185,129,0.2)" }
                                                                : { background: "rgba(239,68,68,0.1)", color: "#dc2626", border: "1px solid rgba(239,68,68,0.2)" }}>
                                                            {isActivo ? <CheckCircle className="w-3 h-3" /> : <XCircle className="w-3 h-3" />}
                                                            {isActivo ? "Activo" : "Inactivo"}
                                                        </span>
                                                    </td>
                                                    <td className="px-6 py-4 text-right">
                                                        <button onClick={() => navigate(`/app/recepcionistas/editar/${r.id}`)}
                                                            className="p-2 rounded-lg text-slate-400 hover:text-teal-600 hover:bg-teal-50 transition-all" title="Editar">
                                                            <Edit2 className="h-4 w-4" />
                                                        </button>
                                                    </td>
                                                </tr>
                                            );
                                        })}
                                    </tbody>
                                </table>
                                <div className="px-6 py-4 flex items-center justify-between" style={{ borderTop: "1px solid rgba(13,148,136,0.08)", background: "rgba(13,148,136,0.02)" }}>
                                    <p className="text-sm text-slate-500">Mostrando <span className="font-semibold text-slate-800">{recepcionistasMostrados.length}</span> de <span className="font-semibold text-slate-800">{recepcionistas.length}</span></p>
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
        </div>
    );
}
