import { useState, useEffect, useRef } from "react";
import { pagosService, METODOS_PAGO } from "@/services/pagosService";
import { planesService } from "@/services/planesService";
import { apiJson } from "@/services/api";
import {
    DollarSign,
    CreditCard,
    Building,
    Calendar,
    Search,
    Plus,
    CheckCircle,
    AlertCircle,
    TrendingUp,
    Wallet,
    Receipt,
    X,
    User,
    FileText,
    ChevronRight,
} from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import EmptyState from "@/components/ui/EmptyState";

export default function PagosPage() {
    const [pagos, setPagos] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showModal, setShowModal] = useState(false);
    const [saving, setSaving] = useState(false);
    const [success, setSuccess] = useState(null);
    const [error, setError] = useState(null);

    // Estados de filtros de la tabla
    const [searchTerm, setSearchTerm] = useState("");
    const [filtroMetodo, setFiltroMetodo] = useState("todos");

    // --- Estado del flujo del modal ---
    // Paso 1: buscar paciente
    const [busquedaPaciente, setBusquedaPaciente] = useState("");
    const [pacientesSugeridos, setPacientesSugeridos] = useState([]);
    const [buscandoPaciente, setBuscandoPaciente] = useState(false);
    const [pacienteSeleccionado, setPacienteSeleccionado] = useState(null);

    // Paso 2: planes del paciente
    const [planesDelPaciente, setPlanesDelPaciente] = useState([]);
    const [cargandoPlanes, setCargandoPlanes] = useState(false);
    const [planSeleccionado, setPlanSeleccionado] = useState(null);

    // Paso 3: datos de pago
    const [formData, setFormData] = useState({
        monto: "",
        metodoPago: 1,
        nota: "",
    });

    const busquedaTimer = useRef(null);

    const fetchPagos = async () => {
        setLoading(true);
        try {
            setPagos([]);
        } catch (e) {
            console.error("Error cargando pagos:", e);
            setPagos([]);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchPagos();
    }, []);

    // Buscar pacientes con debounce
    useEffect(() => {
        if (busquedaPaciente.trim().length < 2) {
            setPacientesSugeridos([]);
            return;
        }
        clearTimeout(busquedaTimer.current);
        busquedaTimer.current = setTimeout(async () => {
            setBuscandoPaciente(true);
            try {
                const res = await apiJson(`/api/Pacientes?search=${encodeURIComponent(busquedaPaciente)}`);
                // Normalizar: puede venir como array directo o envuelto
                const lista = Array.isArray(res) ? res : (res?.items || res?.data || []);
                setPacientesSugeridos(lista.slice(0, 8));
            } catch (e) {
                console.error("Error buscando pacientes:", e);
                setPacientesSugeridos([]);
            } finally {
                setBuscandoPaciente(false);
            }
        }, 350);
    }, [busquedaPaciente]);

    // Cuando se selecciona un paciente, cargar sus planes de tratamiento
    const seleccionarPaciente = async (paciente) => {
        setPacienteSeleccionado(paciente);
        setPacientesSugeridos([]);
        setBusquedaPaciente("");
        setPlanSeleccionado(null);
        setCargandoPlanes(true);
        try {
            const planes = await planesService.getByPaciente(paciente.id);
            const lista = Array.isArray(planes) ? planes : [];
            setPlanesDelPaciente(lista);
            // Auto-seleccionar el primer plan activo si existe
            const activo = lista.find(p => p.estado === "Activo" || p.estadoPlan === "Activo" || !p.estadoCancelado);
            if (activo) setPlanSeleccionado(activo);
        } catch (e) {
            console.error("Error cargando planes:", e);
            setPlanesDelPaciente([]);
        } finally {
            setCargandoPlanes(false);
        }
    };

    const resetModal = () => {
        setBusquedaPaciente("");
        setPacientesSugeridos([]);
        setPacienteSeleccionado(null);
        setPlanesDelPaciente([]);
        setPlanSeleccionado(null);
        setFormData({ monto: "", metodoPago: 1, nota: "" });
        setError(null);
        setSuccess(null);
    };

    const handleOpenModal = () => {
        resetModal();
        setShowModal(true);
    };

    const handleCloseModal = () => {
        setShowModal(false);
        resetModal();
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData((prev) => ({ ...prev, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!planSeleccionado) {
            setError("Debes seleccionar un plan de tratamiento.");
            return;
        }
        setSaving(true);
        setError(null);
        setSuccess(null);
        try {
            await pagosService.registrarPago(planSeleccionado.id, {
                monto: parseFloat(formData.monto),
                metodoPago: parseInt(formData.metodoPago),
                nota: formData.nota,
            });
            setSuccess("¡Pago registrado exitosamente!");
            await fetchPagos();
            setTimeout(() => {
                handleCloseModal();
            }, 1500);
        } catch (e) {
            console.error("Error registrando pago:", e);
            setError(e.message || "Error al registrar el pago");
        } finally {
            setSaving(false);
        }
    };

    const formatCurrency = (value) =>
        new Intl.NumberFormat("es-CO", { style: "currency", currency: "COP", minimumFractionDigits: 0 }).format(value);

    const formatDate = (dateString) =>
        new Date(dateString).toLocaleDateString("es-CO", {
            year: "numeric", month: "short", day: "numeric",
            hour: "2-digit", minute: "2-digit",
        });

    const getMetodoInfo = (metodo) => {
        const metodoNum = typeof metodo === "string" ? parseInt(metodo) : metodo;
        return METODOS_PAGO[metodoNum] || { nombre: String(metodo), icono: "💰", color: "gray" };
    };

    const pagosFiltrados = pagos.filter((pago) => {
        if (filtroMetodo !== "todos") {
            const metodoNum = typeof pago.metodoPago === "string" ? parseInt(pago.metodoPago) : pago.metodoPago;
            if (metodoNum !== parseInt(filtroMetodo)) return false;
        }
        if (searchTerm) {
            const term = searchTerm.toLowerCase();
            return (
                pago.nota?.toLowerCase().includes(term) ||
                String(pago.planTratamientoId).includes(term)
            );
        }
        return true;
    });

    const totalRecibido = pagos.reduce((sum, p) => sum + (p.monto || 0), 0);
    const pagosEfectivo = pagos.filter(p => (typeof p.metodoPago === "string" ? parseInt(p.metodoPago) : p.metodoPago) === 1).reduce((sum, p) => sum + (p.monto || 0), 0);
    const pagosTarjeta = pagos.filter(p => (typeof p.metodoPago === "string" ? parseInt(p.metodoPago) : p.metodoPago) === 2).reduce((sum, p) => sum + (p.monto || 0), 0);
    const pagosTransferencia = pagos.filter(p => (typeof p.metodoPago === "string" ? parseInt(p.metodoPago) : p.metodoPago) === 3).reduce((sum, p) => sum + (p.monto || 0), 0);

    const nombrePaciente = (p) => {
        if (p.nombreCompleto) return p.nombreCompleto;
        const parts = [p.primer_Nombre, p.segundo_Nombre, p.primer_Apellido, p.segundo_Apellido].filter(Boolean);
        return parts.join(" ") || `Paciente #${p.id}`;
    };

    if (loading) return <LoadingSpinner />;

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-7xl mx-auto space-y-6">

                {/* Header */}
                <div className="bg-gradient-to-r from-emerald-500/10 to-teal-500/10 border border-emerald-100 rounded-xl p-6 shadow-lg backdrop-blur-sm">
                    <div className="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-6">
                        <div className="flex items-center gap-4">
                            <div className="flex h-14 w-14 items-center justify-center rounded-2xl bg-white shadow-sm ring-1 ring-emerald-100">
                                <DollarSign className="h-7 w-7 text-emerald-600" />
                            </div>
                            <div>
                                <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Gestión de Pagos</h1>
                                <p className="text-sm text-slate-500">Registra pagos buscando el paciente y su plan activo</p>
                            </div>
                        </div>
                        <button
                            onClick={handleOpenModal}
                            className="flex items-center gap-2 px-5 py-2.5 rounded-lg bg-emerald-600 text-white text-sm font-medium hover:bg-emerald-700 hover:scale-105 hover:shadow-lg hover:shadow-emerald-500/30 transition-all duration-300"
                        >
                            <Plus className="h-4 w-4" />
                            Registrar Pago
                        </button>
                    </div>
                </div>

                {/* Stats */}
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                    {[
                        { label: "Total Recibido", value: totalRecibido, icon: TrendingUp, color: "emerald" },
                        { label: "En Efectivo", value: pagosEfectivo, icon: Wallet, color: "blue" },
                        { label: "Tarjeta", value: pagosTarjeta, icon: CreditCard, color: "indigo" },
                        { label: "Transferencia", value: pagosTransferencia, icon: Building, color: "purple" },
                    ].map(({ label, value, icon: Icon, color }) => (
                        <div key={label} className="bg-white rounded-xl p-5 shadow-sm border border-slate-200">
                            <div className="flex items-center gap-4">
                                <div className={`p-3 bg-${color}-100 rounded-xl`}>
                                    <Icon className={`h-6 w-6 text-${color}-600`} />
                                </div>
                                <div>
                                    <p className="text-sm text-slate-500">{label}</p>
                                    <p className="text-xl font-bold text-slate-800">{formatCurrency(value)}</p>
                                </div>
                            </div>
                        </div>
                    ))}
                </div>

                {/* Filters */}
                <div className="bg-white rounded-xl p-4 shadow-sm border border-slate-200">
                    <div className="flex flex-col lg:flex-row gap-4">
                        <div className="flex-1 relative">
                            <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-5 h-5 text-slate-400" />
                            <input
                                type="text"
                                placeholder="Buscar por nota o plan..."
                                value={searchTerm}
                                onChange={(e) => setSearchTerm(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-emerald-500 focus:border-emerald-500 outline-none transition-all"
                            />
                        </div>
                        <div className="flex gap-2 flex-wrap">
                            {[["todos", "Todos"], ["1", "Efectivo"], ["2", "Tarjeta"], ["3", "Transferencia"]].map(([val, lbl]) => (
                                <button
                                    key={val}
                                    onClick={() => setFiltroMetodo(val)}
                                    className={`px-4 py-2.5 rounded-lg font-medium transition-all text-sm ${filtroMetodo === val ? "bg-emerald-600 text-white" : "bg-slate-100 text-slate-700 hover:bg-slate-200"}`}
                                >
                                    {lbl}
                                </button>
                            ))}
                        </div>
                    </div>
                </div>

                {/* Table */}
                <div className="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden">
                    {pagosFiltrados.length === 0 ? (
                        <div className="p-12">
                            <EmptyState
                                title="No se encontraron pagos"
                                message={searchTerm ? "Intenta con otros términos de búsqueda." : "No hay pagos registrados aún."}
                            />
                        </div>
                    ) : (
                        <div className="overflow-x-auto">
                            <table className="w-full">
                                <thead>
                                    <tr className="bg-slate-50 border-b border-slate-200">
                                        <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">Fecha</th>
                                        <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">Plan</th>
                                        <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">Monto</th>
                                        <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">Método</th>
                                        <th className="px-6 py-4 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">Nota</th>
                                    </tr>
                                </thead>
                                <tbody className="divide-y divide-slate-100">
                                    {pagosFiltrados.map((pago) => {
                                        const metodoInfo = getMetodoInfo(pago.metodoPago);
                                        return (
                                            <tr key={pago.id} className="hover:bg-slate-50/50 transition-colors">
                                                <td className="px-6 py-4">
                                                    <div className="flex items-center gap-2 text-sm text-slate-600">
                                                        <Calendar className="h-4 w-4 text-slate-400" />
                                                        {formatDate(pago.fechaPago)}
                                                    </div>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <span className="text-sm text-slate-600">Plan #{pago.planTratamientoId}</span>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <p className="text-sm font-bold text-emerald-600">{formatCurrency(pago.monto)}</p>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <span className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium bg-${metodoInfo.color}-100 text-${metodoInfo.color}-700 border border-${metodoInfo.color}-200`}>
                                                        <span>{metodoInfo.icono}</span>
                                                        {metodoInfo.nombre}
                                                    </span>
                                                </td>
                                                <td className="px-6 py-4">
                                                    <p className="text-sm text-slate-500 max-w-[150px] truncate">{pago.nota || "—"}</p>
                                                </td>
                                            </tr>
                                        );
                                    })}
                                </tbody>
                            </table>
                        </div>
                    )}
                </div>
            </div>

            {/* ============================================================
                MODAL REGISTRAR PAGO — Flujo: Paciente → Plan → Pago
            ============================================================ */}
            {showModal && (
                <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 backdrop-blur-sm animate-fade-in p-4">
                    <div className="bg-white rounded-2xl shadow-2xl w-full max-w-lg">

                        {/* Modal Header */}
                        <div className="flex items-center justify-between p-6 border-b border-slate-200">
                            <div>
                                <h2 className="text-xl font-bold text-slate-800">Registrar Pago</h2>
                                <p className="text-sm text-slate-500 mt-0.5">Busca el paciente y selecciona su plan activo</p>
                            </div>
                            <button
                                onClick={handleCloseModal}
                                className="p-2 rounded-lg hover:bg-slate-100 transition-colors"
                            >
                                <X className="h-5 w-5 text-slate-500" />
                            </button>
                        </div>

                        <form onSubmit={handleSubmit} className="p-6 space-y-5">

                            {/* ——— PASO 1: BUSCAR PACIENTE ——— */}
                            <div>
                                <label className="block text-sm font-semibold text-slate-700 mb-2 flex items-center gap-2">
                                    <User className="w-4 h-4 text-emerald-500" />
                                    Buscar Paciente
                                </label>

                                {pacienteSeleccionado ? (
                                    /* Paciente ya seleccionado */
                                    <div className="flex items-center justify-between p-3 bg-emerald-50 border border-emerald-200 rounded-xl">
                                        <div className="flex items-center gap-3">
                                            <div className="h-9 w-9 bg-emerald-600 rounded-full flex items-center justify-center text-white font-bold text-sm">
                                                {pacienteSeleccionado.primer_Nombre?.[0] || "P"}
                                            </div>
                                            <div>
                                                <p className="font-semibold text-slate-800 text-sm">{nombrePaciente(pacienteSeleccionado)}</p>
                                                <p className="text-xs text-slate-500">Doc: {pacienteSeleccionado.numero_Documento}</p>
                                            </div>
                                        </div>
                                        <button
                                            type="button"
                                            onClick={() => {
                                                setPacienteSeleccionado(null);
                                                setPlanesDelPaciente([]);
                                                setPlanSeleccionado(null);
                                            }}
                                            className="text-xs text-emerald-600 hover:text-emerald-800 hover:underline font-medium"
                                        >
                                            Cambiar
                                        </button>
                                    </div>
                                ) : (
                                    /* Buscador */
                                    <div className="relative">
                                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                        <input
                                            type="text"
                                            value={busquedaPaciente}
                                            onChange={(e) => setBusquedaPaciente(e.target.value)}
                                            placeholder="Nombre o número de documento..."
                                            className="w-full pl-9 pr-4 py-2.5 rounded-xl border border-slate-300 text-sm focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 outline-none transition-all"
                                        />
                                        {buscandoPaciente && (
                                            <div className="absolute right-3 top-1/2 -translate-y-1/2">
                                                <div className="w-4 h-4 border-2 border-emerald-500 border-t-transparent rounded-full animate-spin" />
                                            </div>
                                        )}

                                        {/* Dropdown sugerencias */}
                                        {pacientesSugeridos.length > 0 && (
                                            <div className="absolute top-full left-0 right-0 mt-1 bg-white border border-slate-200 rounded-xl shadow-xl z-10 overflow-hidden">
                                                {pacientesSugeridos.map((p) => (
                                                    <button
                                                        key={p.id}
                                                        type="button"
                                                        onClick={() => seleccionarPaciente(p)}
                                                        className="w-full text-left px-4 py-3 hover:bg-emerald-50 transition-colors flex items-center justify-between group"
                                                    >
                                                        <div>
                                                            <p className="text-sm font-medium text-slate-800">{nombrePaciente(p)}</p>
                                                            <p className="text-xs text-slate-500">Doc: {p.numero_Documento}</p>
                                                        </div>
                                                        <ChevronRight className="w-4 h-4 text-slate-300 group-hover:text-emerald-500 transition-colors" />
                                                    </button>
                                                ))}
                                            </div>
                                        )}

                                        {busquedaPaciente.length >= 2 && !buscandoPaciente && pacientesSugeridos.length === 0 && (
                                            <div className="absolute top-full left-0 right-0 mt-1 bg-white border border-slate-200 rounded-xl shadow-xl z-10 p-4 text-center text-sm text-slate-500">
                                                No se encontraron pacientes
                                            </div>
                                        )}
                                    </div>
                                )}
                            </div>

                            {/* ——— PASO 2: PLANES DEL PACIENTE ——— */}
                            {pacienteSeleccionado && (
                                <div>
                                    <label className="block text-sm font-semibold text-slate-700 mb-2 flex items-center gap-2">
                                        <FileText className="w-4 h-4 text-emerald-500" />
                                        Plan de Tratamiento
                                    </label>

                                    {cargandoPlanes ? (
                                        <div className="flex items-center gap-2 text-sm text-slate-500 py-3">
                                            <div className="w-4 h-4 border-2 border-emerald-500 border-t-transparent rounded-full animate-spin" />
                                            Cargando planes...
                                        </div>
                                    ) : planesDelPaciente.length === 0 ? (
                                        <div className="p-3 bg-amber-50 border border-amber-200 rounded-xl text-amber-700 text-sm flex gap-2 items-start">
                                            <AlertCircle className="w-4 h-4 flex-shrink-0 mt-0.5" />
                                            Este paciente no tiene planes de tratamiento activos.
                                        </div>
                                    ) : (
                                        <div className="space-y-2">
                                            {planesDelPaciente.map((plan) => {
                                                const isSelected = planSeleccionado?.id === plan.id;
                                                return (
                                                    <button
                                                        key={plan.id}
                                                        type="button"
                                                        onClick={() => setPlanSeleccionado(plan)}
                                                        className={`w-full text-left p-3 rounded-xl border-2 transition-all ${isSelected
                                                            ? "border-emerald-500 bg-emerald-50"
                                                            : "border-slate-200 hover:border-emerald-300 hover:bg-slate-50"
                                                            }`}
                                                    >
                                                        <div className="flex items-center justify-between">
                                                            <div>
                                                                <p className="text-sm font-semibold text-slate-800">
                                                                    Plan #{plan.id} — {plan.tipoPlan || plan.nombre || "Tratamiento"}
                                                                </p>
                                                                <p className="text-xs text-slate-500 mt-0.5">
                                                                    Valor: {formatCurrency(plan.valorTotal || plan.precio || 0)}
                                                                    {plan.sesionesTotales ? ` · ${plan.sesionesTotales} sesiones` : ""}
                                                                </p>
                                                            </div>
                                                            {isSelected && <CheckCircle className="w-5 h-5 text-emerald-500 flex-shrink-0" />}
                                                        </div>
                                                    </button>
                                                );
                                            })}
                                        </div>
                                    )}
                                </div>
                            )}

                            {/* ——— PASO 3: DETALLES DEL PAGO ——— */}
                            {planSeleccionado && (
                                <>
                                    {/* Monto */}
                                    <div>
                                        <label className="block text-sm font-semibold text-slate-700 mb-2">
                                            Monto a Pagar *
                                        </label>
                                        <div className="relative">
                                            <span className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 font-medium">$</span>
                                            <input
                                                type="number"
                                                name="monto"
                                                value={formData.monto}
                                                onChange={handleChange}
                                                required
                                                min="1"
                                                step="100"
                                                placeholder="0"
                                                className="w-full pl-8 pr-4 py-2.5 rounded-xl border border-slate-300 text-sm focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 outline-none transition-all"
                                            />
                                        </div>
                                        {planSeleccionado.valorTotal && (
                                            <p className="text-xs text-slate-400 mt-1">
                                                Valor total del plan: {formatCurrency(planSeleccionado.valorTotal)}
                                            </p>
                                        )}
                                    </div>

                                    {/* Método de Pago */}
                                    <div>
                                        <label className="block text-sm font-semibold text-slate-700 mb-2">
                                            Método de Pago *
                                        </label>
                                        <div className="grid grid-cols-3 gap-2">
                                            {Object.entries(METODOS_PAGO).map(([key, value]) => (
                                                <button
                                                    key={key}
                                                    type="button"
                                                    onClick={() => setFormData((prev) => ({ ...prev, metodoPago: parseInt(key) }))}
                                                    className={`p-3 rounded-xl border-2 transition-all flex flex-col items-center gap-1 ${formData.metodoPago === parseInt(key)
                                                        ? "border-emerald-500 bg-emerald-50"
                                                        : "border-slate-200 hover:border-slate-300"
                                                        }`}
                                                >
                                                    <span className="text-xl">{value.icono}</span>
                                                    <span className="text-xs font-medium text-slate-700">{value.nombre}</span>
                                                </button>
                                            ))}
                                        </div>
                                    </div>

                                    {/* Nota */}
                                    <div>
                                        <label className="block text-sm font-semibold text-slate-700 mb-2">
                                            Nota (opcional)
                                        </label>
                                        <textarea
                                            name="nota"
                                            value={formData.nota}
                                            onChange={handleChange}
                                            rows={2}
                                            placeholder="Ej: Pago parcial, primera cuota..."
                                            className="w-full px-4 py-2.5 rounded-xl border border-slate-300 text-sm focus:border-emerald-500 focus:ring-2 focus:ring-emerald-500/20 outline-none transition-all resize-none"
                                        />
                                    </div>
                                </>
                            )}

                            {/* Mensajes */}
                            {error && (
                                <div className="p-3 bg-red-50 border border-red-200 rounded-xl text-red-600 text-sm flex gap-2 items-start">
                                    <AlertCircle className="w-4 h-4 flex-shrink-0 mt-0.5" />
                                    {error}
                                </div>
                            )}
                            {success && (
                                <div className="p-3 bg-green-50 border border-green-200 rounded-xl text-green-600 text-sm flex items-center gap-2">
                                    <CheckCircle className="h-4 w-4" />
                                    {success}
                                </div>
                            )}

                            {/* Actions */}
                            <div className="flex gap-3 pt-2">
                                <button
                                    type="button"
                                    onClick={handleCloseModal}
                                    className="flex-1 px-4 py-2.5 rounded-xl border border-slate-300 text-slate-700 font-medium hover:bg-slate-50 transition-colors"
                                >
                                    Cancelar
                                </button>
                                <button
                                    type="submit"
                                    disabled={saving || !planSeleccionado}
                                    className="flex-1 px-4 py-2.5 rounded-xl bg-emerald-600 text-white font-medium hover:bg-emerald-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
                                >
                                    {saving ? (
                                        <>
                                            <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                                            Guardando...
                                        </>
                                    ) : (
                                        <>
                                            <Receipt className="h-4 w-4" />
                                            Registrar Pago
                                        </>
                                    )}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
}
