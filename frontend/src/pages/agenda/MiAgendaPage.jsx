import { useState, useEffect } from "react"
import { apiJson } from "@/services/api"
import { useAuth } from "@/hooks/useAuth"
import { citasService } from "@/services/citasService"
import { sesionesService } from "@/services/sesionesService"
import FinalizarSesionModal from "@/components/sesiones/FinalizarSesionModal"
import { Calendar, Clock, User, FileText, ChevronLeft, ChevronRight, Activity, AlertCircle, CheckCircle, PlayCircle } from "lucide-react"
import LoadingSpinner from "@/components/ui/LoadingSpinner"
import { useSignalR, useNotifications } from "@/hooks/useSignalR"
import { TIPOS_CITA, NOMBRES_TIPOS_CITA, COLORES_TIPOS_CITA } from "@/lib/tiposCita"

export default function MiAgendaPage() {
    const [citas, setCitas] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [mesActual, setMesActual] = useState(new Date())
    const [vistaActiva, setVistaActiva] = useState("lista")

    // Estado para el modal de finalizar sesión
    const [modalSesionOpen, setModalSesionOpen] = useState(false)
    const [citaSeleccionada, setCitaSeleccionada] = useState(null)
    const [sesionId, setSesionId] = useState(null)
    const [sesiones, setSesiones] = useState({}) // Mapa de citaId -> sesiones

    const { user } = useAuth()

    // SignalR
    const { isConnected, connect, disconnect } = useSignalR();
    const [nuevaNotificacion, setNuevaNotificacion] = useState(false);

    const fetchCitas = async () => {
        setLoading(true)
        try {
            const personaId = user?.personaId
            if (!personaId) {
                setError("No se encontró el ID del fisioterapeuta. Por favor, inicie sesión nuevamente.")
                setLoading(false)
                return
            }

            const data = await citasService.getAll()
            const misCitas = data.filter(cita => cita.fisioterapeutaId === personaId)
            setCitas(misCitas)
        } catch (err) {
            setError(err.message || "Error desconocido")
        } finally {
            setLoading(false)
        }
    }

    useEffect(() => {
        fetchCitas();
        // Conectar a SignalR
        connect();

        return () => {
            disconnect();
        };
    }, [user, connect, disconnect])

    // Escuchar notificaciones de SignalR
    useNotifications((message) => {
        console.log("[MiAgenda] Notificación recibida:", message);
        // Refrescar citas cuando se reciba una notificación
        fetchCitas();
        setNuevaNotificacion(true);
        setTimeout(() => setNuevaNotificacion(false), 3000);
    });

    const handleFinalizarCita = async (citaId) => {
        if (!confirm("¿Deseas marcar esta cita como completada?")) return;

        try {
            await citasService.updateStatus(citaId, 2); // 2: Realizada / Atendida
            // Refrescar citas
            await fetchCitas();
        } catch (err) {
            alert("Error al finalizar la cita: " + err.message);
        }
    };

    // Abrir modal para registrar sesión completa
    const handleAbrirSesionCompleta = async (cita) => {
        setCitaSeleccionada(cita);

        // Intentar obtener la sesión asociada a esta cita
        try {
            // Buscar sesiones por plan de tratamiento o cita
            // Primero intentamos obtener sesiones del paciente
            const todasSesiones = await sesionesService.getAll().catch(() => []);
            const sesionDeCita = todasSesiones.find(s =>
                s.citaId === cita.id ||
                (s.planTratamientoId === cita.planTratamientoId)
            );

            if (sesionDeCita) {
                setSesionId(sesionDeCita.id);
            } else {
                // Si no hay sesión, usamos el ID de la cita como referencia
                setSesionId(cita.id);
            }
        } catch (e) {
            console.error("Error buscando sesión:", e);
            setSesionId(cita.id);
        }

        setModalSesionOpen(true);
    };

    // Callback cuando se finaliza una sesión desde el modal
    const handleSesionFinalizada = async (citaId) => {
        try {
            // Actualizar el estado de la cita a completada
            await citasService.updateStatus(citaId, 2); // 2: Realizada / Atendida
            // Refrescar citas
            await fetchCitas();
        } catch (err) {
            console.error("Error actualizando estado de cita:", err);
        }
    };

    const citasPorFecha = citas.reduce((acc, cita) => {
        const fecha = new Date(cita.fechaHoraInicio).toLocaleDateString("es-ES", {
            weekday: "long",
            year: "numeric",
            month: "long",
            day: "numeric",
        })
        if (!acc[fecha]) {
            acc[fecha] = []
        }
        acc[fecha].push(cita)
        return acc
    }, {})

    const formatHora = (fechaHora) => {
        return new Date(fechaHora).toLocaleTimeString("es-ES", {
            hour: "2-digit",
            minute: "2-digit",
        })
    }

    const getEstadoColor = (estado) => {
        switch (estado?.toLowerCase()) {
            case "pendiente":
                return "bg-amber-100 text-amber-700 border-amber-200"
            case "completada":
                return "bg-emerald-100 text-emerald-700 border-emerald-200"
            case "cancelada":
                return "bg-red-100 text-red-700 border-red-200"
            default:
                return "bg-slate-100 text-slate-700 border-slate-200"
        }
    }

    const cambiarMes = (direccion) => {
        setMesActual((prev) => {
            const nuevoMes = new Date(prev)
            nuevoMes.setMonth(nuevoMes.getMonth() + direccion)
            return nuevoMes
        })
    }

    const getDiasDelMes = () => {
        const año = mesActual.getFullYear()
        const mes = mesActual.getMonth()
        const primerDia = new Date(año, mes, 1)
        const ultimoDia = new Date(año, mes + 1, 0)
        const diasEnMes = ultimoDia.getDate()
        const diaInicioSemana = primerDia.getDay()

        const dias = []
        for (let i = 0; i < diaInicioSemana; i++) {
            dias.push(null)
        }
        for (let i = 1; i <= diasEnMes; i++) {
            dias.push(i)
        }
        return dias
    }

    const tieneCitaEnDia = (dia) => {
        return citas.some((cita) => {
            const fechaCita = new Date(cita.fechaHoraInicio)
            return (
                fechaCita.getDate() === dia &&
                fechaCita.getMonth() === mesActual.getMonth() &&
                fechaCita.getFullYear() === mesActual.getFullYear()
            )
        })
    }

    const getCitasDelDia = (dia) => {
        return citas.filter((cita) => {
            const fechaCita = new Date(cita.fechaHoraInicio)
            return (
                fechaCita.getDate() === dia &&
                fechaCita.getMonth() === mesActual.getMonth() &&
                fechaCita.getFullYear() === mesActual.getFullYear()
            )
        })
    }

    if (loading) {
        return <LoadingSpinner />
    }

    if (error) {
        return (
            <div className="min-h-screen bg-gray-50 p-6 flex items-center justify-center">
                <div className="max-w-md w-full border border-red-200 bg-red-50 rounded-xl shadow-sm">
                    <div className="p-6">
                        <div className="flex flex-col items-center text-center gap-4">
                            <div className="h-12 w-12 rounded-full bg-red-100 flex items-center justify-center">
                                <AlertCircle className="h-6 w-6 text-red-600" />
                            </div>
                            <div>
                                <h3 className="font-semibold text-red-800">Error al cargar la agenda</h3>
                                <p className="text-sm text-red-600 mt-1">{error}</p>
                            </div>
                            <button onClick={() => window.location.reload()} className="px-4 py-2 border border-red-300 text-red-700 rounded-lg hover:bg-red-100 transition-colors text-sm font-medium">
                                Reintentar
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        )
    }

    return (
        <div className="min-h-screen bg-gray-50 p-6 font-sans">
            <div className="max-w-6xl mx-auto space-y-6">
                <div className="bg-gradient-to-r from-indigo-500/10 to-purple-500/10 border border-indigo-100 rounded-xl p-6 shadow-lg backdrop-blur-sm">
                    <div className="flex flex-col md:flex-row items-center justify-between gap-6">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl bg-white shadow-sm ring-1 ring-indigo-100">
                                <Calendar className="h-7 w-7 text-indigo-600" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mi Agenda</h1>
                                <p className="text-sm text-slate-500">Gestiona tus citas programadas</p>
                            </div>
                        </div>

                        <div className="flex items-center gap-3">
                            <div className="flex items-center gap-2 px-3 py-1.5 bg-teal-600 text-white rounded-lg shadow-sm">
                                <Activity className="h-4 w-4" />
                                <span className="text-sm font-medium">{citas.length} citas</span>
                            </div>
                            {/* Indicador de conexión SignalR */}
                            <div className="flex items-center gap-2 px-3 py-1.5 bg-slate-100 rounded-lg">
                                <span className={`h-2 w-2 rounded-full ${isConnected ? 'bg-green-500 animate-pulse' : 'bg-red-400'}`}></span>
                                <span className="text-xs text-slate-600">{isConnected ? 'En vivo' : 'Conectando...'}</span>
                            </div>
                            {nuevaNotificacion && (
                                <span className="px-3 py-1.5 bg-amber-100 text-amber-700 text-xs font-medium rounded-lg animate-pulse">
                                    ¡Nueva cita!
                                </span>
                            )}
                        </div>
                    </div>
                </div>

                {vistaActiva === "calendario" && (
                    <div className="bg-white border border-slate-200 rounded-xl shadow-md">
                        <div className="p-4 border-b border-slate-100">
                            <div className="flex items-center justify-between">
                                <h2 className="text-lg font-semibold text-slate-800 capitalize">{mesActual.toLocaleDateString("es-ES", { month: "long", year: "numeric" })}</h2>
                                <div className="flex gap-2">
                                    <button onClick={() => cambiarMes(-1)} className="p-2 border border-slate-200 rounded-lg hover:bg-slate-50 transition-colors"><ChevronLeft className="h-4 w-4 text-slate-600" /></button>
                                    <button onClick={() => cambiarMes(1)} className="p-2 border border-slate-200 rounded-lg hover:bg-slate-50 transition-colors"><ChevronRight className="h-4 w-4 text-slate-600" /></button>
                                </div>
                            </div>
                        </div>
                        <div className="p-4">
                            <div className="grid grid-cols-7 gap-1 mb-2">
                                {["Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb"].map((dia) => (<div key={dia} className="text-center text-xs font-medium text-slate-500 py-2">{dia}</div>))}
                            </div>
                            <div className="grid grid-cols-7 gap-1">
                                {getDiasDelMes().map((dia, index) => (
                                    <div key={index} className={`min-h-[80px] p-1 rounded-lg border transition-all ${dia ? "bg-white hover:border-indigo-300 cursor-pointer" : "bg-transparent border-transparent"} ${dia && tieneCitaEnDia(dia) ? "border-indigo-200 bg-indigo-50/50" : "border-slate-100"}`}>
                                        {dia && (<>
                                            <span className={`text-sm font-medium ${tieneCitaEnDia(dia) ? "text-indigo-600" : "text-slate-600"}`}>{dia}</span>
                                            {tieneCitaEnDia(dia) && (<div className="mt-1 space-y-0.5">
                                                {getCitasDelDia(dia).slice(0, 2).map((cita) => (
                                                    <div
                                                        key={cita.id}
                                                        className="text-[10px] px-1 py-0.5 rounded truncate flex items-center gap-0.5 font-medium"
                                                        style={{
                                                            backgroundColor: `${COLORES_TIPOS_CITA[cita.tipoCitaId || 1]}20`,
                                                            color: COLORES_TIPOS_CITA[cita.tipoCitaId || 1],
                                                            borderLeft: `2px solid ${COLORES_TIPOS_CITA[cita.tipoCitaId || 1]}`
                                                        }}
                                                    >
                                                        {formatHora(cita.fechaHoraInicio)}
                                                    </div>
                                                ))}
                                                {getCitasDelDia(dia).length > 2 && <div className="text-[10px] text-indigo-500 font-medium">+{getCitasDelDia(dia).length - 2} más</div>}
                                            </div>)}
                                        </>)}
                                    </div>
                                ))}
                            </div>
                        </div>
                    </div>
                )}

                {vistaActiva === "lista" && (
                    <div className="space-y-6">
                        {Object.keys(citasPorFecha).length === 0 ? (
                            <div className="bg-white border border-slate-200 rounded-xl shadow-sm">
                                <div className="py-12 px-4">
                                    <div className="flex flex-col items-center text-center gap-4">
                                        <div className="h-16 w-16 rounded-full bg-slate-100 flex items-center justify-center"><Calendar className="h-8 w-8 text-slate-400" /></div>
                                        <div><h3 className="font-semibold text-slate-700">No hay citas programadas</h3><p className="text-sm text-slate-500 mt-1">Tu agenda está vacía por el momento</p></div>
                                    </div>
                                </div>
                            </div>
                        ) : (
                            Object.entries(citasPorFecha).map(([fecha, citasDelDia]) => (
                                <div key={fecha} className="space-y-3">
                                    <div className="flex items-center gap-3">
                                        <div className="h-10 w-10 rounded-xl bg-indigo-100 flex items-center justify-center"><Calendar className="h-5 w-5 text-indigo-600" /></div>
                                        <div><h2 className="text-lg font-semibold text-slate-800 capitalize">{fecha}</h2><p className="text-sm text-slate-500">{citasDelDia.length} {citasDelDia.length === 1 ? "cita" : "citas"}</p></div>
                                    </div>
                                    <div className="grid gap-3 pl-[52px]">
                                        {citasDelDia.map((cita) => (
                                            <div key={cita.id} className="bg-white border border-slate-200 rounded-xl shadow-sm hover:border-indigo-200 hover:shadow-md transition-all duration-200 group">
                                                <div className="p-4">
                                                    <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-4">
                                                        <div className="flex-1 space-y-3">
                                                            <div className="flex items-start gap-3">
                                                                <div className="h-12 w-12 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white font-semibold text-lg shadow-sm">
                                                                    {cita.nombrePaciente?.charAt(0)}
                                                                </div>
                                                                <div>
                                                                    <div className="flex items-center gap-2">
                                                                        <h3 className="font-semibold text-slate-800 group-hover:text-indigo-600 transition-colors">{cita.nombrePaciente}</h3>
                                                                        <span
                                                                            className="px-1.5 py-0.5 rounded-full text-[10px] font-bold flex items-center gap-1"
                                                                            style={{
                                                                                backgroundColor: `${COLORES_TIPOS_CITA[cita.tipoCitaId || 1]}15`,
                                                                                color: COLORES_TIPOS_CITA[cita.tipoCitaId || 1],
                                                                                border: `1px solid ${COLORES_TIPOS_CITA[cita.tipoCitaId || 1]}30`
                                                                            }}
                                                                        >
                                                                            {cita.tipoCitaId === TIPOS_CITA.DIAGNOSTICO ? <Stethoscope className="w-2.5 h-2.5" /> : <Activity className="w-2.5 h-2.5" />}
                                                                            {NOMBRES_TIPOS_CITA[cita.tipoCitaId || 1]}
                                                                        </span>
                                                                    </div>
                                                                    <div className="flex items-center gap-2 text-sm text-slate-500"><FileText className="h-3.5 w-3.5" /><span className="font-mono">{cita.numeroDocumentoPaciente}</span></div>
                                                                </div>
                                                            </div>
                                                            {cita.notas && (<div className="bg-slate-50 rounded-lg p-3 border border-slate-100"><p className="text-sm text-slate-600 leading-relaxed"><span className="font-medium text-slate-700">Notas: </span>{cita.notas}</p></div>)}
                                                        </div>
                                                        <div className="flex sm:flex-col items-center sm:items-end gap-3">
                                                            <div className="flex flex-col items-end gap-2">
                                                                <span className={`${getEstadoColor(cita.estadoCita)} border px-2.5 py-0.5 rounded-full text-xs font-medium`}>
                                                                    {cita.estadoCita}
                                                                </span>
                                                                {cita.estadoCita?.toLowerCase() === "pendiente" && (
                                                                    <div className="flex flex-col gap-1">
                                                                        {/* Botón principal: Iniciar/Registrar Sesión Completa */}
                                                                        <button
                                                                            onClick={() => handleAbrirSesionCompleta(cita)}
                                                                            className="flex items-center gap-1.5 px-3 py-1.5 bg-teal-600 hover:bg-teal-700 text-white rounded-lg text-xs font-semibold shadow-sm transition-all active:scale-95"
                                                                            title="Registrar sesión completa con notas clínicas"
                                                                        >
                                                                            <PlayCircle className="h-3.5 w-3.5" />
                                                                            Iniciar Sesión
                                                                        </button>
                                                                        {/* Botón alternativo: Solo marcar como atendida */}
                                                                        <button
                                                                            onClick={() => handleFinalizarCita(cita.id)}
                                                                            className="flex items-center gap-1.5 px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-600 rounded-lg text-xs font-medium transition-all"
                                                                            title="Marcar solo como atendida sin registrar detalles"
                                                                        >
                                                                            <CheckCircle className="h-3.5 w-3.5" />
                                                                            Solo Atender
                                                                        </button>
                                                                    </div>
                                                                )}
                                                            </div>
                                                            <div className="flex items-center gap-2 bg-indigo-50 px-3 py-2 rounded-lg border border-indigo-100">
                                                                <Clock className="h-4 w-4 text-indigo-500" />
                                                                <div className="text-sm"><span className="font-semibold text-indigo-700">{formatHora(cita.fechaHoraInicio)}</span><span className="text-indigo-400 mx-1">-</span><span className="font-semibold text-indigo-700">{formatHora(cita.fechaHoraFin)}</span></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        ))}
                                    </div>
                                </div>
                            ))
                        )}
                    </div>
                )}

                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div className="border border-amber-200 bg-gradient-to-br from-amber-50 to-orange-50 rounded-xl shadow-sm p-4">
                        <div className="flex items-center gap-3">
                            <div className="h-10 w-10 rounded-xl bg-amber-100 flex items-center justify-center"><Clock className="h-5 w-5 text-amber-600" /></div>
                            <div><p className="text-2xl font-bold text-amber-700">{citas.filter((c) => c.estadoCita?.toLowerCase() === "pendiente").length}</p><p className="text-sm text-amber-600">Pendientes</p></div>
                        </div>
                    </div>
                    <div className="border border-emerald-200 bg-gradient-to-br from-emerald-50 to-green-50 rounded-xl shadow-sm p-4">
                        <div className="flex items-center gap-3">
                            <div className="h-10 w-10 rounded-xl bg-emerald-100 flex items-center justify-center"><User className="h-5 w-5 text-emerald-600" /></div>
                            <div><p className="text-2xl font-bold text-emerald-700">{new Set(citas.map((c) => c.numeroDocumentoPaciente)).size}</p><p className="text-sm text-emerald-600">Pacientes únicos</p></div>
                        </div>
                    </div>
                    <div className="border border-indigo-200 bg-gradient-to-br from-indigo-50 to-purple-50 rounded-xl shadow-sm p-4">
                        <div className="flex items-center gap-3">
                            <div className="h-10 w-10 rounded-xl bg-indigo-100 flex items-center justify-center"><Calendar className="h-5 w-5 text-indigo-600" /></div>
                            <div><p className="text-2xl font-bold text-indigo-700">{Object.keys(citasPorFecha).length}</p><p className="text-sm text-indigo-600">Días con citas</p></div>
                        </div>
                    </div>
                </div>
            </div>

            {/* Modal para Finalizar Sesión Completa */}
            <FinalizarSesionModal
                isOpen={modalSesionOpen}
                onClose={() => setModalSesionOpen(false)}
                cita={citaSeleccionada}
                sesionId={sesionId}
                onSesionFinalizada={handleSesionFinalizada}
            />
        </div>
    )
}
