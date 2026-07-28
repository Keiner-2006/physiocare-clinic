import React, { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { fisioterapeutasService } from "@/services/fisioterapeutasService";
import { Search, UserPlus, Eye, Edit3, Phone, Mail, FileText, Activity, Stethoscope } from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

const FisioterapeutasListPage = () => {
    const [busqueda, setBusqueda] = useState("");
    const [fisioterapeutas, setFisioterapeutas] = useState([]);
    const [fisioterapeutasMostrados, setFisioterapeutasMostrados] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        (async () => {
            try {
                const json = await fisioterapeutasService.getAll();
                setFisioterapeutas(json);
                setFisioterapeutasMostrados(json);
            } catch (e) {
                console.error('Error cargando fisioterapeutas', e);
            } finally {
                setLoading(false);
            }
        })();
    }, []);

    useEffect(() => {
        const term = busqueda.trim().toLowerCase();
        if (!term) { setFisioterapeutasMostrados(fisioterapeutas); return; }
        setFisioterapeutasMostrados(
            fisioterapeutas.filter(f =>
                f.numero_Documento?.toString().includes(term) ||
                f.primer_Nombre?.toLowerCase().includes(term) ||
                f.primer_Apellido?.toLowerCase().includes(term)
            )
        );
    }, [busqueda, fisioterapeutas]);

    return (
        <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
            style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
            <div className="max-w-7xl mx-auto space-y-6">

                {/* ── Header ── */}
                <div className="rounded-2xl p-6 shadow-lg"
                    style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)" }}>
                    <div className="flex flex-col md:flex-row items-center justify-between gap-6">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl shadow-lg"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 8px 20px rgba(13,148,136,0.3)" }}>
                                <Stethoscope className="h-7 w-7 text-white" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">Fisioterapeutas</h1>
                                <p className="text-sm text-slate-500 mt-0.5">
                                    <span className="font-semibold text-teal-700">{fisioterapeutas.length}</span> profesionales registrados
                                </p>
                            </div>
                        </div>

                        <div className="flex flex-col sm:flex-row items-center gap-3 w-full md:w-auto flex-1 justify-end">
                            <div className="relative w-full sm:max-w-sm group">
                                <Search className="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400 group-focus-within:text-teal-500 transition-colors" />
                                <input type="text" placeholder="Buscar por nombre o documento..."
                                    value={busqueda} onChange={e => setBusqueda(e.target.value)}
                                    className="w-full rounded-xl py-2.5 pl-10 pr-4 text-sm placeholder:text-slate-400 outline-none transition-all shadow-sm"
                                    style={{ border: "1.5px solid #e2e8f0", background: "rgba(255,255,255,0.9)" }}
                                    onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.12)"; }}
                                    onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.boxShadow = "none"; }}
                                />
                            </div>
                            <Link to="/app/fisioterapeutas/nuevo"
                                className="w-full sm:w-auto flex items-center justify-center gap-2 px-5 py-2.5 rounded-xl text-white text-sm font-semibold transition-all hover:-translate-y-0.5"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
                                <UserPlus className="h-4 w-4" />Nuevo Fisioterapeuta
                            </Link>
                        </div>
                    </div>
                </div>

                {/* ── Table ── */}
                <div className="bg-white rounded-2xl shadow-sm border border-slate-100 overflow-hidden">
                    {loading ? (
                        <div className="p-12"><LoadingSpinner /></div>
                    ) : (
                        <div className="overflow-x-auto">
                            <table className="w-full">
                                <thead>
                                    <tr style={{ background: "linear-gradient(90deg, rgba(13,148,136,0.06) 0%, rgba(99,102,241,0.04) 100%)", borderBottom: "1px solid rgba(13,148,136,0.12)" }}>
                                        {["Profesional", "Documento", "Contacto", "Especialidad", "Áreas", "Acciones"].map(h => (
                                            <th key={h} className={`px-6 py-4 text-xs font-bold text-slate-500 uppercase tracking-wider ${h === "Acciones" ? "text-right" : "text-left"}`}>{h}</th>
                                        ))}
                                    </tr>
                                </thead>
                                <tbody className="divide-y divide-slate-50">
                                    {fisioterapeutasMostrados.length === 0 ? (
                                        <tr>
                                            <td colSpan="6" className="px-6 py-16 text-center">
                                                <div className="flex flex-col items-center gap-3">
                                                    <Stethoscope className="h-12 w-12 text-slate-200" />
                                                    <p className="text-slate-500 font-medium">No se encontraron fisioterapeutas</p>
                                                </div>
                                            </td>
                                        </tr>
                                    ) : (
                                        fisioterapeutasMostrados.map(t => (
                                            <tr key={t.id}
                                                className="transition-colors duration-150"
                                                onMouseEnter={e => e.currentTarget.style.background = "rgba(13,148,136,0.03)"}
                                                onMouseLeave={e => e.currentTarget.style.background = ""}>
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center gap-3">
                                                        <div className="relative">
                                                            <img
                                                                src={t.imagen || `https://ui-avatars.com/api/?name=${t.primer_Nombre}+${t.primer_Apellido}&background=ccfbf1&color=0f766e&bold=true`}
                                                                alt={t.primer_Nombre}
                                                                className="h-10 w-10 rounded-xl object-cover shadow-sm"
                                                            />
                                                            <span className="absolute -bottom-0.5 -right-0.5 h-3 w-3 rounded-full bg-emerald-400 border-2 border-white" />
                                                        </div>
                                                        <div>
                                                            <p className="text-sm font-semibold text-slate-800">{t.primer_Nombre} {t.primer_Apellido}</p>
                                                            <p className="text-xs text-slate-400">ID: {t.id}</p>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center gap-2 text-sm font-mono text-slate-600 bg-slate-50 px-2.5 py-1.5 rounded-lg w-fit border border-slate-100">
                                                        <FileText className="h-3.5 w-3.5 text-slate-400" />{t.numero_Documento}
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <div className="space-y-1">
                                                        <div className="flex items-center gap-2 text-sm text-slate-600"><Phone className="h-3.5 w-3.5 text-slate-400" />{t.telefono}</div>
                                                        <div className="flex items-center gap-2 text-sm text-slate-500"><Mail className="h-3.5 w-3.5 text-slate-400" />
                                                            <span className="truncate max-w-[150px]">{t.correoElectronico}</span>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <span className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl text-xs font-semibold"
                                                        style={{ background: "rgba(13,148,136,0.1)", color: "#0f766e", border: "1px solid rgba(13,148,136,0.2)" }}>
                                                        <Activity className="h-3 w-3" />{t.NombreEspecialidad || "General"}
                                                    </span>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <div className="flex flex-wrap gap-1.5 max-w-[180px]">
                                                        {t.especialidades?.slice(0, 2).map((esp, i) => (
                                                            <span key={i} className="inline-flex px-2 py-0.5 rounded-lg text-[10px] font-medium bg-slate-100 text-slate-600 border border-slate-200">{esp.nombreEspecialidad || esp}</span>
                                                        ))}
                                                        {t.especialidades?.length > 2 && (
                                                            <span className="inline-flex px-1.5 py-0.5 rounded-lg text-[10px] font-medium bg-slate-100 text-slate-500">+{t.especialidades.length - 2}</span>
                                                        )}
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4 text-right">
                                                    <div className="flex items-center justify-end gap-1.5">
                                                        <button className="p-2 rounded-lg text-slate-400 hover:text-teal-600 hover:bg-teal-50 transition-all" title="Ver Detalles"><Eye className="h-4 w-4" /></button>
                                                        <Link to={`/app/fisioterapeutas/${t.id}/editar`}>
                                                            <button className="p-2 rounded-lg text-slate-400 hover:text-amber-600 hover:bg-amber-50 transition-all" title="Editar"><Edit3 className="h-4 w-4" /></button>
                                                        </Link>
                                                    </div>
                                                </td>
                                            </tr>
                                        ))
                                    )}
                                </tbody>
                            </table>
                            <div className="px-6 py-4 flex items-center justify-between" style={{ borderTop: "1px solid rgba(13,148,136,0.08)", background: "rgba(13,148,136,0.02)" }}>
                                <p className="text-sm text-slate-500">Mostrando <span className="font-semibold text-slate-800">{fisioterapeutasMostrados.length}</span> resultados</p>
                                <div className="flex gap-2">
                                    <button className="px-3 py-1.5 text-xs font-medium rounded-lg border border-slate-200 bg-white text-slate-600 disabled:opacity-40">Anterior</button>
                                    <button className="px-3 py-1.5 text-xs font-medium rounded-lg border border-slate-200 bg-white text-slate-600 hover:bg-slate-50">Siguiente</button>
                                </div>
                            </div>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
};

export default FisioterapeutasListPage;
