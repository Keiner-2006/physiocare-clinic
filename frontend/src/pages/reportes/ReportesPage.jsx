import React, { useState } from "react";
import { BarChart3, TrendingUp, Users, Calendar, Download, FileText, Filter, RefreshCw, PieChart, Activity } from "lucide-react";

export default function ReportesPage() {
    const [reporteSeleccionado, setReporteSeleccionado] = useState("citas");
    const [mesSeleccionado, setMesSeleccionado] = useState(new Date().getMonth() + 1);
    const [anioSeleccionado, setAnioSeleccionado] = useState(new Date().getFullYear());
    const [tipoReporte, setTipoReporte] = useState("mensual");
    const [generando, setGenerando] = useState(false);

    // Mock data - no API changes needed
    const reportes = [
        { id: "citas", titulo: "Citas Médicas", descripcion: "Reporte de citas atendidas, canceladas y programadas", icono: Calendar },
        { id: "pacientes", titulo: "Pacientes Nuevos", descripcion: "Evolución de pacientes nuevos por período", icono: Users },
        { id: "terapias", titulo: "Terapias por Tipo", descripcion: "Distribución de terapias por especialidad", icono: Activity },
        { id: "fisioterapeutas", titulo: "Desempeño Fisioterapeutas", descripcion: "Citas atendidas por cada profesional", icono: TrendingUp },
    ];

    const estadisticasMockas = {
        citas: [
            { mes: "Ene", valor: 145 },
            { mes: "Feb", valor: 132 },
            { mes: "Mar", valor: 158 },
            { mes: "Abr", valor: 167 },
            { mes: "May", valor: 154 },
            { mes: "Jun", valor: 172 },
        ],
        pacientes: [
            { mes: "Ene", valor: 23 },
            { mes: "Feb", valor: 18 },
            { mes: "Mar", valor: 31 },
            { mes: "Abr", valor: 27 },
            { mes: "May", valor: 35 },
            { mes: "Jun", valor: 29 },
        ],
    };

    const maxValue = Math.max(...(estadisticasMockas[reporteSeleccionado] || []).map(d => d.valor));

    const handleGenerarReporte = () => {
        setGenerando(true);
        setTimeout(() => setGenerando(false), 1500);
    };

    const handleDescargar = (formato) => {
        console.log(`Descargando reporte en formato ${formato}`);
    };

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-6xl mx-auto">
                <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 mb-8">
                    <div className="flex items-center gap-3">
                        <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
                            <BarChart3 className="w-8 h-8" />
                        </div>
                        <div>
                            <h2 className="text-2xl font-bold text-slate-800 tracking-tight">Reportes</h2>
                            <p className="text-slate-500 text-sm">Visualiza y exporta métricas clave del sistema</p>
                        </div>
                    </div>

                    <div className="flex items-center gap-3">
                        <button
                            onClick={handleGenerarReporte}
                            disabled={generando}
                            className="flex items-center gap-2 px-4 py-2.5 bg-slate-800 text-white rounded-xl text-sm font-medium hover:bg-slate-900 transition-all shadow-lg shadow-slate-800/20 disabled:opacity-50 disabled:cursor-not-allowed"
                        >
                            <RefreshCw className={`w-4 h-4 ${generando ? 'animate-spin' : ''}`} />
                            {generando ? 'Actualizando...' : 'Actualizar Datos'}
                        </button>
                    </div>
                </div>

                <div className="grid grid-cols-1 lg:grid-cols-4 gap-6 mb-8">
                    {reportes.map((reporte) => {
                        const Icono = reporte.icono;
                        const isSelected = reporteSeleccionado === reporte.id;
                        return (
                            <button
                                key={reporte.id}
                                onClick={() => setReporteSeleccionado(reporte.id)}
                                className={`p-5 rounded-2xl text-left transition-all duration-200 ${isSelected
                                        ? 'bg-indigo-600 text-white shadow-xl shadow-indigo-500/25 scale-[1.02]'
                                        : 'bg-white text-slate-600 border border-slate-200 hover:border-indigo-300 hover:shadow-lg'
                                    }`}
                            >
                                <div className={`p-2 rounded-xl mb-3 inline-flex ${isSelected ? 'bg-white/20' : 'bg-indigo-50 text-indigo-600'}`}>
                                    <Icono className="w-5 h-5" />
                                </div>
                                <h3 className={`font-semibold text-sm mb-1 ${isSelected ? 'text-white' : 'text-slate-800'}`}>{reporte.titulo}</h3>
                                <p className={`text-xs leading-relaxed ${isSelected ? 'text-indigo-100' : 'text-slate-500'}`}>{reporte.descripcion}</p>
                            </button>
                        );
                    })}
                </div>

                <div className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                    <div className="px-6 py-4 border-b border-slate-100 flex flex-col md:flex-row md:items-center justify-between gap-4">
                        <div className="flex items-center gap-3">
                            <Filter className="w-5 h-5 text-slate-400" />
                            <h3 className="font-semibold text-slate-800">Filtros</h3>
                        </div>

                        <div className="flex flex-wrap items-center gap-3">
                            <div className="flex items-center gap-2">
                                <label className="text-sm font-medium text-slate-600">Tipo:</label>
                                <select
                                    value={tipoReporte}
                                    onChange={(e) => setTipoReporte(e.target.value)}
                                    className="px-3 py-1.5 rounded-lg border border-slate-300 text-sm focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20"
                                >
                                    <option value="mensual">Mensual</option>
                                    <option value="trimestral">Trimestral</option>
                                    <option value="anual">Anual</option>
                                </select>
                            </div>

                            <div className="flex items-center gap-2">
                                <label className="text-sm font-medium text-slate-600">Mes:</label>
                                <select
                                    value={mesSeleccionado}
                                    onChange={(e) => setMesSeleccionado(parseInt(e.target.value))}
                                    className="px-3 py-1.5 rounded-lg border border-slate-300 text-sm focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20"
                                >
                                    {[...Array(12)].map((_, i) => (
                                        <option key={i + 1} value={i + 1}>
                                            {new Date(0, i).toLocaleString('es', { month: 'long' })}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="flex items-center gap-2">
                                <label className="text-sm font-medium text-slate-600">Año:</label>
                                <select
                                    value={anioSeleccionado}
                                    onChange={(e) => setAnioSeleccionado(parseInt(e.target.value))}
                                    className="px-3 py-1.5 rounded-lg border border-slate-300 text-sm focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20"
                                >
                                    {[2023, 2024, 2025, 2026].map((anio) => (
                                        <option key={anio} value={anio}>{anio}</option>
                                    ))}
                                </select>
                            </div>
                        </div>
                    </div>

                    <div className="p-6">
                        <div className="mb-6">
                            <h4 className="text-lg font-semibold text-slate-800 mb-1">
                                {reportes.find(r => r.id === reporteSeleccionado)?.titulo}
                            </h4>
                            <p className="text-sm text-slate-500">Período: {new Date(0, mesSeleccionado - 1).toLocaleString('es', { month: 'long' })} {anioSeleccionado}</p>
                        </div>

                        <div className="flex items-end gap-3 h-64 mb-6">
                            {(estadisticasMockas[reporteSeleccionado] || estadisticasMockas.citas).map((dato, index) => (
                                <div key={index} className="flex-1 flex flex-col items-center gap-2 group">
                                    <div className="relative w-full bg-slate-100 rounded-t-lg overflow-hidden" style={{ height: `${(dato.valor / maxValue) * 100}%` }}>
                                        <div className="absolute inset-0 bg-gradient-to-t from-indigo-600 to-indigo-400 opacity-80 group-hover:opacity-100 transition-opacity" />
                                        <div className="absolute -top-8 left-1/2 -translate-x-1/2 px-2 py-1 bg-slate-800 text-white text-xs rounded opacity-0 group-hover:opacity-100 transition-opacity whitespace-nowrap">
                                            {dato.valor}
                                        </div>
                                    </div>
                                    <span className="text-xs font-medium text-slate-500">{dato.mes}</span>
                                </div>
                            ))}
                        </div>

                        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 pt-6 border-t border-slate-100">
                            {[
                                { label: 'Total Registros', valor: '847', cambio: '+12%', positivo: true },
                                { label: 'Promedio Mensual', valor: '142', cambio: '+5%', positivo: true },
                                { label: 'Crecimiento', valor: '23%', cambio: '+3pp', positivo: true },
                                { label: 'Eficiencia', valor: '94%', cambio: '-1%', positivo: false },
                            ].map((metrica, i) => (
                                <div key={i} className="p-4 bg-slate-50 rounded-xl">
                                    <p className="text-xs font-medium text-slate-500 mb-1">{metrica.label}</p>
                                    <div className="flex items-end gap-2">
                                        <span className="text-2xl font-bold text-slate-800">{metrica.valor}</span>
                                        <span className={`text-xs font-medium ${metrica.positivo ? 'text-emerald-600' : 'text-red-500'}`}>
                                            {metrica.cambio}
                                        </span>
                                    </div>
                                </div>
                            ))}
                        </div>
                    </div>

                    <div className="px-6 py-4 bg-slate-50 border-t border-slate-100 flex flex-col md:flex-row items-center justify-between gap-4">
                        <p className="text-xs text-slate-400 flex items-center gap-1">
                            <FileText className="w-3 h-3" />
                            Los datos shown son simulados para propósitos de demostración
                        </p>

                        <div className="flex items-center gap-3">
                            <button
                                onClick={() => handleDescargar('pdf')}
                                className="flex items-center gap-2 px-4 py-2 bg-white border border-slate-300 text-slate-700 rounded-lg text-sm font-medium hover:bg-slate-50 transition-colors"
                            >
                                <Download className="w-4 h-4" />
                                PDF
                            </button>
                            <button
                                onClick={() => handleDescargar('excel')}
                                className="flex items-center gap-2 px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm font-medium hover:bg-indigo-700 transition-colors shadow-lg shadow-indigo-500/30"
                            >
                                <Download className="w-4 h-4" />
                                Excel
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}
