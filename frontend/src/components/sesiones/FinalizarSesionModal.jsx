import { useState, useEffect } from "react";
import { sesionesService } from "@/services/sesionesService";
import { recursosService } from "@/services/recursosService";
import { catalogosService } from "@/services/catalogosService";
import {
    X, Save, Package, Activity, Stethoscope, AlertCircle,
    CheckCircle, ChevronDown, ChevronUp, Lightbulb, ClipboardList, FileText
} from "lucide-react";

/**
 * Modal para Finalizar una Sesión de Fisioterapia
 * Permite registrar notas clínicas, progreso, recomendaciones y recursos utilizados
 * Al finalizar, automáticamente actualiza el estado de la cita a "completada"
 */
export default function FinalizarSesionModal({
    isOpen,
    onClose,
    cita,
    sesionId,
    onSesionFinalizada
}) {
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);
    const [guardado, setGuardado] = useState(false);

    // Datos de la sesión
    const [notasSesion, setNotasSesion] = useState("");
    const [progresoRealizado, setProgresoRealizado] = useState("");
    const [recomendaciones, setRecomendaciones] = useState("");
    const [realizada, setRealizada] = useState(true);

    // Códigos de facturación
    const [codigoCie10, setCodigoCie10] = useState("");
    const [codigoProcedimiento, setCodigoProcedimiento] = useState("");
    const [catalogoCIE10, setCatalogoCIE10] = useState([]);
    const [catalogoProcedimientos, setCatalogoProcedimientos] = useState([]);

    // Recursos disponibles
    const [recursosDisponibles, setRecursosDisponibles] = useState([]);
    const [recursosUtilizados, setRecursosUtilizados] = useState([]);

    // Expansión de secciones
    const [seccionRecursosExpandida, setSeccionRecursosExpandida] = useState(false);
    const [seccionNotasExpandida, setSeccionNotasExpandida] = useState(true);

    // Cargar recursos disponibles y catálogos
    useEffect(() => {
        if (isOpen) {
            const cargarData = async () => {
                try {
                    // Cargar recursos disponibles
                    const todosRecursos = await recursosService.getAll();
                    const recursosFiltrados = (todosRecursos || []).filter(r => r.stockActual > 0 || r.cantidadDisponible > 0);
                    setRecursosDisponibles(recursosFiltrados);

                    // Cargar catálogos para códigos
                    const [cie10, proc] = await Promise.all([
                        catalogosService.getCIE10().catch(() => []),
                        catalogosService.getProcedimientos().catch(() => [])
                    ]);
                    setCatalogoCIE10(cie10 || []);
                    setCatalogoProcedimientos(proc || []);
                } catch (e) {
                    console.error("Error cargando datos:", e);
                    // Intentar cargar por separado si falla la carga general
                    try {
                        const [consumibles, equipos] = await Promise.all([
                            recursosService.getConsumibles().catch(() => []),
                            recursosService.getEquipos().catch(() => [])
                        ]);
                        setRecursosDisponibles([
                            ...(consumibles || []).filter(r => r.stockActual > 0),
                            ...(equipos || []).filter(r => r.stockActual > 0)
                        ]);
                    } catch (fallbackError) {
                        console.error("Error en fallback:", fallbackError);
                    }
                }
            };
            cargarData();
        }
    }, [isOpen]);

    // Agregar recurso utilizado
    const agregarRecurso = (recursoId) => {
        const recurso = recursosDisponibles.find(r => r.id === parseInt(recursoId));
        if (!recurso) return;

        const existente = recursosUtilizados.find(r => r.recursoId === recurso.id);
        if (existente) {
            // Incrementar cantidad si es consumible
            const esConsumible = recurso.tipo === 'CONSUMIBLE' || recurso.tipo === 'consumible';
            if (esConsumible) {
                setRecursosUtilizados(prev => prev.map(r =>
                    r.recursoId === recurso.id
                        ? { ...r, cantidad: r.cantidad + 1 }
                        : r
                ));
            }
        } else {
            // Determinar si es consumible para ajustar cantidad inicial
            const esConsumible = recurso.tipo === 'CONSUMIBLE' || recurso.tipo === 'consumible';
            setRecursosUtilizados(prev => [...prev, {
                recursoId: recurso.id,
                nombre: recurso.nombreRecurso,
                cantidad: esConsumible ? 1 : 1,
                tipo: recurso.tipo
            }]);
        }
    };

    // Remover recurso
    const removerRecurso = (recursoId) => {
        setRecursosUtilizados(prev => prev.filter(r => r.recursoId !== recursoId));
    };

    // Actualizar cantidad de un recurso
    const actualizarCantidad = (recursoId, nuevaCantidad) => {
        if (nuevaCantidad < 1) return;
        setRecursosUtilizados(prev => prev.map(r =>
            r.recursoId === recursoId ? { ...r, cantidad: nuevaCantidad } : r
        ));
    };

    // Finalizar sesión
    const handleFinalizarSesion = async () => {
        // Validaciones
        if (!notasSesion.trim()) {
            setError("Las notas de la sesión son obligatorias");
            return;
        }

        setLoading(true);
        setError(null);

        try {
            const datosFinalizacion = {
                notasSesion: notasSesion.trim(),
                progresoRealizado: progresoRealizado.trim(),
                recomendaciones: recomendaciones.trim(),
                realizada: realizada,
                recursosUtilizados: recursosUtilizados.map(r => ({
                    recursoId: r.recursoId,
                    cantidad: r.cantidad
                })),
                // Nuevos campos de códigos
                codigoCie10: codigoCie10 || null,
                codigoProcedimiento: codigoProcedimiento || null
            };

            // Usar el método con códigos (nuevo)
            await sesionesService.finalizeWithCodes(sesionId, datosFinalizacion);

            setGuardado(true);

            // Notificar al padre que la sesión fue finalizada
            if (onSesionFinalizada) {
                onSesionFinalizada(cita?.id);
            }

            // Cerrar modal después de un breve delay
            setTimeout(() => {
                onClose();
                resetForm();
            }, 1500);

        } catch (err) {
            console.error("Error finalizando sesión:", err);
            setError(err.message || "Error al finalizar la sesión. Intente de nuevo.");
        } finally {
            setLoading(false);
        }
    };

    // Reset del formulario
    const resetForm = () => {
        setNotasSesion("");
        setProgresoRealizado("");
        setRecomendaciones("");
        setRealizada(true);
        setRecursosUtilizados([]);
        setCodigoCie10("");
        setCodigoProcedimiento("");
        setError(null);
        setGuardado(false);
    };

    // Cerrar modal
    const handleClose = () => {
        resetForm();
        onClose();
    };

    if (!isOpen) return null;

    return (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-900/60 backdrop-blur-sm">
            <div className="bg-white rounded-2xl shadow-2xl w-full max-w-2xl max-h-[90vh] overflow-hidden flex flex-col">
                {/* Header */}
                <div className="flex items-center justify-between p-6 border-b border-slate-100 bg-gradient-to-r from-teal-500/5 to-emerald-500/5">
                    <div className="flex items-center gap-3">
                        <div className="p-3 bg-teal-100 rounded-xl">
                            <Stethoscope className="w-6 h-6 text-teal-600" />
                        </div>
                        <div>
                            <h2 className="text-xl font-bold text-slate-800">Finalizar Sesión</h2>
                            <p className="text-sm text-slate-500">
                                {cita?.nombrePaciente} • {cita?.fechaHoraInicio && new Date(cita.fechaHoraInicio).toLocaleDateString("es-ES", { weekday: 'short', day: 'numeric', month: 'short' })}
                            </p>
                        </div>
                    </div>
                    <button
                        onClick={handleClose}
                        className="p-2 hover:bg-slate-100 rounded-xl transition-colors"
                    >
                        <X className="w-5 h-5 text-slate-400" />
                    </button>
                </div>

                {/* Contenido */}
                <div className="flex-1 overflow-y-auto p-6 space-y-6">
                    {guardado ? (
                        <div className="flex flex-col items-center justify-center py-12 text-center">
                            <div className="p-4 bg-emerald-100 rounded-full mb-4">
                                <CheckCircle className="w-12 h-12 text-emerald-600" />
                            </div>
                            <h3 className="text-xl font-bold text-slate-800 mb-2">¡Sesión Finalizada!</h3>
                            <p className="text-slate-500">Los datos han sido guardados correctamente.</p>
                            <p className="text-sm text-teal-600 mt-2">La cita ha sido marcada como completada.</p>
                        </div>
                    ) : (
                        <>
                            {/* Estado de la sesión */}
                            <div className="flex items-center gap-3 p-4 bg-slate-50 rounded-xl border border-slate-200">
                                <input
                                    type="checkbox"
                                    id="realizada"
                                    checked={realizada}
                                    onChange={(e) => setRealizada(e.target.checked)}
                                    className="w-5 h-5 rounded text-teal-600 focus:ring-teal-500"
                                />
                                <label htmlFor="realizada" className="text-sm font-medium text-slate-700 cursor-pointer">
                                    Sesión completada (el paciente recibió el tratamiento)
                                </label>
                            </div>

                            {/* Sección de Notas Clínicas (Expandible) */}
                            <div className="border border-slate-200 rounded-xl overflow-hidden">
                                <button
                                    onClick={() => setSeccionNotasExpandida(!seccionNotasExpandida)}
                                    className="w-full flex items-center justify-between p-4 bg-slate-50 hover:bg-slate-100 transition-colors"
                                >
                                    <div className="flex items-center gap-2">
                                        <ClipboardList className="w-5 h-5 text-teal-600" />
                                        <span className="font-semibold text-slate-700">Notas Clínicas</span>
                                        <span className="text-red-500">*</span>
                                    </div>
                                    {seccionNotasExpandida ? (
                                        <ChevronUp className="w-5 h-5 text-slate-400" />
                                    ) : (
                                        <ChevronDown className="w-5 h-5 text-slate-400" />
                                    )}
                                </button>

                                {seccionNotasExpandida && (
                                    <div className="p-4 space-y-4">
                                        {/* Notas de la sesión */}
                                        <div>
                                            <label className="block text-sm font-medium text-slate-700 mb-1">
                                                Evaluación y Tratamiento Realizado
                                            </label>
                                            <textarea
                                                value={notasSesion}
                                                onChange={(e) => setNotasSesion(e.target.value)}
                                                rows={4}
                                                placeholder="Describe la evaluación inicial, hallazgos, técnicas aplicadas, respuesta del paciente..."
                                                className="w-full p-3 border border-slate-200 rounded-xl text-sm focus:ring-2 focus:ring-teal-500 focus:border-transparent outline-none resize-none"
                                            />
                                        </div>

                                        {/* Progreso realizado */}
                                        <div>
                                            <label className="block text-sm font-medium text-slate-700 mb-1">
                                                <Activity className="w-4 h-4 inline mr-1 text-indigo-500" />
                                                Progreso del Paciente
                                            </label>
                                            <textarea
                                                value={progresoRealizado}
                                                onChange={(e) => setProgresoRealizado(e.target.value)}
                                                rows={3}
                                                placeholder="Qué tanto avanzó el paciente respecto al plan de tratamiento..."
                                                className="w-full p-3 border border-slate-200 rounded-xl text-sm focus:ring-2 focus:ring-indigo-500 focus:border-transparent outline-none resize-none"
                                            />
                                        </div>
                                    </div>
                                )}
                            </div>

                            {/* Recomendaciones */}
                            <div>
                                <label className="block text-sm font-medium text-slate-700 mb-1">
                                    <Lightbulb className="w-4 h-4 inline mr-1 text-amber-500" />
                                    Recomendaciones Post-Sesión
                                </label>
                                <textarea
                                    value={recomendaciones}
                                    onChange={(e) => setRecomendaciones(e.target.value)}
                                    rows={3}
                                    placeholder="Ejercicios para casa, cuidados, próximas citas, señales de alerta..."
                                    className="w-full p-3 border border-slate-200 rounded-xl text-sm focus:ring-2 focus:ring-amber-500 focus:border-transparent outline-none resize-none"
                                />
                            </div>

                            {/* Códigos de Facturación */}
                            <div className="border border-slate-200 rounded-xl p-4 bg-slate-50">
                                <h3 className="font-semibold text-slate-700 mb-3 flex items-center gap-2">
                                    <FileText className="w-5 h-5 text-indigo-500" />
                                    Códigos de Registro
                                </h3>

                                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                                    {/* Código CIE-10 */}
                                    <div>
                                        <label className="block text-sm font-medium text-slate-700 mb-1">
                                            Código CIE-10 <span className="text-red-500">*</span>
                                        </label>
                                        <select
                                            value={codigoCie10}
                                            onChange={(e) => setCodigoCie10(e.target.value)}
                                            className="w-full p-2.5 border border-slate-200 rounded-lg text-sm focus:ring-2 focus:ring-indigo-500 outline-none"
                                            required
                                        >
                                            <option value="">Seleccione código...</option>
                                            {catalogoCIE10.map(cod => (
                                                <option key={cod.codigo || cod.id} value={cod.codigo || cod.id}>
                                                    {cod.codigo || cod.id} - {(cod.descripcion || cod.nombre || '').substring(0, 40)}...
                                                </option>
                                            ))}
                                        </select>
                                    </div>

                                    {/* Código de Procedimiento */}
                                    <div>
                                        <label className="block text-sm font-medium text-slate-700 mb-1">
                                            Código de Procedimiento
                                        </label>
                                        <select
                                            value={codigoProcedimiento}
                                            onChange={(e) => setCodigoProcedimiento(e.target.value)}
                                            className="w-full p-2.5 border border-slate-200 rounded-lg text-sm focus:ring-2 focus:ring-indigo-500 outline-none"
                                        >
                                            <option value="">Seleccione procedimiento...</option>
                                            {catalogoProcedimientos.map(cod => (
                                                <option key={cod.codigo || cod.id} value={cod.codigo || cod.id}>
                                                    {cod.codigo || cod.id} - {(cod.nombre || cod.descripcion || '').substring(0, 40)}...
                                                </option>
                                            ))}
                                        </select>
                                    </div>
                                </div>
                            </div>

                            {/* Sección de Recursos (Expandible) */}
                            <div className="border border-slate-200 rounded-xl overflow-hidden">
                                <button
                                    onClick={() => setSeccionRecursosExpandida(!seccionRecursosExpandida)}
                                    className="w-full flex items-center justify-between p-4 bg-slate-50 hover:bg-slate-100 transition-colors"
                                >
                                    <div className="flex items-center gap-2">
                                        <Package className="w-5 h-5 text-amber-600" />
                                        <span className="font-semibold text-slate-700">Recursos Utilizados</span>
                                        <span className="text-xs text-slate-400">(Opcional)</span>
                                    </div>
                                    {seccionRecursosExpandida ? (
                                        <ChevronUp className="w-5 h-5 text-slate-400" />
                                    ) : (
                                        <ChevronDown className="w-5 h-5 text-slate-400" />
                                    )}
                                </button>

                                {seccionRecursosExpandida && (
                                    <div className="p-4 space-y-4">
                                        {/* Selector de recursos */}
                                        <div>
                                            <label className="block text-sm font-medium text-slate-700 mb-1">
                                                Agregar Material/Equipo
                                            </label>
                                            <select
                                                onChange={(e) => {
                                                    if (e.target.value) {
                                                        agregarRecurso(e.target.value);
                                                        e.target.value = "";
                                                    }
                                                }}
                                                className="w-full p-3 border border-slate-200 rounded-xl text-sm focus:ring-2 focus:ring-amber-500 focus:border-transparent outline-none"
                                                defaultValue=""
                                            >
                                                <option value="">Seleccione un recurso...</option>
                                                {recursosDisponibles.map(recurso => {
                                                    const esConsumible = recurso.tipo === 'CONSUMIBLE' || recurso.tipo === 'consumible';
                                                    const icono = esConsumible ? '📦'
                                                        : recurso.tipo === 'CAMILLA' ? '🛏️'
                                                            : recurso.tipo === 'MAQUINA' ? '🔌'
                                                                : recurso.tipo === 'MOBILIARIO' ? '🪑'
                                                                    : recurso.tipo === 'INSTRUMENTO' ? '🎯'
                                                                        : recurso.tipo === 'OTRO' ? '📋'
                                                                            : '⚙️';
                                                    return (
                                                        <option key={recurso.id} value={recurso.id}>
                                                            {icono} {recurso.nombreRecurso}
                                                            {esConsumible && ` (Stock: ${recurso.stockActual || recurso.cantidadDisponible})`}
                                                        </option>
                                                    );
                                                })}
                                            </select>
                                        </div>

                                        {/* Lista de recursos utilizados */}
                                        {recursosUtilizados.length > 0 ? (
                                            <div className="space-y-2">
                                                <p className="text-xs font-medium text-slate-500 uppercase tracking-wider">
                                                    Recursos registrados
                                                </p>
                                                {recursosUtilizados.map((recurso, index) => {
                                                    const esConsumible = recurso.tipo === 'CONSUMIBLE' || recurso.tipo === 'consumible';
                                                    const icono = esConsumible ? '📦'
                                                        : recurso.tipo === 'CAMILLA' ? '🛏️'
                                                            : recurso.tipo === 'MAQUINA' ? '🔌'
                                                                : recurso.tipo === 'MOBILIARIO' ? '🪑'
                                                                    : recurso.tipo === 'INSTRUMENTO' ? '🎯'
                                                                        : recurso.tipo === 'OTRO' ? '📋'
                                                                            : '⚙️';
                                                    return (
                                                        <div
                                                            key={index}
                                                            className="flex items-center justify-between p-3 bg-amber-50 border border-amber-100 rounded-xl"
                                                        >
                                                            <div className="flex items-center gap-2">
                                                                <span className="text-lg">
                                                                    {icono}
                                                                </span>
                                                                <span className="text-sm font-medium text-slate-700">
                                                                    {recurso.nombre}
                                                                </span>
                                                            </div>
                                                            <div className="flex items-center gap-2">
                                                                {esConsumible && (
                                                                    <div className="flex items-center gap-1">
                                                                        <button
                                                                            onClick={() => actualizarCantidad(recurso.recursoId, recurso.cantidad - 1)}
                                                                            className="p-1 hover:bg-amber-100 rounded"
                                                                        >
                                                                            -
                                                                        </button>
                                                                        <span className="text-sm font-medium w-8 text-center">
                                                                            {recurso.cantidad}
                                                                        </span>
                                                                        <button
                                                                            onClick={() => actualizarCantidad(recurso.recursoId, recurso.cantidad + 1)}
                                                                            className="p-1 hover:bg-amber-100 rounded"
                                                                        >
                                                                            +
                                                                        </button>
                                                                    </div>
                                                                )}
                                                                <button
                                                                    onClick={() => removerRecurso(recurso.recursoId)}
                                                                    className="p-1.5 text-red-500 hover:bg-red-50 rounded-lg"
                                                                >
                                                                    <X className="w-4 h-4" />
                                                                </button>
                                                            </div>
                                                        </div>
                                                    );
                                                })}
                                            </div>
                                        ) : (
                                            <p className="text-sm text-slate-400 text-center py-2">
                                                No hay recursos registrados
                                            </p>
                                        )}
                                    </div>
                                )}
                            </div>

                            {/* Error */}
                            {error && (
                                <div className="flex items-center gap-2 p-3 bg-red-50 border border-red-200 rounded-xl text-red-700 text-sm">
                                    <AlertCircle className="w-5 h-5 flex-shrink-0" />
                                    {error}
                                </div>
                            )}
                        </>
                    )}
                </div>

                {/* Footer */}
                {!guardado && (
                    <div className="flex items-center justify-end gap-3 p-6 border-t border-slate-100 bg-slate-50">
                        <button
                            onClick={handleClose}
                            className="px-4 py-2 text-slate-600 hover:bg-slate-100 rounded-xl font-medium text-sm transition-colors"
                        >
                            Cancelar
                        </button>
                        <button
                            onClick={handleFinalizarSesion}
                            disabled={loading}
                            className="px-6 py-2.5 bg-teal-600 hover:bg-teal-700 text-white rounded-xl font-semibold text-sm shadow-lg shadow-teal-600/20 disabled:opacity-50 disabled:cursor-not-allowed transition-all flex items-center gap-2"
                        >
                            {loading ? (
                                <>
                                    <div className="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin" />
                                    Guardando...
                                </>
                            ) : (
                                <>
                                    <Save className="w-4 h-4" />
                                    Finalizar Sesión
                                </>
                            )}
                        </button>
                    </div>
                )}
            </div>
        </div>
    );
}
