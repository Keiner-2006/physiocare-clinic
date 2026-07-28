import React, { useState } from "react";
import { apiJson } from "@/services/api";
import { useNavigate, useSearchParams } from "react-router-dom";
import { UserPlus, IdCard, User, Phone, Mail, MapPin, Save, X, AlertCircle, Shield } from "lucide-react";
import { ROLES } from "@/lib/roles";
import { useAuth } from "@/hooks/useAuth";
import { validatePersonForm, validatePhoneFormat, validateEmailFormat, validateNameFormat } from "@/utils/validations";
import EpsSelect from "@/components/ui/EpsSelect";

export default function PacienteCreatePage() {
    const navigate = useNavigate();
    const [searchParams] = useSearchParams();
    const { user } = useAuth();
    const [error, setError] = useState(null);
    const [fieldErrors, setFieldErrors] = useState({});
    const [isValidating, setIsValidating] = useState(false);

    // Determinar el modo según el rol del usuario
    const modo = searchParams.get("modo") ||
        (user?.rolId === ROLES.RECEPCIONISTA ? "recepcionista" : "fisio");

    const esRecepcionista = modo === "recepcionista";

    const [form, setForm] = useState({
        tipoDocumentoId: 1,
        numero_Documento: "",
        primer_Nombre: "",
        segundo_Nombre: "",
        primer_Apellido: "",
        segundo_Apellido: "",
        tipoDeSangreId: 1,
        generoId: 1,
        fechaNacimiento: "",
        telefono: "",
        correoElectronico: "",
        contactoEmergencia: "",
        estadoCivilId: 1,
        direccion: "",
        eps: "",
        nombreSeguro: "",
        tieneSeguro: false,
    });

    const handleChange = (e) => {
        const { name, value } = e.target;
        setForm({
            ...form,
            [name]: value,
        });
        // Limpiar error cuando el usuario empieza a escribir
        if (fieldErrors[name]) {
            setFieldErrors({
                ...fieldErrors,
                [name]: null
            });
        }
    };

    // Helper to safely render error messages (handle objects)
    const renderError = (error) => {
        if (!error) return null;
        if (typeof error === 'string') return error;
        if (typeof error === 'object' && error.nombre) return error.nombre;
        if (typeof error === 'object' && error.message) return error.message;
        return JSON.stringify(error);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError(null);
        setIsValidating(true);

        try {
            // Validar formulario completo
            const validationErrors = await validatePersonForm(form, {
                checkDuplicate: true,
                endpoint: '/api/Pacientes'
            });

            // Si hay errores, mostrarlos y no enviar
            if (Object.keys(validationErrors).length > 0) {
                setFieldErrors(validationErrors);
                setError("Por favor corrige los errores en el formulario");
                setIsValidating(false);
                return;
            }

            // Preparar payload
            const payload = {
                ...form,
                tipoDocumentoId: form.tipoDocumentoId ? parseInt(form.tipoDocumentoId) : null,
                tipoDeSangreId: form.tipoDeSangreId ? parseInt(form.tipoDeSangreId) : null,
                generoId: form.generoId ? parseInt(form.generoId) : null,
                estadoCivilId: form.estadoCivilId ? parseInt(form.estadoCivilId) : null,
                rolId: 2, // Rol de paciente
            };

            // ✅ Crear el paciente
            const resPaciente = await apiJson("/api/Pacientes", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload),
            });

            console.log("✅ Paciente creado:", resPaciente);

            // Navigate back to pacientes list on success
            navigate("/app/pacientes");

        } catch (err) {
            console.error("❌ Error en el registro:", err);
            setError("Error al registrar paciente. Por favor intenta de nuevo.");
        } finally {
            setIsValidating(false);
        }
    };


    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto">

                {/* --- HEADER --- */}
                <div className="flex items-center gap-4 mb-8">
                    <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
                        <UserPlus className="w-8 h-8" />
                    </div>
                    <div>
                        <h2 className="text-2xl font-bold text-slate-800 tracking-tight">
                            Registrar Nuevo Paciente
                        </h2>
                        <p className="text-slate-500 text-sm">
                            Ingresa los datos principales del paciente. Para agregar diagnóstico e historia clínica, usa el botón "Diagnosticar" en la lista de pacientes.
                        </p>
                    </div>
                </div>

                {error && (
                    <div className="mb-6 p-4 bg-red-50 border border-red-200 rounded-lg text-red-600">
                        {error}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-6">

                    {/* --- SECCIÓN 1: IDENTIFICACIÓN --- */}
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <IdCard className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Identificación</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Tipo de documento <span className="text-red-500">*</span></label>
                                <select
                                    name="tipoDocumentoId"
                                    value={form.tipoDocumentoId}
                                    onChange={handleChange}
                                    className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm appearance-none"
                                >
                                    <option value="">Selecciona el tipo...</option>
                                    <option value="1">CC - Cédula de ciudadanía</option>
                                    <option value="2">TI - Tarjeta de identidad</option>
                                    <option value="3">CE - Cédula de extranjería</option>
                                </select>
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Número de documento <span className="text-red-500">*</span></label>
                                <input
                                    type="text"
                                    name="numero_Documento"
                                    value={form.numero_Documento}
                                    onChange={handleChange}
                                    placeholder="Ej: 1098765432"
                                    className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm transition-all placeholder:text-slate-400 ${fieldErrors.numero_Documento
                                        ? 'border-red-300 focus:border-red-500'
                                        : 'border-slate-300 focus:border-indigo-500'
                                        }`}
                                />
                                {fieldErrors.numero_Documento && (
                                    <p className="text-sm text-red-600 flex items-center gap-1">
                                        <AlertCircle className="w-4 h-4" />
                                        {renderError(fieldErrors.numero_Documento)}
                                    </p>
                                )}
                            </div>
                        </div>
                    </section>

                    {/* --- SECCIÓN 2: DATOS PERSONALES --- */}
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <User className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Datos Personales</h3>
                        </div>

                        <div className="p-6 space-y-6">
                            {/* Nombres */}
                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Primer nombre <span className="text-red-500">*</span></label>
                                    <input
                                        type="text"
                                        name="primer_Nombre"
                                        value={form.primer_Nombre}
                                        onChange={handleChange}
                                        placeholder="Ej: María"
                                        className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.primer_Nombre
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                    {fieldErrors.primer_Nombre && (
                                        <p className="text-sm text-red-600 flex items-center gap-1">
                                            <AlertCircle className="w-4 h-4" />
                                            {renderError(fieldErrors.primer_Nombre)}
                                        </p>
                                    )}
                                </div>
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Segundo nombre <span className="text-xs text-slate-400 font-normal">(Opcional)</span></label>
                                    <input
                                        type="text"
                                        name="segundo_Nombre"
                                        value={form.segundo_Nombre}
                                        onChange={handleChange}
                                        placeholder="Ej: Fernanda"
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            </div>

                            {/* Apellidos */}
                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Primer apellido <span className="text-red-500">*</span></label>
                                    <input
                                        type="text"
                                        name="primer_Apellido"
                                        value={form.primer_Apellido}
                                        onChange={handleChange}
                                        placeholder="Ej: López"
                                        className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.primer_Apellido
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                    {fieldErrors.primer_Apellido && (
                                        <p className="text-sm text-red-600 flex items-center gap-1">
                                            <AlertCircle className="w-4 h-4" />
                                            {renderError(fieldErrors.primer_Apellido)}
                                        </p>
                                    )}
                                </div>
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Segundo apellido <span className="text-xs text-slate-400 font-normal">(Opcional)</span></label>
                                    <input
                                        type="text"
                                        name="segundo_Apellido"
                                        value={form.segundo_Apellido}
                                        onChange={handleChange}
                                        placeholder="Ej: García"
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            </div>

                            {/* Detalles Bio */}
                            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Tipo de Sangre</label>
                                    <select
                                        name="tipoDeSangreId"
                                        value={form.tipoDeSangreId}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    >
                                        <option value="">Selecciona</option>
                                        <option value="1">A+</option>
                                        <option value="2">O+</option>
                                        <option value="3">B+</option>
                                        <option value="4">AB+</option>
                                        <option value="5">A-</option>
                                        <option value="6">O-</option>
                                        <option value="7">B-</option>
                                        <option value="8">AB-</option>
                                    </select>
                                </div>

                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Género</label>
                                    <select
                                        name="generoId"
                                        value={form.generoId}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    >
                                        <option value="">Selecciona</option>
                                        <option value="1">Masculino</option>
                                        <option value="2">Femenino</option>
                                        <option value="3">Otro</option>
                                    </select>
                                </div>

                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Fecha de nacimiento</label>
                                    <input
                                        type="date"
                                        name="fechaNacimiento"
                                        value={form.fechaNacimiento}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            </div>
                        </div>
                    </section>

                    {/* --- SECCIÓN 3: CONTACTO Y UBICACIÓN --- */}
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Phone className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Información de Contacto</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Teléfono Móvil</label>
                                <div className="relative">
                                    <Phone className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="text"
                                        name="telefono"
                                        value={form.telefono}
                                        onChange={handleChange}
                                        placeholder="+57 300 000 0000"
                                        className={`w-full pl-9 pr-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.telefono
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                </div>
                                {fieldErrors.telefono && (
                                    <p className="text-sm text-red-600 flex items-center gap-1">
                                        <AlertCircle className="w-4 h-4" />
                                        {renderError(fieldErrors.telefono)}
                                    </p>
                                )}
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Correo Electrónico</label>
                                <div className="relative">
                                    <Mail className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="email"
                                        name="correoElectronico"
                                        value={form.correoElectronico}
                                        onChange={handleChange}
                                        placeholder="nombre@correo.com"
                                        className={`w-full pl-9 pr-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.correoElectronico
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                </div>
                                {fieldErrors.correoElectronico && (
                                    <p className="text-sm text-red-600 flex items-center gap-1">
                                        <AlertCircle className="w-4 h-4" />
                                        {renderError(fieldErrors.correoElectronico)}
                                    </p>
                                )}
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Contacto de Emergencia</label>
                                <input
                                    type="text"
                                    name="contactoEmergencia"
                                    value={form.contactoEmergencia}
                                    onChange={handleChange}
                                    placeholder="Nombre y teléfono del acudiente"
                                    className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                />
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Estado Civil</label>
                                <select
                                    name="estadoCivilId"
                                    value={form.estadoCivilId}
                                    onChange={handleChange}
                                    className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                >
                                    <option value="">Selecciona</option>
                                    <option value="1">Soltero/a</option>
                                    <option value="2">Casado/a</option>
                                    <option value="3">Unión libre</option>
                                </select>
                            </div>

                            {/* Dirección (Full Width) */}
                            <div className="space-y-2 md:col-span-2">
                                <label className="text-sm font-medium text-slate-700">Dirección de Residencia</label>
                                <div className="relative">
                                    <MapPin className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="text"
                                        name="direccion"
                                        value={form.direccion}
                                        onChange={handleChange}
                                        placeholder="Calle 123 # 45 - 67, Barrio, Ciudad"
                                        className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                                <p className="text-xs text-slate-400 pl-1">Incluye detalles como apartamento, torre o interior.</p>
                            </div>
                        </div>
                    </section>

                    {/* --- SECCIÓN 4: INFORMACIÓN DE SEGURO --- */}
                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Shield className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Información de Seguro</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">¿Tiene seguro médico?</label>
                                <div className="flex items-center gap-4 mt-2">
                                    <label className="flex items-center gap-2 cursor-pointer">
                                        <input
                                            type="radio"
                                            name="tieneSeguro"
                                            checked={form.tieneSeguro === true || form.tieneSeguro === "true"}
                                            onChange={() => setForm({ ...form, tieneSeguro: true })}
                                            className="w-4 h-4 text-indigo-600 focus:ring-indigo-500"
                                        />
                                        <span className="text-sm text-slate-700">Sí</span>
                                    </label>
                                    <label className="flex items-center gap-2 cursor-pointer">
                                        <input
                                            type="radio"
                                            name="tieneSeguro"
                                            checked={form.tieneSeguro === false || form.tieneSeguro === "false" || !form.tieneSeguro}
                                            onChange={() => setForm({ ...form, tieneSeguro: false })}
                                            className="w-4 h-4 text-indigo-600 focus:ring-indigo-500"
                                        />
                                        <span className="text-sm text-slate-700">No</span>
                                    </label>
                                </div>
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">EPS / Aseguradora</label>
                                <EpsSelect
                                    name="eps"
                                    value={form.eps || ""}
                                    onChange={handleChange}
                                    disabled={!form.tieneSeguro}
                                />
                            </div>

                            {form.tieneSeguro && (
                                <div className="space-y-2 md:col-span-2">
                                    <label className="text-sm font-medium text-slate-700">Nombre del Plan de Seguro</label>
                                    <input
                                        type="text"
                                        name="nombreSeguro"
                                        value={form.nombreSeguro || ""}
                                        onChange={handleChange}
                                        placeholder="Nombre del plan o cobertura"
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            )}
                        </div>
                    </section>

                    {/* --- FOOTER ACTIONS --- */}
                    <div className="flex flex-col-reverse md:flex-row items-center justify-end gap-4 pt-4 pb-8">
                        <button
                            type="button"
                            className="w-full md:w-auto px-6 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors flex items-center justify-center gap-2 shadow-sm"
                            onClick={() => navigate("/pacientes")}
                        >
                            <X className="w-4 h-4" /> Cancelar
                        </button>
                        <button
                            type="submit"
                            disabled={isValidating}
                            className="w-full md:w-auto px-8 py-2.5 rounded-xl bg-indigo-600 text-white font-bold text-sm hover:bg-indigo-700 transition-all shadow-lg shadow-indigo-500/30 hover:-translate-y-0.5 flex items-center justify-center gap-2 disabled:opacity-50 disabled:cursor-not-allowed"
                        >
                            {isValidating ? (
                                <>
                                    <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                                    Validando...
                                </>
                            ) : (
                                <>
                                    <Save className="w-4 h-4" /> Guardar Paciente
                                </>
                            )}
                        </button>
                    </div>

                </form>
            </div>
        </div>
    );
}
