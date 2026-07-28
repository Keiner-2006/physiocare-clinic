import React, { useState } from "react"
import { Calendar, Users, Clock, TrendingUp, ChevronRight, Plus, Phone, Activity, HeartPulse, Stethoscope, AlertCircle } from "lucide-react"
import StatCard from "@/components/ui/StatCard"

export default function DashboardPage() {

    const [citasProximas] = useState([
        { id: 1, paciente: "Juan García", hora: "10:00 AM", tipo: "Masaje Terapéutico", estado: "confirmada", terapeuta: "Dr. López" },
        { id: 2, paciente: "María Rodríguez", hora: "11:30 AM", tipo: "Fisioterapia Deportiva", estado: "confirmada", terapeuta: "Dra. Chen" },
        { id: 3, paciente: "Carlos Mendez", hora: "2:00 PM", tipo: "Rehabilitación", estado: "pendiente", terapeuta: "Dr. Martínez" },
    ])

    const estadisticas = [
        { label: "Citas Hoy", valor: "8", icono: <Calendar className="w-6 h-6" />, color: "emerald" },
        { label: "Pacientes Activos", valor: "24", icono: <Users className="w-6 h-6" />, color: "blue" },
        { label: "Promedio de Espera", valor: "5 min", icono: <Clock className="w-6 h-6" />, color: "amber" },
        { label: "Tasa de Completitud", valor: "96%", icono: <TrendingUp className="w-6 h-6" />, color: "violet" },
    ]

    const getEstadoBadge = (estado) => {
        const map = {
            confirmada: { bg: "rgba(16,185,129,0.1)", color: "#059669", border: "rgba(16,185,129,0.2)", text: "Confirmada" },
            pendiente: { bg: "rgba(245,158,11,0.1)", color: "#d97706", border: "rgba(245,158,11,0.2)", text: "Pendiente" },
            completada: { bg: "rgba(100,116,139,0.1)", color: "#475569", border: "rgba(100,116,139,0.2)", text: "Completada" },
        };
        return map[estado] || map.confirmada;
    }

    return (
        <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
            style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
            <div className="max-w-7xl mx-auto space-y-8">

                {/* ── Header ── */}
                <header className="rounded-2xl p-6 shadow-lg flex flex-col sm:flex-row sm:items-center justify-between gap-4"
                    style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)" }}>
                    <div className="flex items-center gap-4">
                        <div className="h-14 w-14 rounded-2xl flex items-center justify-center shadow-lg"
                            style={{ background: "linear-gradient(135deg, #0d9488, #6366f1)", boxShadow: "0 8px 20px rgba(13,148,136,0.3)" }}>
                            <HeartPulse className="w-7 h-7 text-white" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">Panel de Control</h1>
                            <p className="text-sm text-slate-500 mt-0.5">Centro de Fisioterapia · Bienvenido de vuelta</p>
                        </div>
                    </div>
                    <button className="inline-flex items-center justify-center gap-2 px-5 py-2.5 rounded-xl font-semibold text-sm text-white transition-all hover:-translate-y-0.5"
                        style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
                        <Plus className="w-4 h-4" />
                        Nueva Cita
                    </button>
                </header>

                {/* ── Stats ── */}
                <section className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                    {estadisticas.map((stat, idx) => (
                        <StatCard key={idx} label={stat.label} valor={stat.valor} icono={stat.icono} color={stat.color} />
                    ))}
                </section>

                {/* ── Main Grid ── */}
                <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">

                    {/* Citas de Hoy */}
                    <section className="lg:col-span-2 bg-white rounded-2xl shadow-sm border border-slate-100 overflow-hidden">
                        <div className="px-6 py-4 flex items-center justify-between"
                            style={{ borderBottom: "1px solid rgba(13,148,136,0.1)", background: "rgba(13,148,136,0.02)" }}>
                            <div className="flex items-center gap-2">
                                <Calendar className="w-4 h-4 text-teal-600" />
                                <h2 className="text-base font-bold text-slate-800">Citas de Hoy</h2>
                            </div>
                            <a href="#" className="text-xs font-semibold flex items-center gap-1 transition-colors hover:underline" style={{ color: "#0d9488" }}>
                                Ver todas <ChevronRight className="w-3.5 h-3.5" />
                            </a>
                        </div>
                        <div className="divide-y divide-slate-50">
                            {citasProximas.map(cita => {
                                const badge = getEstadoBadge(cita.estado);
                                return (
                                    <div key={cita.id}
                                        className="p-5 flex flex-col sm:flex-row items-start sm:items-center gap-4 transition-colors duration-150"
                                        onMouseEnter={e => e.currentTarget.style.background = "rgba(13,148,136,0.02)"}
                                        onMouseLeave={e => e.currentTarget.style.background = ""}>
                                        {/* Hora */}
                                        <div className="flex-shrink-0 w-20 text-center p-2 rounded-xl" style={{ background: "rgba(13,148,136,0.08)" }}>
                                            <span className="block text-lg font-extrabold" style={{ color: "#0d9488" }}>{cita.hora.split(' ')[0]}</span>
                                            <span className="text-[10px] font-bold uppercase tracking-wider text-slate-400">{cita.hora.split(' ')[1]}</span>
                                        </div>
                                        {/* Info */}
                                        <div className="flex-grow min-w-0">
                                            <h3 className="text-sm font-bold text-slate-900">{cita.paciente}</h3>
                                            <p className="text-xs text-slate-500 mt-0.5">{cita.tipo}</p>
                                            <div className="flex items-center gap-1.5 mt-1.5 text-xs text-slate-400">
                                                <Stethoscope className="w-3 h-3" /><span>{cita.terapeuta}</span>
                                            </div>
                                        </div>
                                        {/* Badge + acción */}
                                        <div className="flex items-center gap-3">
                                            <span className="inline-flex items-center px-2.5 py-1 rounded-xl text-xs font-semibold capitalize"
                                                style={{ background: badge.bg, color: badge.color, border: `1px solid ${badge.border}` }}>
                                                {badge.text}
                                            </span>
                                            <button className="p-1.5 rounded-lg text-slate-300 hover:text-teal-600 hover:bg-teal-50 transition-all">
                                                <ChevronRight className="w-4 h-4" />
                                            </button>
                                        </div>
                                    </div>
                                );
                            })}
                        </div>
                    </section>

                    {/* Right column */}
                    <aside className="space-y-5">
                        {/* Quick actions */}
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-5">
                            <h3 className="text-sm font-bold text-slate-800 mb-4 flex items-center gap-2">
                                <Activity className="w-4 h-4 text-teal-600" />Acciones Rápidas
                            </h3>
                            <div className="space-y-2">
                                {[
                                    { icon: Phone, label: "Llamar Paciente", color: "#0d9488", bg: "rgba(13,148,136,0.08)" },
                                    { icon: Users, label: "Nuevo Paciente", color: "#6366f1", bg: "rgba(99,102,241,0.08)" },
                                    { icon: Calendar, label: "Agendar Cita", color: "#f59e0b", bg: "rgba(245,158,11,0.08)" },
                                ].map(({ icon: Icon, label, color, bg }) => (
                                    <button key={label} className="flex items-center gap-3 p-3 w-full text-left rounded-xl border border-slate-100 hover:border-teal-200 transition-all group">
                                        <div className="p-2 rounded-lg flex-shrink-0 transition-all" style={{ background: bg }}>
                                            <Icon className="w-4 h-4" style={{ color }} />
                                        </div>
                                        <span className="text-sm font-medium text-slate-700 group-hover:text-teal-700 transition-colors">{label}</span>
                                        <ChevronRight className="w-3.5 h-3.5 text-slate-300 group-hover:text-teal-400 ml-auto transition-colors" />
                                    </button>
                                ))}
                            </div>
                        </div>

                        {/* Aviso */}
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-5">
                            <h3 className="text-sm font-bold text-slate-800 mb-4 flex items-center gap-2">
                                <AlertCircle className="w-4 h-4 text-amber-500" />Avisos
                            </h3>
                            <div className="rounded-xl p-4 flex items-start gap-3"
                                style={{ background: "rgba(245,158,11,0.06)", border: "1px solid rgba(245,158,11,0.2)" }}>
                                <AlertCircle className="w-4 h-4 text-amber-500 flex-shrink-0 mt-0.5" />
                                <div>
                                    <p className="text-sm font-semibold text-amber-800">Sala A requiere mantenimiento</p>
                                    <p className="text-xs text-amber-600 mt-1">Mañana, 3:00 PM</p>
                                </div>
                            </div>
                        </div>
                    </aside>
                </div>
            </div>
        </div>
    )
}
