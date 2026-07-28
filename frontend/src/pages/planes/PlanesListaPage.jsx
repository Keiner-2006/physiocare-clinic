import React, { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { Search, Plus, Activity, Filter, Calendar, ActivitySquare } from "lucide-react";
import { apiJson } from "@/services/api";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

function PlanCard({ plan, paciente, fisioterapeuta, tipoTerapia }) {
    const progreso = plan.sesionesProgramadas > 0
        ? Math.round(((plan.sesionesAvanzadas || 0) / plan.sesionesProgramadas) * 100)
        : 0;

    const fechaInicio = plan.fechaInicio ? new Date(plan.fechaInicio).toLocaleDateString("es-ES") : "N/A";
    const fechaFin = plan.fechaFin ? new Date(plan.fechaFin).toLocaleDateString("es-ES") : "N/A";

    const pacienteStr = paciente
        ? `${paciente.primer_Nombre || paciente.primerNombre || ''} ${paciente.primer_Apellido || paciente.primerApellido || ''}`
        : `Paciente #${plan.pacienteId}`;

    const fisioterapeutaStr = fisioterapeuta
        ? `Dr. ${fisioterapeuta.primer_Nombre || fisioterapeuta.primerNombre || ''} ${fisioterapeuta.primer_Apellido || fisioterapeuta.primerApellido || ''}`
        : 'Por asignar';

    const inicialesPaciente = pacienteStr.split(" ").map(n => n[0]).join("").substring(0, 2).toUpperCase() || "PA";

    return (
        <div className="bg-white rounded-2xl border border-slate-200 shadow-sm p-6 hover:shadow-md transition-shadow">
            <div className="flex justify-between items-start mb-4">
                <div>
                    <h3 className="text-xl font-bold text-slate-800 tracking-tight">
                        {tipoTerapia ? tipoTerapia.nombreTerapia : 'Plan de Tratamiento'}
                    </h3>
                    <div className="flex items-center gap-3 mt-2">
                        <div className="w-8 h-8 rounded-full bg-emerald-600 flex items-center justify-center text-white text-xs font-bold font-sans">
                            {inicialesPaciente}
                        </div>
                        <span className="text-slate-600 font-medium">{pacienteStr}</span>
                        <span className="text-slate-300">•</span>
                        <span className="text-slate-500">{fisioterapeutaStr}</span>
                    </div>
                </div>
                <span className="px-3 py-1 bg-teal-600 text-white text-xs font-semibold rounded-full shadow-sm">
                    {plan.estadoPlanTratamientoId === 1 ? 'Pendiente' :
                        plan.estadoPlanTratamientoId === 2 ? 'Confirmada' :
                            plan.estadoPlanTratamientoId === 3 ? 'Activo' : 'Activo'}
                </span>
            </div>

            <div className="my-6 pt-4 border-t border-slate-100">
                <div className="flex justify-between items-center mb-2">
                    <span className="font-semibold text-slate-800">Progreso</span>
                    <span className="font-bold text-teal-600">{progreso}%</span>
                </div>
                <div className="w-full bg-teal-100/50 rounded-full h-2 mb-6">
                    <div className="bg-teal-600 h-2 rounded-full" style={{ width: `${progreso}%` }}></div>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <div className="flex items-center justify-between p-3 bg-slate-50 rounded-xl border border-slate-100">
                        <div className="flex items-center gap-2 text-slate-700 font-medium">
                            <ActivitySquare className="w-5 h-5 text-teal-600" />
                            Sesiones
                        </div>
                        <span className="font-bold text-slate-800">{plan.sesionesAvanzadas || 0} / {plan.sesionesProgramadas}</span>
                    </div>
                    <div className="flex items-center justify-between p-3 bg-slate-50 rounded-xl border border-slate-100">
                        <div className="flex items-center gap-2 text-slate-700 font-medium">
                            <Calendar className="w-5 h-5 text-teal-600" />
                            Duración
                        </div>
                        <span className="font-semibold text-slate-600">{fechaInicio} - {fechaFin}</span>
                    </div>
                </div>
            </div>

            <div className="mb-6">
                <p className="text-sm font-medium text-slate-700 mb-2">Terapias:</p>
                <div className="flex gap-2 flex-wrap">
                    <span className="px-3 py-1.5 bg-white border border-slate-200 text-slate-700 text-sm font-medium rounded-full shadow-sm">
                        {tipoTerapia ? tipoTerapia.nombreTerapia : 'Terapia general'}
                    </span>
                    <span className="px-3 py-1.5 bg-white border border-slate-200 text-slate-700 text-sm font-medium rounded-full shadow-sm">Ejercicios terapéuticos</span>
                </div>
            </div>

            <div className="grid grid-cols-2 gap-4 pt-4 border-t border-slate-100">
                <button className="py-2.5 bg-white border border-slate-200 text-slate-700 font-medium rounded-xl hover:bg-slate-50 transition-colors shadow-sm">
                    Ver Detalles
                </button>
                <button className="py-2.5 bg-teal-600 text-white font-medium rounded-xl hover:bg-teal-700 transition-colors shadow-sm shadow-teal-600/20">
                    Editar Plan
                </button>
            </div>
        </div>
    );
}

export default function PlanesListaPage() {
    const [planes, setPlanes] = useState([]);
    const [pacientes, setPacientes] = useState([]);
    const [fisioterapeutas, setFisioterapeutas] = useState([]);
    const [tiposTerapia, setTiposTerapia] = useState([]);
    const [loading, setLoading] = useState(true);
    const [busqueda, setBusqueda] = useState("");

    // LocalStorage key
    const LOCALSTORAGE_KEY_FISIOTERAPEUTAS = 'fisiotrack_fisioterapeutas_cache';
    const LOCALSTORAGE_KEY_PACIENTES = 'fisiotrack_pacientes_cache';

    // Función para guardar en localStorage
    const saveToLocal = (key, data) => {
        try {
            localStorage.setItem(key, JSON.stringify({ data, timestamp: new Date().getTime() }));
        } catch (e) { console.warn("Error guardando en localStorage:", e); }
    };

    // Función para obtener de localStorage
    const getFromLocal = (key, maxAgeMs = 3600000) => {
        try {
            const cached = localStorage.getItem(key);
            if (cached) {
                const { data, timestamp } = JSON.parse(cached);
                if (new Date().getTime() - timestamp < maxAgeMs) {
                    return data;
                }
            }
        } catch (e) { console.warn("Error leyendo localStorage:", e); }
        return null;
    };

    useEffect(() => {
        const fetchData = async () => {
            try {
                // Cargar datos y guardarlos en localStorage
                let fisioterapeutasData = getFromLocal(LOCALSTORAGE_KEY_FISIOTERAPEUTAS);
                let pacientesData = getFromLocal(LOCALSTORAGE_KEY_PACIENTES);
                let tiposData = getFromLocal('tiposTerapia_cache');

                // Fetch de fisioterapeutas si no hay cache
                if (!fisioterapeutasData) {
                    fisioterapeutasData = await apiJson("/api/Fisioterapeutas").catch(() => []);
                    saveToLocal(LOCALSTORAGE_KEY_FISIOTERAPEUTAS, fisioterapeutasData);
                }

                // Fetch de pacientes si no hay cache
                if (!pacientesData) {
                    pacientesData = await apiJson("/api/Pacientes").catch(() => []);
                    saveToLocal(LOCALSTORAGE_KEY_PACIENTES, pacientesData);
                }

                // Fetch de tipos de terapia si no hay cache
                if (!tiposData) {
                    tiposData = await apiJson("/api/TiposTerapia").catch(() => []);
                    saveToLocal('tiposTerapia_cache', tiposData);
                }

                // Fetch de planes
                const planesData = await apiJson("/api/PlanesTratamiento").catch(() => []);

                setPlanes(planesData || []);
                setFisioterapeutas(fisioterapeutasData || []);
                setPacientes(pacientesData || []);
                setTiposTerapia(tiposData || []);
            } catch (error) {
                console.error("Error fetching data:", error);
            } finally {
                setLoading(false);
            }
        };
        fetchData();
    }, []);

    const planesFiltrados = planes.filter(plan => {
        if (!busqueda) return true;

        const paciente = pacientes.find(p => p.id === plan.pacienteId);
        const term = busqueda.toLowerCase();

        if (paciente) {
            const nombreCompleto = `${paciente.primer_Nombre} ${paciente.primer_Apellido}`.toLowerCase();
            if (nombreCompleto.includes(term) || (paciente.numero_Documento && paciente.numero_Documento.includes(term))) {
                return true;
            }
        }
        return false;
    });

    return (
        <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
            style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
            <div className="max-w-6xl mx-auto space-y-6">

                {/* Header Section */}
                <div className="rounded-2xl p-6 shadow-lg flex flex-col md:flex-row md:items-center justify-between gap-4"
                    style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)" }}>
                    <div className="flex items-center gap-4">
                        <div className="h-14 w-14 rounded-2xl flex items-center justify-center shadow-lg"
                            style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 8px 20px rgba(13,148,136,0.3)" }}>
                            <Activity className="w-7 h-7 text-white" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">Planes de Tratamiento</h1>
                            <p className="text-sm text-slate-500 mt-0.5">Gestión y seguimiento de planes activos</p>
                        </div>
                    </div>
                    <Link to="/app/planes/crear"
                        className="inline-flex items-center justify-center gap-2 px-5 py-2.5 rounded-xl text-white font-semibold text-sm transition-all hover:-translate-y-0.5"
                        style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
                        <Plus className="w-5 h-5" />Crear Plan
                    </Link>
                </div>

                {/* Filters Section */}
                <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-4">
                    <div className="flex flex-col md:flex-row gap-4">
                        <div className="flex-1 relative group">
                            <Search className="absolute left-3.5 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400 group-focus-within:text-teal-500 transition-colors" />
                            <input type="text" placeholder="Buscar por paciente o documento..."
                                value={busqueda} onChange={e => setBusqueda(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 rounded-xl text-sm placeholder:text-slate-400 outline-none transition-all"
                                style={{ border: "1.5px solid #e2e8f0" }}
                                onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.12)"; }}
                                onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.boxShadow = "none"; }}
                            />
                        </div>
                        <button className="flex items-center gap-2 px-4 py-2.5 bg-slate-100 text-slate-700 hover:bg-slate-200 font-medium rounded-lg transition-colors">
                            <Filter className="w-4 h-4" />
                            Filtros Avanzados
                        </button>
                    </div>
                </div>

                {/* Content Section */}
                {loading ? (
                    <div className="flex justify-center py-12"><LoadingSpinner /></div>
                ) : planesFiltrados.length > 0 ? (
                    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
                        {planesFiltrados.map(plan => (
                            <PlanCard
                                key={plan.id}
                                plan={plan}
                                paciente={pacientes.find(p => p.id === plan.pacienteId)}
                                fisioterapeuta={fisioterapeutas.find(f => f.id === plan.fisioterapeutaId)}
                                tipoTerapia={tiposTerapia.find(t => t.id === plan.tiposTerapiaId)}
                            />
                        ))}
                    </div>
                ) : (
                    <div className="bg-white rounded-2xl border border-slate-200 p-12 text-center shadow-sm">
                        <Activity className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                        <h3 className="text-lg font-bold text-slate-800 mb-2">No hay planes de tratamiento</h3>
                        <p className="text-slate-500 mb-6">Aún no se han registrado planes que coincidan con la búsqueda, o la lista está vacía.</p>
                        <Link
                            to="/app/planes/crear"
                            className="inline-flex items-center justify-center gap-2 px-6 py-2.5 bg-teal-600 hover:bg-teal-700 text-white font-medium rounded-xl transition-colors shadow-sm"
                        >
                            <Plus className="w-4 h-4" />
                            Crear el primer plan
                        </Link>
                    </div>
                )}
            </div>
        </div>
    );
}
