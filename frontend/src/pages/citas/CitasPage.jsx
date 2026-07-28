import React, { useState, useEffect } from "react";
import { apiJson } from "@/services/api";
import { recursosService } from "@/services/recursosService";
import { createSignalRConnection } from "@/lib/signalr";
import { CalendarDays, User, Search, UserCheck, Clock, FileText, X, Save, Calendar, Plus, ArrowLeft, Package, Trash2, Eye, XCircle, Stethoscope, Activity, DoorOpen } from "lucide-react";
import { TIPOS_CITA, NOMBRES_TIPOS_CITA, COLORES_TIPOS_CITA } from "@/lib/tiposCita";
import AlertBanner from "@/components/ui/AlertBanner";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import EmptyState from "@/components/ui/EmptyState";
import SalaSelector from "@/components/salas/SalaSelector";

export default function CitasPage() {
    const [vista, setVista] = useState("lista"); // "lista" | "crear"
    const [citas, setCitas] = useState([]);
    const [pacientes, setPacientes] = useState([]);
    const [fisioterapeutas, setFisioterapeutas] = useState([]);
    const [loading, setLoading] = useState(true);
    const [busqueda, setBusqueda] = useState("");
    const [pacienteSeleccionado, setPacienteSeleccionado] = useState([]);
    const [formData, setFormData] = useState({
        pacienteId: "",
        fisioterapeutaId: "",
        estadoCitaId: 1,
        motivoCancelacion: null,
        fechaHoraInicio: "",
        fechaHoraFin: "",
        notas: "",
        salaId: "",
        tipoCitaId: TIPOS_CITA.DIAGNOSTICO
    });
    const [recursosDisponibles, setRecursosDisponibles] = useState([]);
    const [recursosSeleccionados, setRecursosSeleccionados] = useState([]);
    const [mostrarModalRecursos, setMostrarModalRecursos] = useState(false);
    const [mostrarModalCancelar, setMostrarModalCancelar] = useState(false);
    const [mostrarModalDetalles, setMostrarModalDetalles] = useState(false);
    const [citaSeleccionada, setCitaSeleccionada] = useState(null);
    const [recursosCita, setRecursosCita] = useState([]);
    const [motivoCancelacion, setMotivoCancelacion] = useState("");
    const [recursoCantidad, setRecursoCantidad] = useState(1);
    const [recursoSeleccionado, setRecursoSeleccionado] = useState("");
    const [diaSeleccionado, setDiaSeleccionado] = useState("");
    const [horarios, setHorarios] = useState([]);
    const [PlanTratamiento, setPlanTratamiento] = useState([]);
    const [horarioSeleccionado, setHorarioSeleccionado] = useState([]);
    const [Alertas, setAlertas] = useState([]);
    const [salas, setSalas] = useState([]);

    // Cargar datos iniciales
    useEffect(() => {
        const cargarDatos = async () => {
            setLoading(true);
            try {
                // Cargar desde localStorage primero (para velocidad)
                const cachedPacientes = localStorage.getItem('cached_pacientes');
                const cachedFisios = localStorage.getItem('cached_fisioterapeutas');

                if (cachedPacientes) {
                    setPacientes(JSON.parse(cachedPacientes));
                }
                if (cachedFisios) {
                    setFisioterapeutas(JSON.parse(cachedFisios));
                }

                // Luego obtener datos frescos del servidor
                const [citasData, pacientesData, fisiosData, salasData] = await Promise.all([
                    apiJson('/api/Citas'),
                    apiJson('/api/Pacientes'),
                    apiJson('/api/Fisioterapeutas'),
                    apiJson('/api/Salas')
                ]);

                setSalas(salasData || []);

                // Guardar en localStorage para futuras cargas
                if (pacientesData) {
                    localStorage.setItem('cached_pacientes', JSON.stringify(pacientesData));
                    setPacientes(pacientesData);
                }
                if (fisiosData) {
                    localStorage.setItem('cached_fisioterapeutas', JSON.stringify(fisiosData));
                    setFisioterapeutas(fisiosData);
                }

                setCitas(citasData || []);
            } catch (e) {
                console.error('Error cargando datos', e);
                // Si hay error, usar datos en caché si existen
                if (!pacientes.length && cachedPacientes) {
                    setPacientes(JSON.parse(cachedPacientes));
                }
                if (!fisioterapeutas.length && cachedFisios) {
                    setFisioterapeutas(JSON.parse(cachedFisios));
                }
            } finally {
                setLoading(false);
            }
        };
        cargarDatos();
    }, []);

    // Cargar recursos disponibles
    const cargarRecursosDisponibles = async () => {
        try {
            const data = await recursosService.getAll();
            // Filtrar solo los que tienen stock disponible
            const disponibles = (data || []).filter(r => r.stockActual > 0);
            setRecursosDisponibles(disponibles);
        } catch (e) {
            console.error('Error cargando recursos', e);
        }
    };

    // SignalR connection
    useEffect(() => {
        const conn = createSignalRConnection();

        conn.start()
            .then(() => {
                console.log("Conectado a SignalR");
            })
            .catch((error) => {
                console.error("Error al conectar a SignalR:", error);
            });

        conn.on("Notificaciones", (message) => {
            const nuevaAlerta = { id: Date.now(), texto: message };
            setAlertas((prev) => [...prev, nuevaAlerta]);

            setTimeout(() => {
                removerAlerta(nuevaAlerta.id);
            }, 5000);
        });

        return () => {
            conn.stop();
        };
    }, []);

    const removerAlerta = (id) => {
        setAlertas((prev) => prev.filter(a => a.id !== id));
    };

    // Funciones auxiliares para obtener nombres
    const getPacienteNombre = (pacienteId) => {
        const paciente = pacientes.find(p => p.id === pacienteId);
        return paciente ? `${paciente.primer_Nombre} ${paciente.primer_Apellido}` : `Paciente #${pacienteId}`;
    };

    const getFisioterapeutaNombre = (fisioId) => {
        const fisio = fisioterapeutas.find(f => f.id === fisioId);
        return fisio ? `${fisio.primer_Nombre} ${fisio.primer_Apellido}` : `Fisio #${fisioId}`;
    };

    const formatFecha = (fechaISO) => {
        if (!fechaISO) return "-";
        const fecha = new Date(fechaISO);
        return fecha.toLocaleDateString('es-CO', { weekday: 'short', year: 'numeric', month: 'short', day: 'numeric' });
    };

    const formatHora = (fechaISO) => {
        if (!fechaISO) return "-";
        const fecha = new Date(fechaISO);
        return fecha.toLocaleTimeString('es-CO', { hour: '2-digit', minute: '2-digit' });
    };

    // Filtrar citas por búsqueda
    const citasFiltradas = citas.filter(cita => {
        if (!busqueda) return true;
        const pacienteNombre = getPacienteNombre(cita.pacienteId).toLowerCase();
        const fisioNombre = getFisioterapeutaNombre(cita.fisioterapeutaId).toLowerCase();
        const busquedaLower = busqueda.toLowerCase();
        return (
            cita.id.toString().includes(busquedaLower) ||
            pacienteNombre.includes(busquedaLower) ||
            fisioNombre.includes(busquedaLower)
        );
    });

    // Handlers del formulario
    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData({ ...formData, [name]: value });
    };

    const handleBuscarPaciente = async () => {
        const id = busqueda.trim();
        if (id === "") {
            console.error("Por favor ingrese un ID o nombre para buscar.");
            return;
        }

        try {
            const pacientesData = await apiJson('/api/Pacientes');
            const Encontrado = pacientesData.find((p) => id === p.numero_Documento);
            setPacienteSeleccionado(Encontrado ? [Encontrado] : []);
            if (Encontrado) {
                setFormData((prevdata) => ({
                    ...prevdata,
                    pacienteId: Encontrado.id,
                }));

                try {
                    const data = await apiJson(`/api/PlanesTratamiento/paciente/${Encontrado.id}`);
                    setPlanTratamiento(data);
                } catch (e) {
                    console.warn("Endpoint /api/PlanesTratamiento/paciente/{id} no disponible:", e);
                    setPlanTratamiento([]);
                }
            }
        } catch (error) {
            console.error("Error buscando paciente:", error);
        }
    };

    const handleBuscarHorarios = async () => {
        const dia = diaSeleccionado;
        if (dia === "") {
            console.error("Por favor seleccione un día para buscar horarios.");
            return;
        }

        try {
            try {
                const data = await apiJson(`/api/Disponibilidad/fisioterapeuta/${PlanTratamiento[0]?.fisioterapeutaResponsableId}`);
                setHorarios(data);
            } catch (e) {
                console.warn("Error obteniendo horarios:", e);
                setHorarios([]);
            }
        } catch (error) {
            console.error("Error al obtener horarios:", error);
        }
    };

    const obtenerFechaProximoDia = (diaSemana) => {
        const hoy = new Date();
        const diaActual = hoy.getDay() === 0 ? 7 : hoy.getDay();
        let diferencia = diaSemana - diaActual;
        if (diferencia < 0) diferencia += 7;

        const proximaFecha = new Date(hoy);
        proximaFecha.setDate(hoy.getDate() + diferencia);

        const yyyy = proximaFecha.getFullYear();
        const mm = String(proximaFecha.getMonth() + 1).padStart(2, "0");
        const dd = String(proximaFecha.getDate()).padStart(2, "0");

        return `${yyyy}-${mm}-${dd}`;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        if (!horarioSeleccionado.horarioId) {
            console.error("Por favor seleccione un horario para la cita.");
            return;
        }

        const fechaISO = obtenerFechaProximoDia(horarioSeleccionado.diaSemana);

        const formatHoraHelper = (hora) => {
            const partes = hora.split(":");
            return partes.length === 2 ? hora : partes.slice(0, 2).join(":");
        }

        const fechaHoraInicio = `${fechaISO}T${formatHoraHelper(horarioSeleccionado.horaInicio)}:00Z`;
        const fechaHoraFin = `${fechaISO}T${formatHoraHelper(horarioSeleccionado.horaFin)}:00Z`;

        // Validación: Solo permitir agendar "Sesión" si el paciente tiene diagnóstico
        if (formData.tipoCitaId === TIPOS_CITA.SESION) {
            const paciente = pacienteSeleccionado[0];
            const tieneDiagnostico = paciente && (paciente.estaDiagnosticado || paciente.ultimoDiagnosticoId);

            if (!tieneDiagnostico) {
                alert("Este paciente aún no cuenta con un diagnóstico registrado. Debe agendar primero una cita de Diagnóstico.");
                return;
            }
        }

        const CitaData = {
            pacienteId: pacienteSeleccionado[0].id,
            fisioterapeutaId: horarioSeleccionado.fisioterapeutaId,
            estadoCitaId: parseInt(formData.estadoCitaId),
            motivoCancelacion: formData.motivoCancelacion,
            fechaHoraInicio: fechaHoraInicio,
            fechaHoraFin: fechaHoraFin,
            notas: formData.notas,
            salaId: formData.salaId ? parseInt(formData.salaId) : null,
            tipoCitaId: parseInt(formData.tipoCitaId),
        };

        try {
            await apiJson('/api/Citas', {
                method: 'POST',
                body: CitaData,
            });
            console.log('Cita creada exitosamente');

            // Obtener la última cita creada (la que acabamos de hacer)
            const citasActualizadas = await apiJson('/api/Citas');
            const nuevaCita = citasActualizadas[citasActualizadas.length - 1];

            // Guardar recursos planificados si hay
            if (recursosSeleccionados.length > 0 && nuevaCita) {
                for (const recurso of recursosSeleccionados) {
                    try {
                        await recursosService.agregarRecursoACita(nuevaCita.id, {
                            recursoTerapiaId: recurso.recursoTerapiaId,
                            cantidadPlanificada: recurso.cantidadPlanificada
                        });
                    } catch (err) {
                        console.error('Error guardando recurso:', err);
                    }
                }
            }

            setCitas(citasActualizadas);
            setVista("lista");
        } catch (error) {
            console.error('Error al crear la cita:', error);
        }
    };

    const handleNuevaCita = () => {
        setFormData({
            pacienteId: "",
            fisioterapeutaId: "",
            estadoCitaId: 1,
            motivoCancelacion: null,
            fechaHoraInicio: "",
            fechaHoraFin: "",
            notas: "",
            salaId: "",
            tipoCitaId: TIPOS_CITA.DIAGNOSTICO
        });
        setPacienteSeleccionado([]);
        setHorarios([]);
        setHorarioSeleccionado([]);
        setDiaSeleccionado("");
        setBusqueda("");
        setRecursosSeleccionados([]);
        setVista("crear");
    };

    // Handlers de recursos
    const handleOpenRecursos = async () => {
        await cargarRecursosDisponibles();
        setRecursoCantidad(1);
        setRecursoSeleccionado("");
        setMostrarModalRecursos(true);
    };

    const handleAddRecurso = () => {
        if (!recursoSeleccionado || recursoCantidad < 1) return;

        const recurso = recursosDisponibles.find(r => r.id === parseInt(recursoSeleccionado));
        if (!recurso) return;

        // Verificar si ya está agregado
        const existente = recursosSeleccionados.find(r => r.recursoTerapiaId === recurso.id);
        if (existente) {
            // Actualizar cantidad
            setRecursosSeleccionados(prev => prev.map(r =>
                r.recursoTerapiaId === recurso.id
                    ? { ...r, cantidadPlanificada: r.cantidadPlanificada + recursoCantidad }
                    : r
            ));
        } else {
            // Agregar nuevo
            setRecursosSeleccionados(prev => [...prev, {
                recursoTerapiaId: recurso.id,
                nombreRecurso: recurso.nombreRecurso,
                cantidadPlanificada: recursoCantidad
            }]);
        }

        setMostrarModalRecursos(false);
    };

    const handleRemoveRecurso = (recursoTerapiaId) => {
        setRecursosSeleccionados(prev => prev.filter(r => r.recursoTerapiaId !== recursoTerapiaId));
    };

    // Ver detalles de una cita
    const handleVerDetalles = async (cita) => {
        setCitaSeleccionada(cita);
        try {
            const recursos = await recursosService.getRecursosByCita(cita.id);
            setRecursosCita(recursos || []);
        } catch (e) {
            console.error('Error cargando recursos de la cita:', e);
            setRecursosCita([]);
        }
        setMostrarModalDetalles(true);
    };

    // Abrir modal de cancelar
    const handleOpenCancelar = (cita) => {
        setCitaSeleccionada(cita);
        setMotivoCancelacion("");
        setMostrarModalCancelar(true);
    };

    // Confirmar cancelación de cita
    const handleConfirmarCancelacion = async () => {
        if (!motivoCancelacion.trim()) {
            alert("Por favor ingrese el motivo de la cancelación");
            return;
        }

        try {
            await apiJson(`/api/Citas/${citaSeleccionada.id}/status`, {
                method: 'PATCH',
                body: {
                    estadoCitaId: 3, // Cancelada
                    motivoCancelacion: motivoCancelacion
                }
            });

            // Recargar citas
            const citasActualizadas = await apiJson('/api/Citas');
            setCitas(citasActualizadas);
            setMostrarModalCancelar(false);
        } catch (error) {
            console.error('Error al cancelar la cita:', error);
            alert("Error al cancelar la cita");
        }
    };

    const handleCancelar = () => {
        setVista("lista");
    };

    // Vista de Lista de Citas
    if (vista === "lista") {
        return (
            <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
                style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
                <div className="max-w-6xl mx-auto space-y-6">
                    {/* Header */}
                    <div className="rounded-2xl p-6 shadow-lg"
                        style={{ background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)", border: "1px solid rgba(13,148,136,0.15)" }}>
                        <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
                            <div className="flex items-center gap-4">
                                <div className="flex h-14 w-14 items-center justify-center rounded-2xl shadow-lg"
                                    style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 8px 20px rgba(13,148,136,0.3)" }}>
                                    <CalendarDays className="w-7 h-7 text-white" />
                                </div>
                                <div>
                                    <h2 className="text-2xl font-extrabold text-slate-800 tracking-tight">Gestión de Citas</h2>
                                    <p className="text-sm text-slate-500 mt-0.5"><span className="font-semibold text-teal-700">{citas.length}</span> citas registradas</p>
                                </div>
                            </div>
                            <button onClick={handleNuevaCita}
                                className="flex items-center gap-2 px-5 py-2.5 rounded-xl text-white font-semibold text-sm transition-all hover:-translate-y-0.5"
                                style={{ background: "linear-gradient(135deg, #0d9488, #0f766e)", boxShadow: "0 6px 16px rgba(13,148,136,0.35)" }}>
                                <Plus className="w-5 h-5" />Nueva Cita
                            </button>
                        </div>
                    </div>

                    {/* Search */}
                    <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-4">
                        <div className="relative max-w-md group">
                            <Search className="absolute left-3.5 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400 group-focus-within:text-teal-500 transition-colors" />
                            <input type="text" placeholder="Buscar por ID, paciente o fisioterapeuta..."
                                value={busqueda} onChange={e => setBusqueda(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 rounded-xl text-sm placeholder:text-slate-400 outline-none transition-all"
                                style={{ border: "1.5px solid #e2e8f0" }}
                                onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.12)"; }}
                                onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.boxShadow = "none"; }}
                            />
                        </div>
                    </div>

                    {/* Loading */}
                    {loading && <LoadingSpinner />}

                    {/* Table */}
                    {!loading && (
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 overflow-hidden">
                            <div className="overflow-x-auto">
                                <table className="w-full text-left">
                                    <thead>
                                        <tr style={{ background: "linear-gradient(90deg, rgba(13,148,136,0.06) 0%, rgba(99,102,241,0.04) 100%)", borderBottom: "1px solid rgba(13,148,136,0.12)" }}>
                                            {["ID", "Fecha", "Horario", "Paciente", "Fisioterapeuta", "Tipo", "Sala", "Estado", "Acciones"].map(h => (
                                                <th key={h} className={`px-6 py-4 text-xs font-bold text-slate-500 uppercase tracking-wider ${h === "Acciones" ? "text-center" : "text-left"}`}>{h}</th>
                                            ))}
                                        </tr>
                                    </thead>
                                    <tbody className="divide-y divide-slate-100">
                                        {citasFiltradas.length === 0 ? (
                                            <tr>
                                                <td colSpan={6} className="px-6 py-12">
                                                    <EmptyState
                                                        title="No se encontraron citas"
                                                        message="No hay citas programadas o intenta ajustar la búsqueda."
                                                    />
                                                </td>
                                            </tr>
                                        ) : (
                                            citasFiltradas.map((cita) => {
                                                const estadoMap = {
                                                    1: { label: "Programada", bg: "rgba(99,102,241,0.1)", color: "#6366f1", border: "rgba(99,102,241,0.2)" },
                                                    2: { label: "Confirmada", bg: "rgba(13,148,136,0.1)", color: "#0f766e", border: "rgba(13,148,136,0.2)" },
                                                    3: { label: "Cancelada", bg: "rgba(239,68,68,0.1)", color: "#dc2626", border: "rgba(239,68,68,0.2)" },
                                                    4: { label: "Completada", bg: "rgba(16,185,129,0.1)", color: "#059669", border: "rgba(16,185,129,0.2)" },
                                                };
                                                const estado = estadoMap[cita.estadoCitaId] || estadoMap[1];
                                                return (
                                                    <tr key={cita.id}
                                                        className="transition-colors duration-150"
                                                        onMouseEnter={e => e.currentTarget.style.background = "rgba(13,148,136,0.03)"}
                                                        onMouseLeave={e => e.currentTarget.style.background = ""}>
                                                        <td className="px-6 py-4 text-sm font-mono font-semibold text-slate-600">#{cita.id}</td>
                                                        <td className="px-6 py-4 text-sm text-slate-600">{formatFecha(cita.fechaHoraInicio)}</td>
                                                        <td className="px-6 py-4 text-sm text-slate-600 font-mono">
                                                            {formatHora(cita.fechaHoraInicio)} - {formatHora(cita.fechaHoraFin)}
                                                        </td>
                                                        <td className="px-6 py-4 text-sm text-slate-600">
                                                            <div className="flex items-center gap-2">
                                                                <div className="w-8 h-8 rounded-xl flex items-center justify-center text-xs font-bold text-white"
                                                                    style={{ background: "linear-gradient(135deg, #0d9488, #6366f1)" }}>
                                                                    {getPacienteNombre(cita.pacienteId).charAt(0)}
                                                                </div>
                                                                {getPacienteNombre(cita.pacienteId)}
                                                            </div>
                                                        </td>
                                                        <td className="px-6 py-4 text-sm text-slate-600">
                                                            <div className="flex items-center gap-2">
                                                                <div className="w-8 h-8 rounded-xl flex items-center justify-center text-xs font-bold text-white"
                                                                    style={{ background: "linear-gradient(135deg, #10b981, #059669)" }}>
                                                                    {getFisioterapeutaNombre(cita.fisioterapeutaId).charAt(0)}
                                                                </div>
                                                                {getFisioterapeutaNombre(cita.fisioterapeutaId)}
                                                            </div>
                                                        </td>
                                                        <td className="px-6 py-4">
                                                            <span
                                                                className="px-2.5 py-1 rounded-full text-xs font-bold flex items-center gap-1 w-fit"
                                                                style={{
                                                                    backgroundColor: `${COLORES_TIPOS_CITA[cita.tipoCitaId || 1]}15`,
                                                                    color: COLORES_TIPOS_CITA[cita.tipoCitaId || 1],
                                                                    border: `1px solid ${COLORES_TIPOS_CITA[cita.tipoCitaId || 1]}30`
                                                                }}
                                                            >
                                                                {cita.tipoCitaId === TIPOS_CITA.DIAGNOSTICO ? <Stethoscope className="w-3 h-3" /> : <Activity className="w-3 h-3" />}
                                                                {NOMBRES_TIPOS_CITA[cita.tipoCitaId] || "Cita"}
                                                            </span>
                                                        </td>
                                                        <td className="px-6 py-4 text-sm text-slate-600">
                                                            {cita.salaId ? (
                                                                <span className="px-2 py-1 bg-slate-100 text-slate-700 rounded-md border border-slate-200 text-xs">
                                                                    {salas.find(s => s.id === cita.salaId)?.nombre || `Sala #${cita.salaId}`}
                                                                </span>
                                                            ) : (
                                                                <span className="text-slate-400 italic">No asignada</span>
                                                            )}
                                                        </td>
                                                        <td className="px-6 py-4">
                                                            <span className="inline-flex items-center px-2.5 py-1 rounded-xl text-xs font-semibold"
                                                                style={{ background: estado.bg, color: estado.color, border: `1px solid ${estado.border}` }}>
                                                                {estado.label}
                                                            </span>
                                                        </td>
                                                        <td className="px-6 py-4">
                                                            <div className="flex items-center justify-center gap-1.5">
                                                                <button onClick={() => handleVerDetalles(cita)}
                                                                    className="p-2 text-slate-400 hover:text-teal-600 hover:bg-teal-50 rounded-lg transition-all" title="Ver Detalles">
                                                                    <Eye className="w-4 h-4" />
                                                                </button>
                                                                {cita.estadoCitaId !== 3 && (
                                                                    <button onClick={() => handleOpenCancelar(cita)}
                                                                        className="p-2 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-all" title="Cancelar Cita">
                                                                        <XCircle className="w-4 h-4" />
                                                                    </button>
                                                                )}
                                                            </div>
                                                        </td>
                                                    </tr>
                                                );
                                            })
                                        )}
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    )}
                </div>


                {/* SignalR Notifications */}
                {Alertas.map((a) => (
                    <AlertBanner
                        key={a.id}
                        message={a.texto}
                        type="info"
                        onClose={() => removerAlerta(a.id)}
                    />
                ))}

                {/* Modal de Detalles de Cita */}
                {mostrarModalDetalles && citaSeleccionada && (
                    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50">
                        <div className="bg-white rounded-2xl shadow-xl max-w-lg w-full p-6">
                            <div className="flex items-center justify-between mb-6">
                                <h2 className="text-xl font-bold text-slate-800">Detalles de la Cita</h2>
                                <button
                                    onClick={() => setMostrarModalDetalles(false)}
                                    className="p-2 hover:bg-slate-100 rounded-lg transition-colors"
                                >
                                    <X className="w-5 h-5 text-slate-500" />
                                </button>
                            </div>

                            <div className="space-y-4">
                                <div className="grid grid-cols-2 gap-4">
                                    <div>
                                        <p className="text-sm text-slate-500">ID</p>
                                        <p className="font-medium text-slate-800">#{citaSeleccionada.id}</p>
                                    </div>
                                    <div>
                                        <p className="text-sm text-slate-500">Estado</p>
                                        <span className={`px-2 py-1 text-xs font-medium rounded-full ${citaSeleccionada.estadoCitaId === 1 ? 'bg-blue-100 text-blue-700' :
                                            citaSeleccionada.estadoCitaId === 2 ? 'bg-green-100 text-green-700' :
                                                citaSeleccionada.estadoCitaId === 3 ? 'bg-red-100 text-red-700' :
                                                    'bg-slate-100 text-slate-700'}`}>
                                            {citaSeleccionada.estadoCitaId === 1 ? 'Programada' :
                                                citaSeleccionada.estadoCitaId === 2 ? 'Confirmada' :
                                                    citaSeleccionada.estadoCitaId === 3 ? 'Cancelada' :
                                                        'Completada'}
                                        </span>
                                    </div>
                                </div>

                                <div>
                                    <p className="text-sm text-slate-500">Fecha y Hora</p>
                                    <p className="font-medium text-slate-800">{formatFecha(citaSeleccionada.fechaHoraInicio)}</p>
                                    <p className="text-sm text-slate-600">{formatHora(citaSeleccionada.fechaHoraInicio)} - {formatHora(citaSeleccionada.fechaHoraFin)}</p>
                                </div>

                                <div>
                                    <p className="text-sm text-slate-500">Paciente</p>
                                    <p className="font-medium text-slate-800">{getPacienteNombre(citaSeleccionada.pacienteId)}</p>
                                </div>

                                <div>
                                    <p className="text-sm text-slate-500">Fisioterapeuta</p>
                                    <p className="font-medium text-slate-800">{getFisioterapeutaNombre(citaSeleccionada.fisioterapeutaId)}</p>
                                </div>

                                <div>
                                    <p className="text-sm text-slate-500">Sala / Consultorio</p>
                                    <p className="font-medium text-slate-800">
                                        {citaSeleccionada.salaId
                                            ? (salas.find(s => s.id === citaSeleccionada.salaId)?.nombre || `Sala #${citaSeleccionada.salaId}`)
                                            : "Sin asignar"}
                                    </p>
                                </div>

                                <div>
                                    <p className="text-sm text-slate-500">Tipo de Cita</p>
                                    <div className="flex items-center gap-2 mt-1">
                                        <div
                                            className="w-3 h-3 rounded-full"
                                            style={{ backgroundColor: COLORES_TIPOS_CITA[citaSeleccionada.tipoCitaId || 1] }}
                                        />
                                        <p className="font-medium text-slate-800">
                                            {NOMBRES_TIPOS_CITA[citaSeleccionada.tipoCitaId] || "Cita General"}
                                        </p>
                                    </div>
                                </div>

                                {citaSeleccionada.notas && (
                                    <div>
                                        <p className="text-sm text-slate-500">Notas</p>
                                        <p className="text-slate-600">{citaSeleccionada.notas}</p>
                                    </div>
                                )}

                                {citaSeleccionada.motivoCancelacion && (
                                    <div>
                                        <p className="text-sm text-slate-500">Motivo de Cancelación</p>
                                        <p className="text-red-600">{citaSeleccionada.motivoCancelacion}</p>
                                    </div>
                                )}

                                {/* Recursos Planificados */}
                                <div>
                                    <p className="text-sm text-slate-500 mb-2">Recursos Planificados</p>
                                    {recursosCita.length > 0 ? (
                                        <div className="space-y-2">
                                            {recursosCita.map((recurso, index) => (
                                                <div key={index} className="flex items-center justify-between p-3 bg-slate-50 rounded-lg">
                                                    <div className="flex items-center gap-2">
                                                        <Package className="w-4 h-4 text-indigo-500" />
                                                        <span className="text-slate-800">{recurso.nombreRecurso || `Recurso #${recurso.recursoTerapiaId}`}</span>
                                                    </div>
                                                    <span className="text-sm text-slate-500">Cant: {recurso.cantidadPlanificada}</span>
                                                </div>
                                            ))}
                                        </div>
                                    ) : (
                                        <p className="text-slate-400 text-sm">No hay recursos planificados</p>
                                    )}
                                </div>
                            </div>

                            <div className="mt-6 flex justify-end">
                                <button
                                    onClick={() => setMostrarModalDetalles(false)}
                                    className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 transition-colors"
                                >
                                    Cerrar
                                </button>
                            </div>
                        </div>
                    </div>
                )}

                {/* Modal de Cancelación */}
                {mostrarModalCancelar && citaSeleccionada && (
                    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50">
                        <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6">
                            <div className="flex items-center justify-between mb-6">
                                <h2 className="text-xl font-bold text-slate-800">Cancelar Cita</h2>
                                <button
                                    onClick={() => setMostrarModalCancelar(false)}
                                    className="p-2 hover:bg-slate-100 rounded-lg transition-colors"
                                >
                                    <X className="w-5 h-5 text-slate-500" />
                                </button>
                            </div>

                            <div className="space-y-4">
                                <p className="text-slate-600">
                                    ¿Está seguro de que desea cancelar la cita <strong>#{citaSeleccionada.id}</strong>?
                                </p>

                                <div>
                                    <label className="block text-sm font-medium text-slate-700 mb-1">
                                        Motivo de Cancelación <span className="text-red-500">*</span>
                                    </label>
                                    <textarea
                                        value={motivoCancelacion}
                                        onChange={(e) => setMotivoCancelacion(e.target.value)}
                                        placeholder="Ingrese el motivo de la cancelación..."
                                        rows={3}
                                        className="w-full p-3 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none resize-none"
                                    />
                                </div>
                            </div>

                            <div className="flex gap-3 mt-6">
                                <button
                                    onClick={() => setMostrarModalCancelar(false)}
                                    className="flex-1 px-4 py-2.5 border border-slate-200 text-slate-700 font-medium rounded-lg hover:bg-slate-50 transition-colors"
                                >
                                    Volver
                                </button>
                                <button
                                    onClick={handleConfirmarCancelacion}
                                    className="flex-1 px-4 py-2.5 bg-red-600 text-white font-medium rounded-lg hover:bg-red-700 transition-colors"
                                >
                                    Confirmar Cancelación
                                </button>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        );
    }

    // Vista de Crear Cita (formulario existente)
    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto">
                {/* Header */}
                <div className="flex items-center gap-4 mb-8">
                    <button
                        onClick={handleCancelar}
                        className="p-2 rounded-lg hover:bg-slate-200 transition-colors"
                    >
                        <ArrowLeft className="w-6 h-6 text-slate-600" />
                    </button>
                    <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
                        <Plus className="w-8 h-8" />
                    </div>
                    <div>
                        <h2 className="text-2xl font-bold text-slate-800 tracking-tight">Nueva Cita</h2>
                        <p className="text-slate-500 text-sm">Programa una nueva sesión</p>
                    </div>
                </div>

                <form onSubmit={handleSubmit} className="space-y-6">
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <User className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Participantes</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Paciente <span className="text-red-500">*</span></label>
                                <div className="flex gap-2">
                                    <div className="relative w-full">
                                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                        <input
                                            type="text"
                                            name="pacienteID"
                                            placeholder="Buscar por cédula o nombre..."
                                            value={busqueda}
                                            onChange={(e) => setBusqueda(e.target.value)}
                                            required
                                            className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all shadow-sm"
                                        />
                                    </div>
                                    <button type="button" onClick={handleBuscarPaciente} className="px-4 py-2.5 bg-slate-800 text-white rounded-lg hover:bg-slate-900 text-sm font-medium transition-colors shadow-md">Buscar</button>
                                </div>
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Paciente Seleccionado</label>
                                <div className="relative">
                                    <UserCheck className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="text"
                                        readOnly
                                        placeholder="— Ninguno seleccionado —"
                                        value={pacienteSeleccionado.length > 0 ? `${pacienteSeleccionado[0].primer_Nombre} ${pacienteSeleccionado[0].primer_Apellido}` : ""}
                                        className="w-full pl-9 pr-4 py-2.5 bg-slate-50 text-slate-600 border border-slate-200 rounded-lg text-sm font-medium select-none cursor-not-allowed"
                                    />
                                </div>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Clock className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Programación</h3>
                        </div>

                        <div className="p-6 space-y-6">
                            <div className="flex flex-col sm:flex-row items-end gap-4 bg-slate-50 p-4 rounded-xl border border-slate-100">
                                <div className="w-full sm:flex-1 space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Tipo de Cita <span className="text-red-500">*</span></label>
                                    <div className="relative">
                                        <FileText className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                        <select
                                            name="tipoCitaId"
                                            value={formData.tipoCitaId}
                                            onChange={handleChange}
                                            required
                                            className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm appearance-none cursor-pointer"
                                        >
                                            <option value={TIPOS_CITA.DIAGNOSTICO}>Diagnóstico (Evaluación inicial)</option>
                                            <option value={TIPOS_CITA.SESION}>Sesión (Tratamiento recurrente)</option>
                                        </select>
                                    </div>
                                </div>

                                <div className="w-full sm:flex-1 space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Selecciona un día <span className="text-red-500">*</span></label>
                                    <div className="relative">
                                        <Calendar className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                        <select
                                            name="diaSemana"
                                            value={diaSeleccionado}
                                            onChange={(e) => setDiaSeleccionado(e.target.value)}
                                            required
                                            className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm appearance-none cursor-pointer"
                                        >
                                            <option value="">Seleccione...</option>
                                            <option value="1">Lunes</option>
                                            <option value="2">Martes</option>
                                            <option value="3">Miércoles</option>
                                            <option value="4">Jueves</option>
                                            <option value="5">Viernes</option>
                                            <option value="6">Sábado</option>
                                        </select>
                                    </div>
                                </div>

                                <div className="w-full sm:flex-1">
                                    <SalaSelector
                                        selectedId={formData.salaId}
                                        onChange={(id) => setFormData({ ...formData, salaId: id })}
                                        required={false}
                                        className="w-full"
                                    />
                                </div>

                                <button type="button" onClick={handleBuscarHorarios} className="w-full sm:w-auto px-6 py-2.5 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 text-sm font-medium transition-all shadow-md hover:shadow-indigo-500/20">Buscar Horarios</button>
                            </div>

                            <div className="border border-slate-200 rounded-xl overflow-hidden">
                                <div className="overflow-x-auto">
                                    <table className="w-full text-left">
                                        <thead>
                                            <tr className="bg-slate-50 border-b border-slate-200">
                                                <th className="px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider">Fecha</th>
                                                <th className="px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider">Inicio</th>
                                                <th className="px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider">Fin</th>
                                                <th className="px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider">Fisioterapeuta</th>
                                                <th className="px-6 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider text-right">Selección</th>
                                            </tr>
                                        </thead>
                                        <tbody className="divide-y divide-slate-100 bg-white">
                                            {horarios.length > 0 ? (
                                                horarios.map((h, i) => {
                                                    const fisioterapeuta = fisioterapeutas.find((f) => f.id === h.fisioterapeutaId);
                                                    const nombreFisioterapeuta = fisioterapeuta ? `${fisioterapeuta.primer_Nombre} ${fisioterapeuta.primer_Apellido}` : "Desconocido";
                                                    const isSelected = horarioSeleccionado?.horarioId === h.horarioId;

                                                    return (
                                                        <tr key={i} className={`transition-colors ${isSelected ? "bg-indigo-50" : "hover:bg-slate-50"}`}>
                                                            <td className="px-6 py-4 text-sm font-medium text-slate-700">{obtenerFechaProximoDia(h.diaSemana)}</td>
                                                            <td className="px-6 py-4 text-sm text-slate-600 font-mono">{h.horaInicio}</td>
                                                            <td className="px-6 py-4 text-sm text-slate-600 font-mono">{h.horaFin}</td>
                                                            <td className="px-6 py-4 text-sm text-slate-600">
                                                                <div className="flex items-center gap-2">
                                                                    <div className="w-6 h-6 rounded-full bg-indigo-100 flex items-center justify-center text-[10px] font-bold text-indigo-700">
                                                                        {nombreFisioterapeuta.charAt(0)}
                                                                    </div>
                                                                    {nombreFisioterapeuta}
                                                                </div>
                                                            </td>
                                                            <td className="px-6 py-4 text-right">
                                                                <button
                                                                    type="button"
                                                                    onClick={() => setHorarioSeleccionado(h)}
                                                                    className={`px-4 py-1.5 rounded-lg text-xs font-medium transition-all ${isSelected ? "bg-indigo-600 text-white shadow-md shadow-indigo-200" : "bg-white border border-slate-300 text-slate-600 hover:border-indigo-400 hover:text-indigo-600"}`}
                                                                >
                                                                    {isSelected ? "Seleccionado" : "Elegir"}
                                                                </button>
                                                            </td>
                                                        </tr>
                                                    );
                                                })
                                            ) : (
                                                <tr>
                                                    <td colSpan="5" className="px-6 py-12 text-center text-slate-400">
                                                        <div className="flex flex-col items-center gap-2">
                                                            <Clock className="w-8 h-8 opacity-20" />
                                                            <p className="text-sm">No hay horarios disponibles para este día.</p>
                                                        </div>
                                                    </td>
                                                </tr>
                                            )}
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center justify-between">
                            <div className="flex items-center gap-2">
                                <Package className="w-5 h-5 text-indigo-500" />
                                <h3 className="font-semibold text-slate-800">Recursos Planificados</h3>
                            </div>
                            <button
                                type="button"
                                onClick={handleOpenRecursos}
                                className="px-3 py-1.5 bg-indigo-100 text-indigo-700 rounded-lg text-sm font-medium hover:bg-indigo-200 transition-colors flex items-center gap-1"
                            >
                                <Plus className="w-4 h-4" />
                                Agregar
                            </button>
                        </div>
                        <div className="p-6">
                            {recursosSeleccionados.length > 0 ? (
                                <div className="space-y-2">
                                    {recursosSeleccionados.map((recurso, index) => (
                                        <div key={index} className="flex items-center justify-between p-3 bg-slate-50 rounded-lg border border-slate-100">
                                            <div className="flex items-center gap-3">
                                                <Package className="w-5 h-5 text-indigo-500" />
                                                <div>
                                                    <p className="font-medium text-slate-800">{recurso.nombreRecurso}</p>
                                                    <p className="text-sm text-slate-500">Cantidad: {recurso.cantidadPlanificada}</p>
                                                </div>
                                            </div>
                                            <button
                                                type="button"
                                                onClick={() => handleRemoveRecurso(recurso.recursoTerapiaId)}
                                                className="p-2 text-red-500 hover:bg-red-50 rounded-lg transition-colors"
                                            >
                                                <Trash2 className="w-4 h-4" />
                                            </button>
                                        </div>
                                    ))}
                                </div>
                            ) : (
                                <p className="text-slate-400 text-sm text-center py-4">
                                    No hay recursos planificados para esta cita.
                                </p>
                            )}
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <FileText className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Notas Adicionales</h3>
                        </div>
                        <div className="p-6">
                            <textarea
                                name="notas"
                                placeholder="Escribe aquí cualquier observación relevante para la sesión..."
                                value={formData.notas}
                                onChange={handleChange}
                                rows="3"
                                className="w-full p-4 rounded-xl border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm resize-none transition-all placeholder:text-slate-400"
                            ></textarea>
                        </div>
                    </section>

                    <div className="flex flex-col-reverse md:flex-row items-center justify-end gap-4 pt-4 border-t border-slate-200">
                        <button
                            type="button"
                            onClick={handleCancelar}
                            className="w-full md:w-auto px-6 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors flex items-center justify-center gap-2"
                        >
                            <X className="w-4 h-4" />
                            Cancelar
                        </button>
                        <button
                            type="submit"
                            className="w-full md:w-auto px-8 py-2.5 rounded-xl bg-indigo-600 text-white font-bold text-sm hover:bg-indigo-700 transition-all shadow-lg shadow-indigo-500/30 hover:-translate-y-0.5 flex items-center justify-center gap-2"
                        >
                            <Save className="w-4 h-4" />
                            Guardar Cita
                        </button>
                    </div>
                </form>
            </div>

            {/* Modal de Recursos */}
            {mostrarModalRecursos && (
                <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50">
                    <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6">
                        <div className="flex items-center justify-between mb-6">
                            <h2 className="text-xl font-bold text-slate-800">Agregar Recurso</h2>
                            <button
                                onClick={() => setMostrarModalRecursos(false)}
                                className="p-2 hover:bg-slate-100 rounded-lg transition-colors"
                            >
                                <X className="w-5 h-5 text-slate-500" />
                            </button>
                        </div>

                        <div className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Seleccionar Recurso
                                </label>
                                <select
                                    value={recursoSeleccionado}
                                    onChange={(e) => setRecursoSeleccionado(e.target.value)}
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                                >
                                    <option value="">Seleccione...</option>
                                    {recursosDisponibles.map(recurso => (
                                        <option key={recurso.id} value={recurso.id}>
                                            {recurso.nombreRecurso} (Stock: {recurso.stockActual})
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    Cantidad
                                </label>
                                <input
                                    type="number"
                                    min="1"
                                    value={recursoCantidad}
                                    onChange={(e) => setRecursoCantidad(parseInt(e.target.value) || 1)}
                                    className="w-full px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                                />
                            </div>

                            <div className="flex gap-3 pt-4">
                                <button
                                    type="button"
                                    onClick={() => setMostrarModalRecursos(false)}
                                    className="flex-1 px-4 py-2.5 border border-slate-200 text-slate-700 font-medium rounded-lg hover:bg-slate-50 transition-colors"
                                >
                                    Cancelar
                                </button>
                                <button
                                    type="button"
                                    onClick={handleAddRecurso}
                                    disabled={!recursoSeleccionado}
                                    className="flex-1 px-4 py-2.5 bg-indigo-600 text-white font-medium rounded-lg hover:bg-indigo-700 transition-colors disabled:opacity-50"
                                >
                                    Agregar
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            )}

            {/* SignalR Notifications */}
            {Alertas.map((a) => (
                <AlertBanner
                    key={a.id}
                    message={a.texto}
                    type="info"
                    onClose={() => removerAlerta(a.id)}
                />
            ))}
        </div>
    );
}
