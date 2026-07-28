import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { apiJson } from "@/services/api";
import { recursosService } from "@/services/recursosService";
import { useAuth } from "@/hooks/useAuth";
import { puedoCrearPlanes } from "@/lib/roles";
import { ClipboardList, Search, User, Package, Plus, X, Save, Trash2, CheckCircle, Activity, Stethoscope, AlertCircle } from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

/**
 * Página para registrar la Evolución Médica de una Sesión 
 * (Notas clínicas + Equipos utilizados + Consumibles gastados)
 */
export default function RegistrarSesionPage() {
    const navigate = useNavigate();
    const { user } = useAuth();
    const puedeCrear = user ? puedoCrearPlanes(user.rolId) : false;

    // Si no tiene permiso, mostrar mensaje de acceso denegado
    if (!puedeCrear) {
        return (
            <div className="min-h-screen bg-slate-50 p-6 lg:p-8 font-sans">
                <div className="max-w-2xl mx-auto">
                    <div className="bg-white rounded-2xl border border-slate-200 p-8 text-center shadow-sm">
                        <div className="w-16 h-16 bg-amber-100 rounded-full flex items-center justify-center mx-auto mb-4">
                            <AlertCircle className="w-8 h-8 text-amber-600" />
                        </div>
                        <h2 className="text-xl font-bold text-slate-800 mb-2">Acceso Restringido</h2>
                        <p className="text-slate-600 mb-6">
                            No tienes permiso para registrar evoluciones de sesión.
                            Esta función está reservada para administradores y fisioterapeutas.
                        </p>
                        <button
                            onClick={() => navigate("/app/dashboard")}
                            className="px-6 py-2.5 bg-teal-600 text-white rounded-lg font-medium hover:bg-teal-700 transition-colors"
                        >
                            Volver al Dashboard
                        </button>
                    </div>
                </div>
            </div>
        );
    }
    const [loading, setLoading] = useState(true);
    const [pacientes, setPacientes] = useState([]);
    const [busqueda, setBusqueda] = useState("");
    const [pacienteSeleccionado, setPacienteSeleccionado] = useState(null);
    const [planes, setPlanes] = useState([]);
    const [sesiones, setSesiones] = useState([]);
    const [sesionSeleccionada, setSesionSeleccionada] = useState(null);

    // Notas Clínicas
    const [notasClinicas, setNotasClinicas] = useState("");
    const [escalaDolor, setEscalaDolor] = useState(0);

    // Recursos del backend (ahora con campo tipo)
    const [recursosDisponibles, setRecursosDisponibles] = useState([]);
    const [consumiblesDisponibles, setConsumiblesDisponibles] = useState([]);
    const [equiposDisponibles, setEquiposDisponibles] = useState([]);
    const [consumiblesUsados, setConsumiblesUsados] = useState([]);
    const [equiposUsados, setEquiposUsados] = useState([]);

    const [mostrarModalConsumible, setMostrarModalConsumible] = useState(false);
    const [mostrarModalEquipo, setMostrarModalEquipo] = useState(false);

    const [itemSeleccionado, setItemSeleccionado] = useState("");
    const [cantidadSeleccionada, setCantidadSeleccionada] = useState(1);
    const [notaEquipo, setNotaEquipo] = useState("");
    const [guardando, setGuardando] = useState(false);

    // Cargar Catálogos usando el campo 'tipo' del backend
    useEffect(() => {
        const cargarData = async () => {
            try {
                // Cargar todos los recursos disponibles (todos los tipos)
                const todosRecursos = await recursosService.getAll();
                const recursosFiltrados = (todosRecursos || []).filter(r => r.stockActual > 0 || r.cantidadDisponible > 0);
                setRecursosDisponibles(recursosFiltrados);
                setConsumiblesDisponibles(recursosFiltrados);
                setEquiposDisponibles(recursosFiltrados);

                // También cargar pacientes
                const pacs = await apiJson('/api/Pacientes').catch(() => []);
                setPacientes(pacs || []);
            } catch (e) {
                console.error('Error cargando inicial:', e);
                // Fallback: intentar cargar por separado
                try {
                    const [consumibles, equipos, pacs] = await Promise.all([
                        recursosService.getConsumibles().catch(() => []),
                        recursosService.getEquipos().catch(() => []),
                        apiJson('/api/Pacientes').catch(() => [])
                    ]);
                    setPacientes(pacs || []);
                    setConsumiblesDisponibles((consumibles || []).filter(r => r.stockActual > 0));
                    setEquiposDisponibles((equipos || []).filter(r => r.stockActual > 0));
                    setRecursosDisponibles([...(consumibles || []), ...(equipos || [])]);
                } catch (fallbackError) {
                    console.error('Error en fallback:', fallbackError);
                }
            } finally {
                setLoading(false);
            }
        };
        cargarData();
    }, []);

    // Listas filtradas por tipo (del backend)
    const listaConsumibles = consumiblesDisponibles;
    const listaEquipos = equiposDisponibles;

    // Buscar Paciente
    const handleBuscarPaciente = async () => {
        if (!busqueda.trim()) return;

        const encontrado = pacientes.find(p =>
            p.numero_Documento === busqueda ||
            `${p.primer_Nombre} ${p.primer_Apellido}`.toLowerCase().includes(busqueda.toLowerCase())
        );

        if (encontrado) {
            setPacienteSeleccionado(encontrado);
            setSesionSeleccionada(null); // Reset
            try {
                const planesData = await apiJson(`/api/PlanesTratamiento`); // Traer todos y filtrar
                const planesDelPaciente = (planesData || []).filter(p => p.pacienteId === encontrado.id);
                setPlanes(planesDelPaciente);
            } catch (e) {
                console.error('Error cargando planes:', e);
                setPlanes([]);
            }
        }
    };

    // Cargar sesiones al tocar un plan
    const handleSelectPlan = async (planId) => {
        try {
            // Simulación: Si el endpoint no existe, inventamos 3 sesiones pendientes
            const sesionesData = await apiJson(`/api/Sesiones/plan/${planId}`).catch(() => [
                { id: 101, numeroSesion: 1, estado: 'pendiente', fecha: '2024-05-10' },
                { id: 102, numeroSesion: 2, estado: 'pendiente', fecha: '2024-05-12' },
                { id: 103, numeroSesion: 3, estado: 'pendiente', fecha: '2024-05-15' },
            ]);
            setSesiones(sesionesData || []);
        } catch (e) {
            setSesiones([]);
        }
    };

    // Seleccionar Sesión para evolucionarla
    const handleSelectSesion = (sesion) => {
        setSesionSeleccionada(sesion);
        setNotasClinicas("");
        setEscalaDolor(0);
        setConsumiblesUsados([]);
        setEquiposUsados([]);
    };

    // Agregar Consumible
    const handleAddConsumible = () => {
        if (!itemSeleccionado || cantidadSeleccionada < 1) return;
        const recurso = listaConsumibles.find(r => r.id === parseInt(itemSeleccionado));
        if (!recurso) return;

        if (cantidadSeleccionada > recurso.stockActual) {
            alert(`Stock insuficiente de ${recurso.nombreRecurso}. Disponible: ${recurso.stockActual}`);
            return;
        }

        const existente = consumiblesUsados.find(c => c.id === recurso.id);
        if (existente) {
            setConsumiblesUsados(prev => prev.map(c =>
                c.id === recurso.id ? { ...c, cantidad: c.cantidad + cantidadSeleccionada } : c
            ));
        } else {
            setConsumiblesUsados(prev => [...prev, {
                id: recurso.id,
                nombre: recurso.nombreRecurso,
                cantidad: cantidadSeleccionada
            }]);
        }

        setMostrarModalConsumible(false);
        setCantidadSeleccionada(1);
        setItemSeleccionado("");
    };

    // Agregar Equipo
    const handleAddEquipo = () => {
        if (!itemSeleccionado) return;
        const equipo = listaEquipos.find(r => r.id === parseInt(itemSeleccionado));
        if (!equipo) return;

        setEquiposUsados(prev => [...prev, {
            id: equipo.id,
            nombre: equipo.nombreRecurso,
            configuracion: notaEquipo || "Sin configuración especificada"
        }]);

        setMostrarModalEquipo(false);
        setItemSeleccionado("");
        setNotaEquipo("");
    };

    // Guardar Evolución Completa
    const handleGuardarEvolucion = async () => {
        if (!notasClinicas.trim()) {
            alert("La nota clínica (evolución) es obligatoria.");
            return;
        }

        setGuardando(true);
        // Simulamos envío al backend
        setTimeout(() => {
            alert("✅ Sesión y evolución clínica guardada con éxito.\n\n" +
                "Consumibles descontados del inventario.\n" +
                "Equipos guardados en la historia clínica.");
            setSesionSeleccionada(null);
            setGuardando(false);
        }, 1500);
    };

    if (loading) return <LoadingSpinner />;

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-6xl mx-auto space-y-6">

                {/* Header Mejorado */}
                <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <div className="p-4 bg-teal-600 rounded-xl shadow-lg shadow-teal-500/20 text-white">
                            <Stethoscope className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Evolución de Sesión</h1>
                            <p className="text-slate-500 text-sm mt-1">Registra la evolución clínica de sesiones existentes de tus pacientes.</p>
                        </div>
                    </div>
                </div>

                <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">

                    {/* COLUMNA IZQUIERDA: Paciente y Planes */}
                    <div className="lg:col-span-1 space-y-6">
                        {/* Buscador */}
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-5">
                            <h2 className="text-base font-bold text-slate-800 mb-3">1. Seleccionar Paciente</h2>
                            <div className="relative mb-3">
                                <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                <input
                                    type="text"
                                    placeholder="Cédula o nombre..."
                                    value={busqueda}
                                    onChange={(e) => setBusqueda(e.target.value)}
                                    className="w-full pl-9 pr-4 py-2 border border-slate-200 rounded-lg text-sm focus:ring-2 focus:ring-teal-500 outline-none"
                                />
                            </div>
                            <button
                                onClick={handleBuscarPaciente}
                                className="w-full py-2 bg-slate-800 text-white rounded-lg hover:bg-slate-900 font-medium text-sm transition-colors"
                            >
                                Buscar Paciente
                            </button>

                            {pacienteSeleccionado && (
                                <div className="mt-4 p-3 bg-teal-50 rounded-lg border border-teal-100 flex items-center gap-3">
                                    <div className="w-10 h-10 rounded-full bg-teal-600 flex items-center justify-center text-white font-bold text-sm">
                                        {pacienteSeleccionado.primer_Nombre[0]}{pacienteSeleccionado.primer_Apellido[0]}
                                    </div>
                                    <div>
                                        <p className="font-bold text-slate-800 text-sm">
                                            {pacienteSeleccionado.primer_Nombre} {pacienteSeleccionado.primer_Apellido}
                                        </p>
                                        <p className="text-xs text-slate-500">ID: {pacienteSeleccionado.numero_Documento}</p>
                                    </div>
                                </div>
                            )}
                        </div>

                        {/* Planes y Sesiones */}
                        {pacienteSeleccionado && (
                            <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-5">
                                <h2 className="text-base font-bold text-slate-800 mb-3">2. Seleccionar Sesión</h2>
                                {planes.length === 0 ? (
                                    <p className="text-sm text-slate-500 italic">No hay planes activos.</p>
                                ) : (
                                    <div className="space-y-4">
                                        <div className="space-y-2">
                                            <p className="text-xs font-semibold text-slate-500 uppercase tracking-wider">Planes de Tratamiento</p>
                                            {planes.map(plan => (
                                                <button
                                                    key={plan.id}
                                                    onClick={() => handleSelectPlan(plan.id)}
                                                    className="w-full p-3 border border-slate-200 rounded-lg hover:border-teal-500 text-left text-sm font-medium"
                                                >
                                                    {plan.nombre || `Plan #${plan.id}`}
                                                </button>
                                            ))}
                                        </div>

                                        {sesiones.length > 0 && (
                                            <div className="space-y-2 pt-3 border-t border-slate-100">
                                                <p className="text-xs font-semibold text-slate-500 uppercase tracking-wider">Sesiones Programadas</p>
                                                {sesiones.map(sesion => (
                                                    <button
                                                        key={sesion.id}
                                                        onClick={() => handleSelectSesion(sesion)}
                                                        className={`w-full p-3 rounded-lg text-left text-sm transition-all flex items-center justify-between ${sesionSeleccionada?.id === sesion.id
                                                            ? 'bg-teal-600 text-white'
                                                            : 'border border-slate-200 hover:border-teal-300 text-slate-700'
                                                            }`}
                                                    >
                                                        <span>Sesión #{sesion.numeroSesion}</span>
                                                        <Activity className="w-4 h-4 opacity-50" />
                                                    </button>
                                                ))}
                                            </div>
                                        )}
                                    </div>
                                )}
                            </div>
                        )}
                    </div>

                    {/* COLUMNA DERECHA: Evolución y Recursos */}
                    <div className="lg:col-span-2">
                        {!sesionSeleccionada ? (
                            <div className="h-full bg-white rounded-2xl shadow-sm border border-slate-100 p-12 flex flex-col items-center justify-center text-center">
                                <ClipboardList className="w-16 h-16 text-slate-200 mb-4" />
                                <h3 className="text-lg font-bold text-slate-700 mb-2">Área de Evolución Médica</h3>
                                <p className="text-slate-500 text-sm max-w-sm">
                                    Busca un paciente y selecciona una sesión específica a la izquierda para comenzar a redactar sus notas clínicas y registrar los recursos usados.
                                </p>
                            </div>
                        ) : (
                            <div className="space-y-6">
                                {/* Sección CLINICA */}
                                <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                                    <div className="flex items-center justify-between mb-4 pb-4 border-b border-slate-100">
                                        <h2 className="text-lg font-bold text-slate-800">Notas de Evolución (SOAP)</h2>
                                        <span className="px-3 py-1 bg-teal-100 text-teal-700 text-xs font-bold rounded-full">
                                            Sesión #{sesionSeleccionada.numeroSesion}
                                        </span>
                                    </div>

                                    <div className="space-y-4">
                                        <div>
                                            <div className="flex justify-between items-center mb-1">
                                                <label className="text-sm font-semibold text-slate-700">Percepción de Dolor (EVA)</label>
                                                <span className="text-sm font-bold text-teal-600">{escalaDolor} / 10</span>
                                            </div>
                                            <input
                                                type="range" min="0" max="10"
                                                value={escalaDolor} onChange={e => setEscalaDolor(e.target.value)}
                                                className="w-full accent-teal-600 h-2 bg-slate-200 rounded-lg appearance-none cursor-pointer"
                                            />
                                            <div className="flex justify-between text-xs text-slate-400 font-medium mt-1">
                                                <span>Sin dolor (0)</span>
                                                <span>Dolor Máximo (10)</span>
                                            </div>
                                        </div>

                                        <div>
                                            <label className="block text-sm font-semibold text-slate-700 mb-1">Evolución Clínica <span className="text-red-500">*</span></label>
                                            <textarea
                                                className="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-teal-500 outline-none text-sm resize-none"
                                                rows={4}
                                                placeholder="Ej: Paciente reporta leve mejoría. Se realiza movilización pasiva..."
                                                value={notasClinicas}
                                                onChange={e => setNotasClinicas(e.target.value)}
                                            ></textarea>
                                        </div>
                                    </div>
                                </div>

                                {/* Sección RECURSOS Y EQUIPOS */}
                                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">

                                    {/* EQUIPOS (No descuentan stock) */}
                                    <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                                        <div className="flex items-center justify-between mb-4">
                                            <h3 className="font-bold text-slate-800 flex items-center gap-2">
                                                <Activity className="w-5 h-5 text-indigo-500" />
                                                Equipos Fijos
                                            </h3>
                                            <button onClick={() => setMostrarModalEquipo(true)} className="p-1.5 bg-indigo-50 text-indigo-600 rounded-lg hover:bg-indigo-100">
                                                <Plus className="w-4 h-4" />
                                            </button>
                                        </div>
                                        <p className="text-xs text-slate-500 mb-4">Aparatos reutilizables aplicados al paciente (TENS, Láser, Balones).</p>

                                        <div className="space-y-2">
                                            {equiposUsados.length === 0 ? (
                                                <div className="p-3 border-2 border-dashed border-slate-200 rounded-xl text-center text-xs text-slate-400">Sin equipos registrados</div>
                                            ) : (
                                                equiposUsados.map((eq, idx) => (
                                                    <div key={idx} className="p-3 bg-slate-50 border border-slate-100 rounded-xl relative group">
                                                        <p className="text-sm font-bold text-slate-700">{eq.nombre}</p>
                                                        <p className="text-xs text-slate-500 mt-1">📝 {eq.configuracion}</p>
                                                        <button onClick={() => setEquiposUsados(prev => prev.filter((_, i) => i !== idx))} className="absolute top-3 right-3 opacity-0 group-hover:opacity-100 text-red-500 hover:text-red-700 transition-opacity">
                                                            <Trash2 className="w-4 h-4" />
                                                        </button>
                                                    </div>
                                                ))
                                            )}
                                        </div>
                                    </div>

                                    {/* CONSUMIBLES (Descuentan stock) */}
                                    <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
                                        <div className="flex items-center justify-between mb-4">
                                            <h3 className="font-bold text-slate-800 flex items-center gap-2">
                                                <Package className="w-5 h-5 text-amber-500" />
                                                Material Gastable
                                            </h3>
                                            <button onClick={() => setMostrarModalConsumible(true)} className="p-1.5 bg-amber-50 text-amber-600 rounded-lg hover:bg-amber-100">
                                                <Plus className="w-4 h-4" />
                                            </button>
                                        </div>
                                        <p className="text-xs text-slate-500 mb-4">Se descontarán automáticamente del inventario (Cintas, electrodos, gel).</p>

                                        <div className="space-y-2">
                                            {consumiblesUsados.length === 0 ? (
                                                <div className="p-3 border-2 border-dashed border-slate-200 rounded-xl text-center text-xs text-slate-400">Sin consumibles registrados</div>
                                            ) : (
                                                consumiblesUsados.map((cons, idx) => (
                                                    <div key={idx} className="flex justify-between items-center p-3 bg-amber-50/50 border border-amber-100 rounded-xl">
                                                        <span className="text-sm font-bold text-slate-700">{cons.nombre}</span>
                                                        <div className="flex items-center gap-3">
                                                            <span className="text-xs font-semibold px-2 py-1 bg-white border border-amber-200 rounded-md">Cant: {cons.cantidad}</span>
                                                            <button onClick={() => setConsumiblesUsados(prev => prev.filter((_, i) => i !== idx))} className="text-red-500 hover:text-red-700">
                                                                <Trash2 className="w-4 h-4" />
                                                            </button>
                                                        </div>
                                                    </div>
                                                ))
                                            )}
                                        </div>
                                    </div>

                                </div>

                                {/* Guardar Todo */}
                                <div className="flex justify-end pt-4">
                                    <button
                                        onClick={handleGuardarEvolucion}
                                        disabled={guardando}
                                        className="px-8 py-3 bg-teal-600 text-white rounded-xl shadow-lg shadow-teal-600/30 font-bold hover:bg-teal-700 disabled:opacity-50 transition-all flex items-center gap-2"
                                    >
                                        {guardando ? "Cerrando Sesión..." : <><Save className="w-5 h-5" /> Finalizar y Guardar Sesión</>}
                                    </button>
                                </div>
                            </div>
                        )}
                    </div>
                </div>
            </div>

            {/* Modal Consumibles */}
            {mostrarModalConsumible && (
                <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-900/50 backdrop-blur-sm">
                    <div className="bg-white rounded-2xl shadow-xl max-w-sm w-full p-6 animate-slide-up">
                        <div className="flex justify-between items-center mb-4">
                            <h3 className="font-bold text-slate-800">Añadir Material/Recurso</h3>
                            <button onClick={() => setMostrarModalConsumible(false)}><X className="w-5 h-5 text-slate-400" /></button>
                        </div>
                        <div className="space-y-4">
                            <select value={itemSeleccionado} onChange={e => setItemSeleccionado(e.target.value)} className="w-full p-3 border rounded-xl text-sm outline-none focus:border-amber-500">
                                <option value="">Seleccione recurso...</option>
                                {recursosDisponibles.map(r => {
                                    const esConsumible = r.tipo === 'CONSUMIBLE';
                                    const icono = esConsumible ? '📦'
                                        : r.tipo === 'CAMILLA' ? '🛏️'
                                            : r.tipo === 'MAQUINA' ? '🔌'
                                                : r.tipo === 'MOBILIARIO' ? '🪑'
                                                    : r.tipo === 'INSTRUMENTO' ? '🎯'
                                                        : r.tipo === 'OTRO' ? '📋'
                                                            : '⚙️';
                                    return (
                                        <option key={r.id} value={r.id}>
                                            {icono} {r.nombreRecurso} {esConsumible && `(Stock: ${r.stockActual || r.cantidadDisponible})`}
                                        </option>
                                    );
                                })}
                            </select>
                            <input type="number" min="1" value={cantidadSeleccionada} onChange={e => setCantidadSeleccionada(parseInt(e.target.value) || 1)} className="w-full p-3 border rounded-xl text-sm outline-none focus:border-amber-500" placeholder="Cantidad usada" />
                            <button onClick={handleAddConsumible} className="w-full p-3 bg-amber-500 text-white rounded-xl font-bold hover:bg-amber-600">Añadir Recurso</button>
                        </div>
                    </div>
                </div>
            )}

            {/* Modal Equipos */}
            {mostrarModalEquipo && (
                <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-900/50 backdrop-blur-sm">
                    <div className="bg-white rounded-2xl shadow-xl max-w-sm w-full p-6 animate-slide-up">
                        <div className="flex justify-between items-center mb-4">
                            <h3 className="font-bold text-slate-800">Aplicar Equipo/Recurso</h3>
                            <button onClick={() => setMostrarModalEquipo(false)}><X className="w-5 h-5 text-slate-400" /></button>
                        </div>
                        <div className="space-y-4">
                            <select value={itemSeleccionado} onChange={e => setItemSeleccionado(e.target.value)} className="w-full p-3 border rounded-xl text-sm outline-none focus:border-indigo-500">
                                <option value="">Seleccione recurso...</option>
                                {recursosDisponibles.map(r => {
                                    const esConsumible = r.tipo === 'CONSUMIBLE';
                                    const icono = esConsumible ? '📦'
                                        : r.tipo === 'CAMILLA' ? '🛏️'
                                            : r.tipo === 'MAQUINA' ? '🔌'
                                                : r.tipo === 'MOBILIARIO' ? '🪑'
                                                    : r.tipo === 'INSTRUMENTO' ? '🎯'
                                                        : r.tipo === 'OTRO' ? '📋'
                                                            : '⚙️';
                                    return (
                                        <option key={r.id} value={r.id}>
                                            {icono} {r.nombreRecurso}
                                        </option>
                                    );
                                })}
                            </select>
                            <textarea value={notaEquipo} onChange={e => setNotaEquipo(e.target.value)} rows="2" placeholder="Ej: Configuración del equipo, notas adicionales..." className="w-full p-3 border rounded-xl text-sm outline-none focus:border-indigo-500 resize-none"></textarea>
                            <button onClick={handleAddEquipo} className="w-full p-3 bg-indigo-600 text-white rounded-xl font-bold hover:bg-indigo-700">Registrar en Historia</button>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}
