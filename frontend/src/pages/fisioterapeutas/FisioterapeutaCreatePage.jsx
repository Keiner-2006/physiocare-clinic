import React, { useEffect, useState } from "react";
import { fisioterapeutasService } from "@/services/fisioterapeutasService";
import { useNavigate } from "react-router-dom";
import { UserPlus, ArrowLeft, Upload, IdCard, User, Phone, Mail, MapPin, Award, X, Save, AlertCircle, Shield } from "lucide-react";
import { validatePersonForm } from "@/utils/validations";
import { ROLES } from "@/lib/roles";

export default function FisioterapeutaCreatePage() {
    const navigate = useNavigate();
    const [error, setError] = useState(null);
    const [fieldErrors, setFieldErrors] = useState({});
    const [isValidating, setIsValidating] = useState(false);

    const [formData, setFormData] = useState({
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
        especialidadesIds: [],
        eps: "",
        nombreSeguro: "",
        tieneSeguro: false,
    });

    const [especialidades, setEspecialidades] = useState([]);

    useEffect(() => {
        (async () => {
            try {
                const json = await fisioterapeutasService.getEspecialidades();
                setEspecialidades(json);
            } catch (e) {
                console.error('Error cargando especialidades', e);
            }
        })();
    }, []);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData({ ...formData, [name]: value });
        // Limpiar error cuando el usuario empieza a escribir
        if (fieldErrors[name]) {
            setFieldErrors({
                ...fieldErrors,
                [name]: null
            });
        }
    };

    const toggleEspecialidad = (id) => {
        const especialidadesSeleccionadas = formData.especialidadesIds;
        if (especialidadesSeleccionadas.includes(id)) {
            setFormData({ ...formData, especialidadesIds: especialidadesSeleccionadas.filter((e) => e !== id) });
        } else {
            setFormData({ ...formData, especialidadesIds: [...especialidadesSeleccionadas, id] });
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError(null);
        setIsValidating(true);

        try {
            // Validar formulario completo
            const validationErrors = await validatePersonForm(formData, {
                checkDuplicate: true,
                endpoint: '/api/Fisioterapeutas'
            });

            // Si hay errores, mostrarlos y no enviar
            if (Object.keys(validationErrors).length > 0) {
                setFieldErrors(validationErrors);
                setError("Por favor corrige los errores en el formulario");
                setIsValidating(false);
                return;
            }

            const dataToSubmit = {
                tipoDocumentoId: parseInt(formData.tipoDocumentoId),
                numero_Documento: formData.numero_Documento,
                primer_Nombre: formData.primer_Nombre,
                segundo_Nombre: formData.segundo_Nombre || "",
                primer_Apellido: formData.primer_Apellido,
                segundo_Apellido: formData.segundo_Apellido || "",
                telefono: formData.telefono,
                estadoCivilId: parseInt(formData.estadoCivilId),
                tipoDeSangreId: parseInt(formData.tipoDeSangreId),
                correoElectronico: formData.correoElectronico,
                contactoEmergencia: formData.contactoEmergencia || "",
                fechaNacimiento: formData.fechaNacimiento,
                direccion: formData.direccion || "",
                generoId: parseInt(formData.generoId),
                especialidadesIds: formData.especialidadesIds.map(id => parseInt(id))
            };
            console.log("JSON a enviar al servidor:", JSON.stringify(dataToSubmit, null, 2));

            const fisioterapeutaCreado = await fisioterapeutasService.create(dataToSubmit);

            console.log("Fisioterapeuta creado exitosamente:", fisioterapeutaCreado);

            // Intentar crear usuario (opcional - no bloquea si falla)
            try {
                if (fisioterapeutaCreado?.id) {
                    const usuarioData = {
                        email: fisioterapeutaCreado.correoElectronico || formData.correoElectronico,
                        hashsContraseña: "1",
                        rolId: 3, // Rol de Fisioterapeuta
                        personaId: fisioterapeutaCreado.id,
                        activo: true,
                    };
                    console.log("Intentando crear Usuario:", usuarioData);
                    await fisioterapeutasService.createUsuario(usuarioData);
                    console.log("Usuario creado exitosamente");
                }
            } catch (userErr) {
                console.warn("Advertencia: No se creó usuario:", userErr.message);
                // No fallar aquí - el fisioterapeuta ya se creó
            }

            navigate("/app/fisioterapeutas");

        } catch (err) {
            console.error("Error al crear fisioterapeuta:", {
                message: err.message,
                status: err.status,
                data: err.data
            });

            // No redirigir al login automáticamente, mostrar el error en la página
            if (err.status === 401) {
                setError("Tu sesión expiró o no tienes permisos. Por favor, recarga la página e intenta de nuevo.");
            } else if (err.status === 400) {
                setError(`Error de validación: ${err.message}`);
            } else {
                setError(err.message || "Error al crear el fisioterapeuta. Por favor intenta de nuevo.");
            }
        } finally {
            setIsValidating(false);
        }
    };

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto">

                <div className="flex flex-col md:flex-row md:items-center justify-between gap-6 mb-8">
                    <div className="flex items-center gap-4">
                        <div className="p-3 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
                            <UserPlus className="w-8 h-8" />
                        </div>
                        <div>
                            <h2 className="text-2xl font-bold text-slate-800 tracking-tight">Nuevo Fisioterapeuta</h2>
                            <p className="text-slate-500 text-sm">Complete el formulario para registrar un profesional</p>
                        </div>
                    </div>

                    <div className="flex flex-wrap gap-3">
                        <button
                            className="px-4 py-2.5 rounded-lg bg-white border border-slate-200 text-slate-700 text-sm font-medium hover:bg-slate-50 hover:text-indigo-600 transition-all shadow-sm flex items-center gap-2"
                            onClick={() => navigate("/app/fisioterapeutas")}
                        >
                            <ArrowLeft className="w-4 h-4" /> Volver al listado
                        </button>
                    </div>
                </div>

                {error && (
                    <div className="mb-6 p-4 bg-red-50 border border-red-200 rounded-lg text-red-600">
                        {error}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-6">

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
                                    value={formData.tipoDocumentoId}
                                    onChange={handleChange}
                                    required
                                    className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                >
                                    <option value="">Selecciona...</option>
                                    <option value="1">Cédula de Ciudadanía (CC)</option>
                                    <option value="2">Tarjeta de Identidad (TI)</option>
                                    <option value="3">Cédula de Extranjería (CE)</option>
                                </select>
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Número de documento <span className="text-red-500">*</span></label>
                                <input
                                    type="text"
                                    name="numero_Documento"
                                    value={formData.numero_Documento}
                                    placeholder="Ingresa solo números"
                                    onChange={handleChange}
                                    className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm placeholder:text-slate-400 ${fieldErrors.numero_Documento
                                        ? 'border-red-300 focus:border-red-500'
                                        : 'border-slate-300 focus:border-indigo-500'
                                        }`}
                                />
                                {fieldErrors.numero_Documento && (
                                    <p className="text-sm text-red-600 flex items-center gap-1">
                                        <AlertCircle className="w-4 h-4" />
                                        {fieldErrors.numero_Documento}
                                    </p>
                                )}
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <User className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Datos Personales</h3>
                        </div>

                        <div className="p-6 space-y-6">
                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Primer nombre <span className="text-red-500">*</span></label>
                                    <input
                                        type="text"
                                        name="primer_Nombre"
                                        value={formData.primer_Nombre}
                                        placeholder="Ej: Ana"
                                        onChange={handleChange}
                                        className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.primer_Nombre
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                    {fieldErrors.primer_Nombre && (
                                        <p className="text-sm text-red-600 flex items-center gap-1">
                                            <AlertCircle className="w-4 h-4" />
                                            {fieldErrors.primer_Nombre}
                                        </p>
                                    )}
                                </div>
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Segundo nombre</label>
                                    <input
                                        type="text"
                                        name="segundo_Nombre"
                                        value={formData.segundo_Nombre}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            </div>

                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Primer apellido <span className="text-red-500">*</span></label>
                                    <input
                                        type="text"
                                        name="primer_Apellido"
                                        value={formData.primer_Apellido}
                                        placeholder="Ej: Pérez"
                                        onChange={handleChange}
                                        className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.primer_Apellido
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                    {fieldErrors.primer_Apellido && (
                                        <p className="text-sm text-red-600 flex items-center gap-1">
                                            <AlertCircle className="w-4 h-4" />
                                            {fieldErrors.primer_Apellido}
                                        </p>
                                    )}
                                </div>
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Segundo apellido</label>
                                    <input
                                        type="text"
                                        name="segundo_Apellido"
                                        value={formData.segundo_Apellido}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            </div>

                            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Tipo de sangre</label>
                                    <select name="tipoDeSangreId" value={formData.tipoDeSangreId} onChange={handleChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm">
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
                                    <select name="generoId" value={formData.generoId} onChange={handleChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm">
                                        <option value="">Selecciona...</option>
                                        <option value="1">Masculino</option>
                                        <option value="2">Femenino</option>
                                        <option value="3">Otro</option>
                                    </select>
                                </div>

                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Fecha de nacimiento</label>
                                    <input type="date" name="fechaNacimiento" value={formData.fechaNacimiento} onChange={handleChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                                </div>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Phone className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Información de Contacto</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Teléfono</label>
                                <div className="relative">
                                    <Phone className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="text"
                                        name="telefono"
                                        value={formData.telefono}
                                        placeholder="+57 300 000 0000"
                                        onChange={handleChange}
                                        className={`w-full pl-9 pr-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.telefono
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                </div>
                                {fieldErrors.telefono && (
                                    <p className="text-sm text-red-600 flex items-center gap-1">
                                        <AlertCircle className="w-4 h-4" />
                                        {fieldErrors.telefono}
                                    </p>
                                )}
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Correo electrónico</label>
                                <div className="relative">
                                    <Mail className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="email"
                                        name="correoElectronico"
                                        value={formData.correoElectronico}
                                        placeholder="nombre@correo.com"
                                        onChange={handleChange}
                                        className={`w-full pl-9 pr-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${fieldErrors.correoElectronico
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-indigo-500'
                                            }`}
                                    />
                                </div>
                                {fieldErrors.correoElectronico && (
                                    <p className="text-sm text-red-600 flex items-center gap-1">
                                        <AlertCircle className="w-4 h-4" />
                                        {fieldErrors.correoElectronico}
                                    </p>
                                )}
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Contacto de emergencia</label>
                                <input type="text" name="contactoEmergencia" value={formData.contactoEmergencia} placeholder="Nombre y teléfono del acudiente" onChange={handleChange} className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Estado Civil</label>
                                <select
                                    name="estadoCivilId"
                                    value={formData.estadoCivilId}
                                    onChange={handleChange}
                                    className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                >
                                    <option value="">Selecciona</option>
                                    <option value="1">Soltero/a</option>
                                    <option value="2">Casado/a</option>
                                    <option value="3">Unión libre</option>
                                </select>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <MapPin className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Dirección de Residencia</h3>
                        </div>
                        <div className="p-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Dirección completa</label>
                                <div className="relative">
                                    <MapPin className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input type="text" name="direccion" value={formData.direccion} placeholder="Calle 123 #45-67, Barrio, Ciudad, Departamento" onChange={handleChange} className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm" />
                                </div>
                            </div>
                        </div>
                    </section>

                    {/* --- SECCIÓN: INFORMACIÓN DE SEGURO --- */}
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
                                            checked={formData.tieneSeguro === true || formData.tieneSeguro === "true"}
                                            onChange={() => setFormData({ ...formData, tieneSeguro: true })}
                                            className="w-4 h-4 text-indigo-600 focus:ring-indigo-500"
                                        />
                                        <span className="text-sm text-slate-700">Sí</span>
                                    </label>
                                    <label className="flex items-center gap-2 cursor-pointer">
                                        <input
                                            type="radio"
                                            name="tieneSeguro"
                                            checked={formData.tieneSeguro === false || formData.tieneSeguro === "false" || !formData.tieneSeguro}
                                            onChange={() => setFormData({ ...formData, tieneSeguro: false })}
                                            className="w-4 h-4 text-indigo-600 focus:ring-indigo-500"
                                        />
                                        <span className="text-sm text-slate-700">No</span>
                                    </label>
                                </div>
                            </div>

                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">EPS / Aseguradora</label>
                                <input
                                    type="text"
                                    name="eps"
                                    value={formData.eps || ""}
                                    onChange={handleChange}
                                    placeholder="Nombre de la EPS o aseguradora"
                                    disabled={!formData.tieneSeguro}
                                    className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-indigo-500/20 text-sm ${!formData.tieneSeguro ? 'bg-slate-50 text-slate-400' : 'border-slate-300 focus:border-indigo-500'}`}
                                />
                            </div>

                            {formData.tieneSeguro && (
                                <div className="space-y-2 md:col-span-2">
                                    <label className="text-sm font-medium text-slate-700">Nombre del Plan de Seguro</label>
                                    <input
                                        type="text"
                                        name="nombreSeguro"
                                        value={formData.nombreSeguro || ""}
                                        onChange={handleChange}
                                        placeholder="Nombre del plan o cobertura"
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 text-sm"
                                    />
                                </div>
                            )}
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Award className="w-5 h-5 text-indigo-500" />
                            <h3 className="font-semibold text-slate-800">Especialidades</h3>
                        </div>

                        <div className="p-6">
                            <p className="text-sm text-slate-500 mb-4">Haga clic para seleccionar las áreas de enfoque:</p>

                            <div className="flex flex-wrap gap-2 mb-6">
                                {especialidades.map((esp) => (
                                    <button type="button" key={esp.id} onClick={() => toggleEspecialidad(esp.id)}
                                        className={`px-4 py-1.5 rounded-full text-sm font-medium border transition-all duration-200 select-none ${formData.especialidadesIds.includes(esp.id) ? "bg-indigo-600 text-white border-indigo-600 shadow-md hover:bg-indigo-700" : "bg-white text-slate-600 border-slate-300 hover:border-indigo-400 hover:text-indigo-600"}`}>
                                        {esp.nombreEspecialidad}
                                    </button>
                                ))}
                            </div>

                            {formData.especialidadesIds.length > 0 && (
                                <div className="pt-4 border-t border-slate-100 animate-fade-in">
                                    <p className="text-xs font-bold text-slate-400 uppercase tracking-wider mb-3">Seleccionadas:</p>
                                    <div className="flex flex-wrap gap-2">
                                        {formData.especialidadesIds.map((idSeleccionado) => {
                                            const esp = especialidades.find((e) => e.id === idSeleccionado);
                                            return esp ? (
                                                <span key={esp.id} className="inline-flex items-center gap-2 pl-3 pr-2 py-1 rounded-md text-xs font-bold bg-indigo-50 text-indigo-700 border border-indigo-100">
                                                    {esp.nombreEspecialidad}
                                                    <button type="button" onClick={() => toggleEspecialidad(esp.id)} className="w-4 h-4 flex items-center justify-center rounded-full hover:bg-indigo-200 text-indigo-500 transition-colors"><X className="w-3 h-3" /></button>
                                                </span>
                                            ) : null;
                                        })}
                                    </div>
                                </div>
                            )}
                        </div>
                    </section>

                    <div className="flex flex-col-reverse md:flex-row items-center justify-end gap-4 pt-4 pb-8 border-t border-slate-200/50">
                        <button type="button" className="w-full md:w-auto px-6 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors flex items-center justify-center gap-2 shadow-sm" onClick={() => navigate("/app/fisioterapeutas")}>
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
                                    <Save className="w-4 h-4" /> Guardar Fisioterapeuta
                                </>
                            )}
                        </button>
                    </div>

                </form>
            </div>
        </div>
    );
}
