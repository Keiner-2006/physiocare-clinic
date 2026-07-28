import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { apiJson } from "@/services/api";
import { useAuth } from "@/hooks/useAuth";
import { puedoCrearPlanes, ROLES } from "@/lib/roles";
import { ClipboardList, Search, User, Settings, Calendar, AlertTriangle, Save, X, Lock, Stethoscope, AlertCircle, Activity, Users } from 'lucide-react';

export default function PlanesPage() {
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
                            No tienes permiso para crear o editar planes de tratamiento.
                            Esta función está reservada para administradores y fisioterapeutas.
                        </p>
                        <button
                            onClick={() => navigate("/app/planes")}
                            className="px-6 py-2.5 bg-teal-600 text-white rounded-lg font-medium hover:bg-teal-700 transition-colors"
                        >
                            Volver a Planes
                        </button>
                    </div>
                </div>
            </div>
        );
    }
    const [TipoTerapia, setTipoTerapia] = useState("");
    const [busqueda, setBusqueda] = useState("");
    const [pacienteBusqueda, setPacienteBusqueda] = useState([]);
    const [fisioterapeutas, setFisioterapeutas] = useState([]);
    const [formData, setFormData] = useState({
        pacienteId: "",
        tiposTerapiaId: "",
        fisioterapeutaResponsableId: "",
        estadoPlanTratamientoId: "",
        sesionesProgramadas: 0,
        frecuenciaSemanal: 0,
        fechaInicio: "",
        fechaFin: "",
        fechaFinalizacion: "",
        esCasoComplejo: false,
        esMultidisciplinario: false,
    });

    // FIX: fetch("https://localhost:7188/api/TiposTerapias") -> apiJson("/api/TiposTerapia")
    useEffect(() => {
        (async () => {
            try {
                const [terapias, fisios] = await Promise.all([
                    apiJson("/api/TiposTerapia"),
                    apiJson("/api/Fisioterapeutas")
                ]);
                setTipoTerapia(terapias);
                setFisioterapeutas(fisios || []);
            } catch (error) {
                console.error("Error fetching datos:", error);
            }
        })();
    }, []);

    const handleSearch = async () => {
        const id = busqueda.trim();
        if (id === "") {
            console.error("Por favor ingrese una cédula o nombre para buscar.");
            return;
        }

        // FIX: Use API instead of localStorage
        try {
            const pacientes = await apiJson("/api/Pacientes");
            const resultado = pacientes.find(paciente => paciente.numero_Documento === id);
            setPacienteBusqueda(resultado ? [resultado] : []);

            if (resultado) {
                setFormData((prevData) => ({
                    ...prevData,
                    pacienteId: resultado.id,
                }));
            } else {
                setFormData((prevData) => ({
                    ...prevData,
                    pacienteId: "",
                }));
            }
        } catch (error) {
            console.error("Error buscando paciente:", error);
        }
    };

    const handleFormChange = (e) => {
        const { name, value, type, checked } = e.target;
        const numericFields = ["sesionesProgramadas", "frecuenciaSemanal", "estadoPlanTratamientoId", "tiposTerapiaId", "fisioterapeutaResponsableId"];

        setFormData((prevData) => ({
            ...prevData,
            [name]: type === 'checkbox'
                ? checked
                : numericFields.includes(name)
                    ? parseInt(value, 10) || (value === "" ? "" : 0)
                    : value
        }));
    };

    const handleSubmit = (e) => {
        e.preventDefault();

        const formatToISO = (dateString) => {
            if (!dateString) return null;
            return dateString + "T00:00:00.000Z";
        };

        const dataToSend = {
            pacienteId: parseInt(formData.pacienteId),
            tiposTerapiaId: parseInt(formData.tiposTerapiaId),
            fisioterapeutaResponsableId: parseInt(formData.fisioterapeutaResponsableId),
            sesionesProgramadas: parseInt(formData.sesionesProgramadas),
            frecuenciaSemanal: parseInt(formData.frecuenciaSemanal),
            fechaInicio: formatToISO(formData.fechaInicio),
            fechaFin: formatToISO(formData.fechaFin),
            esCasoComplejo: formData.esCasoComplejo,
            esMultidisciplinario: formData.esMultidisciplinario,
        };

        apiJson("/api/PlanesTratamiento", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(dataToSend),
        }).then((data) => {
            console.log("Plan creado exitosamente:", data);
            alert("Plan de tratamiento creado con éxito");
            // Limpiar formulario o navegar
        }).catch((error) => {
            console.error("Error al crear el plan tratamiento:", error.message);
            alert("Error al crear el plan: " + error.message);
        });
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto">

                <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 mb-8">
                    <div className="flex items-center gap-3">
                        <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
                            <ClipboardList className="w-8 h-8" />
                        </div>
                        <div>
                            <h2 className="text-2xl font-bold text-slate-800 tracking-tight">Plan de Tratamiento</h2>
                            <p className="text-slate-500 text-sm">Define la estrategia terapéutica para el paciente</p>
                        </div>
                    </div>
                </div>

                <form onSubmit={handleSubmit} className="space-y-6">

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <User className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Información del Paciente</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2 md:col-span-2 lg:col-span-1">
                                <label className="text-sm font-medium text-slate-700">Seleccionar paciente <span className="text-red-500">*</span></label>
                                <div className="flex gap-2">
                                    <div className="relative w-full">
                                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                        <input type="text" name="pacienteID" placeholder="Buscar por cédula..." value={busqueda} onChange={(e) => setBusqueda(e.target.value)} className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all shadow-sm" />
                                    </div>
                                    <button type="button" onClick={handleSearch} className="px-4 py-2.5 bg-slate-800 text-white rounded-lg hover:bg-slate-900 text-sm font-medium transition-colors shadow-md">Buscar</button>
                                </div>
                            </div>

                            <div className="space-y-2 md:col-span-2 lg:col-span-1">
                                <label className="text-sm font-medium text-slate-700">Paciente encontrado</label>
                                <input type="text" disabled value={pacienteBusqueda.length > 0 ? `${pacienteBusqueda[0].primer_Nombre} ${pacienteBusqueda[0].primer_Apellido}` : ""} placeholder="— Esperando búsqueda —" className="w-full pl-4 pr-4 py-2.5 bg-slate-50 text-slate-600 border border-slate-200 rounded-lg text-sm font-medium select-none" />
                            </div>

                            <div className="space-y-2 md:col-span-2">
                                <label className="text-sm font-medium text-slate-700">Tipo de terapia <span className="text-red-500">*</span></label>
                                <div className="relative">
                                    <Stethoscope className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <select name="tiposTerapiaId" value={formData.tiposTerapiaId} onChange={handleFormChange} className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm appearance-none cursor-pointer">
                                        <option value="">Seleccione la modalidad terapéutica...</option>
                                        {Array.isArray(TipoTerapia) && TipoTerapia.map((tipo) => (
                                            <option key={tipo.id} value={tipo.id}>{tipo.nombreTerapia}</option>
                                        ))}
                                    </select>
                                </div>
                            </div>

                            {/* Fisioterapeuta Responsable */}
                            <div className="space-y-2 md:col-span-2">
                                <label className="text-sm font-medium text-slate-700">Fisioterapeuta Responsable <span className="text-red-500">*</span></label>
                                <div className="relative">
                                    <Users className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <select name="fisioterapeutaResponsableId" value={formData.fisioterapeutaResponsableId} onChange={handleFormChange} className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm appearance-none cursor-pointer">
                                        <option value="">Seleccione el fisioterapeuta responsable...</option>
                                        {fisioterapeutas.map((fisio) => (
                                            <option key={fisio.id} value={fisio.id}>
                                                {fisio.primerNombre} {fisio.primerApellido || ''}
                                            </option>
                                        ))}
                                    </select>
                                </div>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Settings className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Configuración del Plan</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-3 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Estado inicial <span className="text-red-500">*</span></label>
                                <select name="estadoPlanTratamientoId" value={formData.estadoPlanTratamientoId} onChange={handleFormChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm">
                                    <option value="">Seleccione...</option>
                                    <option value="1">🟡 Pendiente</option>
                                    <option value="2">🔵 Confirmada</option>
                                    <option value="3">🟢 Realizada</option>
                                    <option value="4">🔴 Cancelada</option>
                                    <option value="5">⚫ No Presentado</option>
                                </select>
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Sesiones programadas <span className="text-red-500">*</span></label>
                                <input type="number" min="1" placeholder="0" name="sesionesProgramadas" value={formData.sesionesProgramadas} onChange={handleFormChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Frecuencia semanal <span className="text-red-500">*</span></label>
                                <div className="relative">
                                    <input type="number" min="1" max="7" placeholder="1-7" name="frecuenciaSemanal" value={formData.frecuenciaSemanal} onChange={handleFormChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                                    <span className="absolute right-4 top-1/2 -translate-y-1/2 text-xs text-slate-400 font-medium">Veces/sem</span>
                                </div>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Calendar className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Cronograma</h3>
                        </div>

                        <div className="p-6 space-y-6">
                            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Fecha Inicio <span className="text-red-500">*</span></label>
                                    <input type="date" name="fechaInicio" value={formData.fechaInicio} onChange={handleFormChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 text-slate-700 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                                </div>

                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Fecha Fin Estimada <span className="text-red-500">*</span></label>
                                    <input type="date" name="fechaFin" value={formData.fechaFin} onChange={handleFormChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 text-slate-700 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                                </div>

                                <div className={`space-y-2 transition-opacity duration-300 ${formData.estadoPlanTratamientoId === '3' ? 'opacity-100' : 'opacity-50 pointer-events-none'}`}>
                                    <label className="text-sm font-medium text-slate-700">Cierre Real <span className="text-xs font-normal text-slate-400">(Solo si finalizado)</span></label>
                                    <input type="date" name="fechaFinalizacion" value={formData.fechaFinalizacion} onChange={handleFormChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 text-slate-700 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm bg-slate-50" />
                                </div>
                            </div>

                            <div className="flex items-start gap-3 p-4 bg-amber-50 border border-amber-100 rounded-xl text-amber-800 text-sm">
                                <AlertTriangle className="w-5 h-5 text-amber-500 flex-shrink-0 mt-0.5" />
                                <div>
                                    <p className="font-semibold">Nota importante sobre el cierre</p>
                                    <p className="text-amber-700/80 mt-1">La fecha de finalización real solo es requerida cuando cambies el estado del plan a "Realizada" o "Finalizado".</p>
                                </div>
                            </div>
                        </div>
                    </section>

                    {/* Características del Plan */}
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Activity className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Características del Tratamiento</h3>
                        </div>
                        <div className="p-6 space-y-3">
                            <label className="flex items-start gap-3 p-4 bg-amber-50 border border-amber-100 rounded-xl cursor-pointer hover:bg-amber-100 transition-colors">
                                <input
                                    type="checkbox"
                                    name="esCasoComplejo"
                                    checked={formData.esCasoComplejo}
                                    onChange={handleFormChange}
                                    className="w-5 h-5 mt-0.5 rounded text-amber-600 focus:ring-amber-500"
                                />
                                <div>
                                    <span className="font-semibold text-amber-800">Caso Complejo</span>
                                    <p className="text-sm text-amber-700 mt-0.5">Requiere atención especial, múltiples especialidades o seguimiento detallado</p>
                                </div>
                            </label>

                            <label className="flex items-start gap-3 p-4 bg-purple-50 border border-purple-100 rounded-xl cursor-pointer hover:bg-purple-100 transition-colors">
                                <input
                                    type="checkbox"
                                    name="esMultidisciplinario"
                                    checked={formData.esMultidisciplinario}
                                    onChange={handleFormChange}
                                    className="w-5 h-5 mt-0.5 rounded text-purple-600 focus:ring-purple-500"
                                />
                                <div>
                                    <span className="font-semibold text-purple-800">Tratamiento Multidisciplinario</span>
                                    <p className="text-sm text-purple-700 mt-0.5">Involucra múltiples especialidades o tipos de terapia combinados</p>
                                </div>
                            </label>
                        </div>
                    </section>

                    <div className="flex flex-col-reverse md:flex-row items-center justify-between gap-6 pt-4 border-t border-slate-200">
                        <div className="flex items-center gap-2 text-slate-400 text-xs">
                            <Lock className="w-3 h-3" />
                            <span>Datos protegidos bajo protocolos de privacidad médica HIPAA/GDPR.</span>
                        </div>

                        <div className="flex gap-3 w-full md:w-auto">
                            <button type="button" className="w-full md:w-auto px-6 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors flex items-center justify-center gap-2"><X className="w-4 h-4" /> Cancelar</button>
                            <button type="submit" className="w-full md:w-auto px-8 py-2.5 rounded-xl bg-indigo-600 text-white font-bold text-sm hover:bg-indigo-700 transition-all shadow-lg shadow-indigo-500/30 hover:-translate-y-0.5 flex items-center justify-center gap-2"><Save className="w-4 h-4" /> Guardar Plan</button>
                        </div>
                    </div>

                </form>
            </div>
        </div>
    );
}
