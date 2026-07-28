import React, { useEffect, useState } from "react";
import { apiJson } from "@/services/api";
import {
    CalendarDays, User, CheckCircle2, AlertCircle, Search, Clock, Plus,
    Calendar, Filter, RotateCcw, Save, Edit2, Trash2, Stethoscope,
    TrendingUp, Zap, X, Users
} from "lucide-react";

export default function AgendaAdminPage() {
    const [busqueda, setBusqueda] = useState("");
    const [fisioterapeutas, setFisioterapeutas] = useState([]);
    const [todosLosHorarios, setTodosLosHorarios] = useState([]);
    const [horariosFiltrados, setHorariosFiltrados] = useState([]);
    const [fisioterapeutaSeleccionado, setFisioterapeutaSeleccionado] = useState(null);
    const [loading, setLoading] = useState(true);
    const [notification, setNotification] = useState(null);
    const [editandoHorario, setEditandoHorario] = useState(null);

    const [Agenda, setAgenda] = useState({
        fisioterapeutaId: "",
        diaSemana: "",
        horaInicio: "",
        horaFin: "",
        disponible: ""
    });

    // Mapeo de días (0=Domingo, 1=Lunes, 2=Martes... 6=Sábado)
    const diasSemana = {
        0: "Domingo",
        1: "Lunes",
        2: "Martes",
        3: "Miércoles",
        4: "Jueves",
        5: "Viernes",
        6: "Sábado"
    };

    // Cargar todos los datos al inicio
    useEffect(() => {
        (async () => {
            try {
                // Cargar fisioterapeutas
                const fisios = await apiJson('/api/Fisioterapeutas');
                setFisioterapeutas(fisios);

                // Cargar todos los horarios
                await cargarTodosLosHorarios(fisios);
            } catch (e) {
                console.error('Error cargando datos', e);
                showNotification('Error al cargar datos', 'error');
            } finally {
                setLoading(false);
            }
        })();
    }, []);

    // Función para cargar todos los horarios de todos los fisioterapeutas
    const cargarTodosLosHorarios = async (fisios) => {
        const todosHorarios = [];

        for (const fisio of fisios) {
            try {
                const horarios = await apiJson(`/api/Disponibilidad/fisioterapeuta/${fisio.id}`);
                if (horarios && horarios.length > 0) {
                    const horariosConFisio = horarios.map(h => ({
                        ...h,
                        nombreFisio: `${fisio.primer_Nombre} ${fisio.primer_Apellido}`,
                        documentoFisio: fisio.numero_Documento
                    }));
                    todosHorarios.push(...horariosConFisio);
                }
            } catch (e) {
                console.warn(`No hay horarios para ${fisio.primer_Nombre}`, e);
            }
        }

        setTodosLosHorarios(todosHorarios);
        setHorariosFiltrados(todosHorarios);
    };

    // Filtrar horarios cuando cambia la búsqueda
    useEffect(() => {
        if (!busqueda.trim()) {
            setHorariosFiltrados(todosLosHorarios);
            return;
        }

        const termino = busqueda.toLowerCase();
        const filtrados = todosLosHorarios.filter(h =>
            h.nombreFisio?.toLowerCase().includes(termino) ||
            h.documentoFisio?.toString().toLowerCase().includes(termino) ||
            diasSemana[Number(h.diaSemana)]?.toLowerCase().includes(termino)
        );
        setHorariosFiltrados(filtrados);
    }, [busqueda, todosLosHorarios]);

    const showNotification = (message, type = 'success') => {
        setNotification({ message, type });
        setTimeout(() => setNotification(null), 3000);
    };

    // Cargar horarios de un fisioterapeuta específico
    const handleBuscarHorarios = async (fisioId) => {
        if (!fisioId) {
            setHorariosFiltrados(todosLosHorarios);
            return;
        }

        const filtrados = todosLosHorarios.filter(h => {
            // Buscar en la lista original de fisioterapeutas
            const fisio = fisioterapeutas.find(f => f.id === fisioId);
            return fisio && h.nombreFisio === `${fisio.primer_Nombre} ${fisio.primer_Apellido}`;
        });

        setHorariosFiltrados(filtrados);
    };

    // Seleccionar un fisioterapeuta
    const handleSeleccionarFisio = (fisio) => {
        setFisioterapeutaSeleccionado(fisio);
        setAgenda(prev => ({ ...prev, fisioterapeutaId: fisio.id }));
        handleBuscarHorarios(fisio.id);
    };

    // Limpiar selección
    const handleLimpiarFiltro = () => {
        setFisioterapeutaSeleccionado(null);
        setBusqueda("");
        setHorariosFiltrados(todosLosHorarios);
    };

    // Guardar nuevo horario
    const handleSubmit = async (e) => {
        e.preventDefault();

        const fisioterapeutaIdNum = Number(Agenda.fisioterapeutaId);
        const diaSemanaNum = Number(Agenda.diaSemana);

        const horaInicioNormalizada = Agenda.horaInicio ? `${Agenda.horaInicio}:00` : "";
        const horaFinNormalizada = Agenda.horaFin ? `${Agenda.horaFin}:00` : "";

        const agendaParaEnviar = {
            fisioterapeutaId: fisioterapeutaIdNum,
            diaSemana: diaSemanaNum,
            horaInicio: horaInicioNormalizada,
            horaFin: horaFinNormalizada,
            disponible: Agenda.disponible === "true"
        };

        if (!fisioterapeutaIdNum || !diaSemanaNum || !horaInicioNormalizada || !horaFinNormalizada) {
            showNotification("Completa todos los campos", 'error');
            return;
        }

        try {
            await apiJson('/api/Disponibilidad', {
                method: 'POST',
                body: agendaParaEnviar,
            });
            showNotification('Horario guardado exitosamente', 'success');

            // Recargar todos los horarios
            const fisios = await apiJson('/api/Fisioterapeutas');
            setFisioterapeutas(fisios);
            await cargarTodosLosHorarios(fisios);

            // Actualizar filtro
            if (fisioterapeutaSeleccionado) {
                handleBuscarHorarios(fisioterapeutaSeleccionado.id);
            }

            setAgenda({ fisioterapeutaId: Agenda.fisioterapeutaId, diaSemana: "", horaInicio: "", horaFin: "", disponible: "" });
        } catch (error) {
            console.error('Error:', error);
            showNotification('Error al guardar el horario', 'error');
        }
    };

    // Editar horario
    const handleEditarHorario = (horario) => {
        setEditandoHorario(horario);
        setAgenda({
            fisioterapeutaId: horario.fisioterapeutaId,
            diaSemana: String(horario.diaSemana),
            horaInicio: String(horario.horaInicio).slice(0, 5),
            horaFin: String(horario.horaFin).slice(0, 5),
            disponible: String(horario.disponible)
        });

        // Seleccionar el fisioterapeuta
        const fisio = fisioterapeutas.find(f => f.id === horario.fisioterapeutaId);
        if (fisio) {
            setFisioterapeutaSeleccionado(fisio);
        }
    };

    // Guardar edición de horario
    const handleGuardarEdicion = async () => {
        if (!editandoHorario?.id) return;

        const horaInicioNormalizada = Agenda.horaInicio ? `${Agenda.horaInicio}:00` : "";
        const horaFinNormalizada = Agenda.horaFin ? `${Agenda.horaFin}:00` : "";

        const datosActualizados = {
            diaSemana: Number(Agenda.diaSemana),
            horaInicio: horaInicioNormalizada,
            horaFin: horaFinNormalizada,
            disponible: Agenda.disponible === "true"
        };

        try {
            await apiJson(`/api/Disponibilidad/${editandoHorario.id}`, {
                method: 'PUT',
                body: datosActualizados
            });
            showNotification('Horario actualizado exitosamente', 'success');

            // Recargar datos
            const fisios = await apiJson('/api/Fisioterapeutas');
            setFisioterapeutas(fisios);
            await cargarTodosLosHorarios(fisios);

            // Limpiar edición
            setEditandoHorario(null);
            setAgenda({ fisioterapeutaId: "", diaSemana: "", horaInicio: "", horaFin: "", disponible: "" });
            setFisioterapeutaSeleccionado(null);

        } catch (error) {
            console.error('Error:', error);
            showNotification('Error al actualizar el horario', 'error');
        }
    };

    // Eliminar horario (usa PUT con disponible=false porque backend no tiene DELETE)
    const handleEliminarHorario = async (horarioId) => {
        if (!window.confirm("¿Estás seguro de que deseas eliminar este horario?")) return;

        try {
            await apiJson(`/api/Disponibilidad/${horarioId}`, {
                method: 'PUT',
                body: { disponible: false }
            });
            showNotification('Horario desactivado exitosamente', 'success');

            // Recargar datos
            const fisios = await apiJson('/api/Fisioterapeutas');
            setFisioterapeutas(fisios);
            await cargarTodosLosHorarios(fisios);

        } catch (error) {
            console.error('Error:', error);
            showNotification('Error al eliminar el horario', 'error');
        }
    };

    // Cancelar edición
    const handleCancelarEdicion = () => {
        setEditandoHorario(null);
        setAgenda({ fisioterapeutaId: "", diaSemana: "", horaInicio: "", horaFin: "", disponible: "" });
    };

    // Obtener nombre del fisioterapeuta por ID
    const getNombreFisio = (fisioId) => {
        const fisio = fisioterapeutas.find(f => f.id === fisioId);
        return fisio ? `${fisio.primer_Nombre} ${fisio.primer_Apellido}` : 'Desconocido';
    };

    return (
        <div className="min-h-screen p-6 lg:p-8 animate-fade-in font-sans"
            style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
            {/* Notification Toast */}
            {notification && (
                <div className={`fixed top-4 right-4 rounded-xl shadow-xl p-4 flex items-center gap-3 z-50 animate-in fade-in slide-in-from-top-2 ${notification.type === 'success' ? 'bg-emerald-500 text-white' : 'bg-red-500 text-white'
                    }`} style={{ boxShadow: "0 10px 25px rgba(0,0,0,0.15)" }}>
                    {notification.type === 'success' ? <CheckCircle2 size={20} /> : <AlertCircle size={20} />}
                    <span className="font-medium">{notification.message}</span>
                    <button onClick={() => setNotification(null)} className="ml-2 hover:opacity-80">
                        <X size={18} />
                    </button>
                </div>
            )}

            <div className="max-w-7xl mx-auto space-y-6">
                {/* Header Premium */}
                <div className="rounded-2xl p-6 shadow-lg"
                    style={{
                        background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)",
                        border: "1px solid rgba(13,148,136,0.15)",
                        backdropFilter: "blur(12px)"
                    }}>
                    <div className="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-6">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl shadow-lg"
                                style={{
                                    background: "linear-gradient(135deg, #0d9488, #0f766e)",
                                    boxShadow: "0 8px 20px rgba(13,148,136,0.3)"
                                }}>
                                <CalendarDays className="h-7 w-7 text-white" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">
                                    Gestión de Disponibilidad
                                </h1>
                                <p className="text-sm text-slate-500">
                                    Configure los horarios laborales de su equipo de fisioterapeutas
                                </p>
                            </div>
                        </div>
                    </div>
                </div>

                {/* Stats Cards */}
                <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
                    <div className="bg-white rounded-2xl p-5 shadow-sm border border-slate-100 flex items-center gap-4">
                        <div className="h-12 w-12 rounded-xl flex items-center justify-center" style={{ background: "rgba(13,148,136,0.08)" }}>
                            <Calendar className="h-6 w-6" style={{ color: "#0d9488" }} />
                        </div>
                        <div>
                            <p className="text-2xl font-extrabold text-slate-800">{horariosFiltrados.length}</p>
                            <p className="text-xs text-slate-500 font-medium">Horarios {fisioterapeutaSeleccionado ? 'del fisio' : 'totales'}</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-2xl p-5 shadow-sm border border-slate-100 flex items-center gap-4">
                        <div className="h-12 w-12 rounded-xl flex items-center justify-center" style={{ background: "rgba(16,185,129,0.08)" }}>
                            <CheckCircle2 className="h-6 w-6" style={{ color: "#10b981" }} />
                        </div>
                        <div>
                            <p className="text-2xl font-extrabold text-slate-800">{horariosFiltrados.filter(h => h.disponible).length}</p>
                            <p className="text-xs text-slate-500 font-medium">Disponibles</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-2xl p-5 shadow-sm border border-slate-100 flex items-center gap-4">
                        <div className="h-12 w-12 rounded-xl flex items-center justify-center" style={{ background: "rgba(99,102,241,0.08)" }}>
                            <Users className="h-6 w-6" style={{ color: "#6366f1" }} />
                        </div>
                        <div>
                            <p className="text-2xl font-extrabold text-slate-800">{fisioterapeutas.length}</p>
                            <p className="text-xs text-slate-500 font-medium">Fisioterapeutas</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-2xl p-5 shadow-sm border border-slate-100 flex items-center gap-4">
                        <div className="h-12 w-12 rounded-xl flex items-center justify-center" style={{ background: "rgba(245,158,11,0.08)" }}>
                            <Clock className="h-6 w-6" style={{ color: "#f59e0b" }} />
                        </div>
                        <div>
                            <p className="text-2xl font-extrabold text-slate-800">{todosLosHorarios.length}</p>
                            <p className="text-xs text-slate-500 font-medium">Horarios activos</p>
                        </div>
                    </div>
                </div>

                {/* Main Content */}
                <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
                    {/* Formulario */}
                    <div className="lg:col-span-4 space-y-6">
                        {/* Búsqueda / Selector de Fisioterapeuta */}
                        <div className="bg-white rounded-xl shadow-sm border border-slate-100 overflow-hidden">
                            <div className="px-6 py-4 border-b border-slate-100"
                                style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.05), rgba(99,102,241,0.03))" }}>
                                <h4 className="font-bold text-slate-800 flex items-center gap-2">
                                    <Search className="w-5 h-5" style={{ color: "#0d9488" }} />
                                    {editandoHorario ? 'Editar Horario' : 'Nuevo Horario'}
                                </h4>
                            </div>
                            <div className="p-6 space-y-4">
                                {/* Selector de fisioterapeuta */}
                                <div className="space-y-2">
                                    <label className="text-sm font-semibold text-slate-700">Fisioterapeuta</label>
                                    <div className="relative group">
                                        <User className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                        <select
                                            value={Agenda.fisioterapeutaId}
                                            onChange={(e) => {
                                                const fisio = fisioterapeutas.find(f => f.id === Number(e.target.value));
                                                setAgenda({ ...Agenda, fisioterapeutaId: e.target.value });
                                                if (fisio) handleSeleccionarFisio(fisio);
                                            }}
                                            className="w-full rounded-lg border border-slate-200 bg-white py-2.5 pl-10 pr-4 text-slate-700 focus:border-teal-500 focus:outline-none focus:ring-4 focus:ring-teal-500/10 transition-all"
                                        >
                                            <option value="">Seleccionar fisioterapeuta...</option>
                                            {fisioterapeutas.map(f => (
                                                <option key={f.id} value={f.id}>
                                                    {f.primer_Nombre} {f.primer_Apellido} - {f.numero_Documento}
                                                </option>
                                            ))}
                                        </select>
                                    </div>
                                </div>

                                {/* Día de la semana */}
                                <div className="space-y-2">
                                    <label className="text-sm font-semibold text-slate-700">Día de la Semana</label>
                                    <select
                                        value={Agenda.diaSemana}
                                        onChange={(e) => setAgenda({ ...Agenda, diaSemana: e.target.value })}
                                        className="w-full rounded-lg border border-slate-200 bg-white py-2.5 px-4 text-slate-700 focus:border-teal-500 focus:outline-none focus:ring-4 focus:ring-teal-500/10 transition-all"
                                    >
                                        <option value="">Seleccionar día...</option>
                                        <option value="0">🟣 Domingo</option>
                                        <option value="1">🔵 Lunes</option>
                                        <option value="2">🔵 Martes</option>
                                        <option value="3">🔵 Miércoles</option>
                                        <option value="4">🔵 Jueves</option>
                                        <option value="5">🔵 Viernes</option>
                                        <option value="6">🟡 Sábado</option>
                                    </select>
                                </div>

                                {/* Horario */}
                                <div className="grid grid-cols-2 gap-3">
                                    <div className="space-y-2">
                                        <label className="text-sm font-semibold text-slate-700">Hora Inicio</label>
                                        <input
                                            type="time"
                                            value={Agenda.horaInicio}
                                            onChange={(e) => setAgenda({ ...Agenda, horaInicio: e.target.value })}
                                            className="w-full rounded-lg border border-slate-200 bg-white py-2.5 px-3 text-slate-700 focus:border-teal-500 focus:outline-none focus:ring-4 focus:ring-teal-500/10 transition-all"
                                        />
                                    </div>
                                    <div className="space-y-2">
                                        <label className="text-sm font-semibold text-slate-700">Hora Fin</label>
                                        <input
                                            type="time"
                                            value={Agenda.horaFin}
                                            onChange={(e) => setAgenda({ ...Agenda, horaFin: e.target.value })}
                                            className="w-full rounded-lg border border-slate-200 bg-white py-2.5 px-3 text-slate-700 focus:border-teal-500 focus:outline-none focus:ring-4 focus:ring-teal-500/10 transition-all"
                                        />
                                    </div>
                                </div>

                                {/* Estado */}
                                <div className="space-y-2">
                                    <label className="text-sm font-semibold text-slate-700">Estado</label>
                                    <select
                                        value={Agenda.disponible}
                                        onChange={(e) => setAgenda({ ...Agenda, disponible: e.target.value })}
                                        className="w-full rounded-lg border border-slate-200 bg-white py-2.5 px-4 text-slate-700 focus:border-teal-500 focus:outline-none focus:ring-4 focus:ring-teal-500/10 transition-all"
                                    >
                                        <option value="">Seleccionar estado...</option>
                                        <option value="true">✅ Disponible</option>
                                        <option value="false">⛔ No disponible</option>
                                    </select>
                                </div>

                                {/* Botones */}
                                <div className="flex gap-2 pt-2">
                                    {editandoHorario ? (
                                        <>
                                            <button
                                                onClick={handleGuardarEdicion}
                                                className="flex-1 px-4 py-2.5 text-white rounded-lg font-semibold flex items-center justify-center gap-2 transition-all hover:-translate-y-0.5"
                                                style={{
                                                    background: "linear-gradient(135deg, #0d9488, #0f766e)",
                                                    boxShadow: "0 4px 12px rgba(13,148,136,0.35)"
                                                }}
                                            >
                                                <Save className="w-4 h-4" />
                                                Guardar Cambios
                                            </button>
                                            <button
                                                onClick={handleCancelarEdicion}
                                                className="px-4 py-2.5 bg-slate-100 text-slate-700 rounded-lg font-semibold hover:bg-slate-200 transition-all"
                                            >
                                                Cancelar
                                            </button>
                                        </>
                                    ) : (
                                        <button
                                            onClick={handleSubmit}
                                            disabled={!Agenda.fisioterapeutaId || !Agenda.diaSemana || !Agenda.horaInicio || !Agenda.horaFin}
                                            className="w-full px-4 py-2.5 text-white rounded-lg font-semibold flex items-center justify-center gap-2 transition-all hover:-translate-y-0.5 disabled:opacity-50 disabled:cursor-not-allowed"
                                            style={{
                                                background: "linear-gradient(135deg, #0d9488, #0f766e)",
                                                boxShadow: "0 4px 12px rgba(13,148,136,0.35)"
                                            }}
                                        >
                                            <Save className="w-4 h-4" />
                                            Guardar Horario
                                        </button>
                                    )}
                                </div>
                            </div>
                        </div>
                    </div>

                    {/* Tabla de Horarios */}
                    <div className="lg:col-span-8">
                        <div className="bg-white rounded-xl shadow-sm border border-slate-100 overflow-hidden h-full flex flex-col">
                            {/* Header con búsqueda */}
                            <div className="px-6 py-4 border-b border-slate-100"
                                style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.05), rgba(99,102,241,0.03))" }}>
                                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
                                    <h4 className="font-bold text-slate-800 text-lg flex items-center gap-2">
                                        <Calendar className="w-5 h-5" style={{ color: "#0d9488" }} />
                                        Horarios Asignados
                                        <span className="text-sm font-normal text-slate-500">({horariosFiltrados.length})</span>
                                    </h4>

                                    {/* Buscador de horarios */}
                                    <div className="flex gap-2">
                                        <div className="relative group flex-1">
                                            <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                            <input
                                                type="text"
                                                placeholder="Buscar por nombre o día..."
                                                value={busqueda}
                                                onChange={(e) => setBusqueda(e.target.value)}
                                                className="w-full rounded-lg border border-slate-200 bg-white py-2 pl-9 pr-4 text-sm text-slate-700 focus:border-teal-500 focus:outline-none focus:ring-2 focus:ring-teal-500/10 transition-all"
                                            />
                                        </div>
                                        {fisioterapeutaSeleccionado && (
                                            <button
                                                onClick={handleLimpiarFiltro}
                                                className="px-3 py-2 bg-slate-100 text-slate-600 rounded-lg hover:bg-slate-200 transition-all text-sm"
                                                title="Mostrar todos"
                                            >
                                                <RotateCcw className="w-4 h-4" />
                                            </button>
                                        )}
                                    </div>
                                </div>
                            </div>

                            <div className="flex-1 overflow-x-auto">
                                {loading ? (
                                    <div className="flex items-center justify-center h-96">
                                        <div className="relative w-12 h-12">
                                            <div className="absolute inset-0 rounded-full border-4 border-slate-200"></div>
                                            <div className="absolute inset-0 rounded-full border-4 border-transparent border-t-teal-600 animate-spin"></div>
                                        </div>
                                    </div>
                                ) : horariosFiltrados.length === 0 ? (
                                    <div className="flex items-center justify-center h-96">
                                        <div className="text-center">
                                            <div className="p-4 rounded-full w-16 h-16 flex items-center justify-center mx-auto mb-4" style={{ background: "rgba(13,148,136,0.08)" }}>
                                                <CalendarDays className="w-8 h-8" style={{ color: "#0d9488" }} />
                                            </div>
                                            <p className="text-slate-600 font-medium">Sin horarios {busqueda ? 'que coincidan' : 'asignados'}</p>
                                            <p className="text-sm text-slate-500 mt-1">
                                                {busqueda ? 'Intenta con otros términos de búsqueda' : 'Selecciona un fisioterapeuta y agrega sus horarios'}
                                            </p>
                                        </div>
                                    </div>
                                ) : (
                                    <table className="w-full">
                                        <thead>
                                            <tr style={{ background: "linear-gradient(90deg, rgba(13,148,136,0.06) 0%, rgba(99,102,241,0.04) 100%)" }}>
                                                <th className="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Fisioterapeuta</th>
                                                <th className="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Día</th>
                                                <th className="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Horario</th>
                                                <th className="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Estado</th>
                                                <th className="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-wider">Acciones</th>
                                            </tr>
                                        </thead>
                                        <tbody className="divide-y divide-slate-50">
                                            {horariosFiltrados.map((horario, index) => (
                                                <tr key={index} className="hover:bg-teal-50/30 transition-colors group">
                                                    <td className="px-6 py-4">
                                                        <div className="flex items-center gap-3">
                                                            <div className="w-10 h-10 rounded-xl flex items-center justify-center text-sm font-bold text-white"
                                                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)" }}>
                                                                {horario.nombreFisio?.charAt(0) || '?'}
                                                            </div>
                                                            <div className="flex flex-col">
                                                                <span className="text-sm font-semibold text-slate-800">{horario.nombreFisio}</span>
                                                                <span className="text-xs text-slate-500">ID: {horario.fisioterapeutaId}</span>
                                                            </div>
                                                        </div>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <span className="inline-flex items-center px-3 py-1.5 rounded-full text-xs font-semibold"
                                                            style={{ background: "rgba(13,148,136,0.1)", color: "#0f766e", border: "1px solid rgba(13,148,136,0.2)" }}>
                                                            {diasSemana[Number(horario.diaSemana)] || horario.diaSemana}
                                                        </span>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <span className="text-sm text-slate-700 font-mono font-semibold">
                                                            {String(horario.horaInicio).slice(0, 5)} - {String(horario.horaFin).slice(0, 5)}
                                                        </span>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <span className={`inline-flex items-center gap-2 px-3 py-1.5 rounded-full text-xs font-semibold border transition-all ${horario.disponible
                                                            ? "bg-emerald-50 text-emerald-700 border-emerald-100"
                                                            : "bg-slate-50 text-slate-600 border-slate-200"
                                                            }`}>
                                                            <span className={`w-1.5 h-1.5 rounded-full ${horario.disponible ? 'bg-emerald-500' : 'bg-slate-400'}`}></span>
                                                            {horario.disponible ? 'Disponible' : 'No disponible'}
                                                        </span>
                                                    </td>
                                                    <td className="px-6 py-4">
                                                        <div className="flex items-center gap-1">
                                                            <button
                                                                onClick={() => handleEditarHorario(horario)}
                                                                className="p-2 rounded-lg text-slate-400 hover:text-amber-600 hover:bg-amber-50 transition-all"
                                                                title="Editar"
                                                            >
                                                                <Edit2 className="w-4 h-4" />
                                                            </button>
                                                            <button
                                                                onClick={() => handleEliminarHorario(horario.id)}
                                                                className="p-2 rounded-lg text-slate-400 hover:text-red-600 hover:bg-red-50 transition-all"
                                                                title="Eliminar"
                                                            >
                                                                <Trash2 className="w-4 h-4" />
                                                            </button>
                                                        </div>
                                                    </td>
                                                </tr>
                                            ))}
                                        </tbody>
                                    </table>
                                )}
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}
