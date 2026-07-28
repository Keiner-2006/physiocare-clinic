import React, { useState, useEffect } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { recepcionistasService } from "@/services/recepcionistasService";
import { apiJson } from "@/services/api";
import { ArrowLeft, Save, User, Mail, Phone, Calendar, Shield, AlertCircle, IdCard, MapPin, X } from "lucide-react";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import { validatePersonForm } from "@/utils/validations";

export default function RecepcionistaCreatePage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const isEditing = !!id;

    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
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
        generoId: 1,
        fechaNacimiento: "",
        telefono: "",
        correoElectronico: "",
        contactoEmergencia: "",
        estadoCivilId: 1,
        direccion: "",
        rolId: 4, // Recepcionista
    });

    // Cargar datos si es edición
    useEffect(() => {
        const fetchData = async () => {
            if (!id) {
                setLoading(false);
                return;
            }

            try {
                const data = await apiJson(`/api/Recepcionistas`);
                const recepcionista = Array.isArray(data) ? data.find(r => r.id === parseInt(id)) : null;
                if (recepcionista) {
                    setFormData({
                        tipoDocumentoId: recepcionista.tipoDocumentoId || 1,
                        numero_Documento: recepcionista.numero_Documento || "",
                        primer_Nombre: recepcionista.primer_Nombre || "",
                        segundo_Nombre: recepcionista.segundo_Nombre || "",
                        primer_Apellido: recepcionista.primer_Apellido || "",
                        segundo_Apellido: recepcionista.segundo_Apellido || "",
                        telefono: recepcionista.telefono || "",
                        correoElectronico: recepcionista.correoElectronico || "",
                        fechaNacimiento: recepcionista.fechaNacimiento ? recepcionista.fechaNacimiento.split("T")[0] : "",
                        generoId: recepcionista.generoId || 1,
                        estadoCivilId: recepcionista.estadoCivilId || 1,
                        direccion: recepcionista.direccion || "",
                        contactoEmergencia: recepcionista.contactoEmergencia || "",
                        rolId: 4,
                    });
                } else {
                    setError("Recepcionista no encontrado");
                }
            } catch (e) {
                console.error("Error cargando recepcionista:", e);
                setError("Error al cargar los datos del recepcionista");
            } finally {
                setLoading(false);
            }
        };

        fetchData();
    }, [id]);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData((prev) => ({
            ...prev,
            [name]: value,
        }));

        // Limpiar error cuando el usuario empieza a escribir
        if (fieldErrors[name]) {
            setFieldErrors({
                ...fieldErrors,
                [name]: null
            });
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setSaving(true);
        setError(null);
        setIsValidating(true);

        try {
            // Validar formulario completo
            const validationErrors = await validatePersonForm(formData, {
                checkDuplicate: true,
                endpoint: '/api/Recepcionistas',
                isEditing,
                currentId: id
            });

            // Si hay errores, mostrarlos y no enviar
            if (Object.keys(validationErrors).length > 0) {
                setFieldErrors(validationErrors);
                setError("Por favor corrige los errores en el formulario");
                setIsValidating(false);
                setSaving(false);
                return;
            }

            // Convertir IDs a números
            const dataToSend = {
                ...formData,
                tipoDocumentoId: parseInt(formData.tipoDocumentoId),
                generoId: parseInt(formData.generoId) || null,
                estadoCivilId: parseInt(formData.estadoCivilId) || null,
                rolId: 4,
            };

            if (isEditing) {
                await recepcionistasService.update(id, dataToSend);
            } else {
                const recepcionistaCreado = await recepcionistasService.create(dataToSend);

                // Intentar crear usuario silenciosamente (opcional - no bloquea la navegación principal)
                try {
                    if (recepcionistaCreado?.id) {
                        const usuarioData = {
                            email: recepcionistaCreado.correoElectronico || formData.correoElectronico,
                            hashsContraseña: formData.numero_Documento, // Mismo comportamiento de paciente
                            rolId: 4, // Rol de Recepcionista
                            personaId: recepcionistaCreado.id,
                            activo: true,
                        };
                        console.log("Intentando crear Usuario recepcionista:", usuarioData);
                        await apiJson("/api/Usuarios", {
                            method: "POST",
                            body: usuarioData
                        });
                    }
                } catch (userErr) {
                    console.warn("Advertencia: No se pudo habilitar usuario en DB:", userErr.message);
                }
            }

            // Redirigir siempre a la lista al terminar ok
            navigate("/app/recepcionistas");

        } catch (err) {
            console.error("Error guardando:", err);

            if (err.status === 401) {
                setError("Tu sesión expiró o no tienes permisos. Por favor, recarga la página e intenta de nuevo.");
            } else if (err.status === 400) {
                setError(`Error de validación: ${err.message || 'Datos incorrectos'}`);
            } else {
                setError(err.message || "Error al guardar el recepcionista");
            }
        } finally {
            setSaving(false);
            setIsValidating(false);
        }
    };

    const handleCancel = () => {
        navigate("/app/recepcionistas");
    };

    if (loading) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto">
                <div className="flex flex-col md:flex-row md:items-center justify-between gap-6 mb-8">
                    <div className="flex items-center gap-4">
                        <div className="p-3 bg-teal-600 rounded-xl shadow-lg shadow-teal-500/20 text-white">
                            <Shield className="w-8 h-8" />
                        </div>
                        <div>
                            <h2 className="text-2xl font-bold text-slate-800 tracking-tight">
                                {isEditing ? "Editar Recepcionista" : "Nuevo Recepcionista"}
                            </h2>
                            <p className="text-slate-500 text-sm">
                                {isEditing
                                    ? "Actualiza la información del recepcionista"
                                    : "Complete el formulario para registrar un recepcionista"}
                            </p>
                        </div>
                    </div>

                    <div className="flex flex-wrap gap-3">
                        <button
                            className="px-4 py-2.5 rounded-lg bg-white border border-slate-200 text-slate-700 text-sm font-medium hover:bg-slate-50 hover:text-teal-600 transition-all shadow-sm flex items-center gap-2"
                            onClick={handleCancel}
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
                            <IdCard className="w-5 h-5 text-teal-500" />
                            <h3 className="font-semibold text-slate-800">Identificación</h3>
                        </div>

                        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Tipo de documento <span className="text-red-500">*</span></label>
                                <select
                                    name="tipoDocumentoId"
                                    value={formData.tipoDocumentoId}
                                    onChange={handleChange}
                                    className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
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
                                    onChange={handleChange}
                                    placeholder="Ej: 1098765432"
                                    className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-teal-500/20 text-sm placeholder:text-slate-400 ${fieldErrors.numero_Documento
                                        ? 'border-red-300 focus:border-red-500'
                                        : 'border-slate-300 focus:border-teal-500'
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
                            <User className="w-5 h-5 text-teal-500" />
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
                                        onChange={handleChange}
                                        placeholder="Ej: Ana"
                                        className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-teal-500/20 text-sm ${fieldErrors.primer_Nombre
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-teal-500'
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
                                    <label className="text-sm font-medium text-slate-700">Segundo nombre <span className="text-xs text-slate-400 font-normal">(Opcional)</span></label>
                                    <input
                                        type="text"
                                        name="segundo_Nombre"
                                        value={formData.segundo_Nombre}
                                        onChange={handleChange}
                                        placeholder="Ej: María"
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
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
                                        onChange={handleChange}
                                        placeholder="Ej: Pérez"
                                        className={`w-full px-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-teal-500/20 text-sm ${fieldErrors.primer_Apellido
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-teal-500'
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
                                    <label className="text-sm font-medium text-slate-700">Segundo apellido <span className="text-xs text-slate-400 font-normal">(Opcional)</span></label>
                                    <input
                                        type="text"
                                        name="segundo_Apellido"
                                        value={formData.segundo_Apellido}
                                        onChange={handleChange}
                                        placeholder="Ej: Gómez"
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
                                    />
                                </div>
                            </div>

                            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Género</label>
                                    <select
                                        name="generoId"
                                        value={formData.generoId}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
                                    >
                                        <option value="">Selecciona</option>
                                        <option value="1">Masculino</option>
                                        <option value="2">Femenino</option>
                                        <option value="3">Otro</option>
                                    </select>
                                </div>

                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Estado Civil</label>
                                    <select
                                        name="estadoCivilId"
                                        value={formData.estadoCivilId}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-white focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
                                    >
                                        <option value="">Selecciona</option>
                                        <option value="1">Soltero/a</option>
                                        <option value="2">Casado/a</option>
                                        <option value="3">Unión libre</option>
                                    </select>
                                </div>

                                <div className="space-y-2">
                                    <label className="text-sm font-medium text-slate-700">Fecha de nacimiento</label>
                                    <input
                                        type="date"
                                        name="fechaNacimiento"
                                        value={formData.fechaNacimiento}
                                        onChange={handleChange}
                                        className="w-full px-4 py-2.5 rounded-lg border border-slate-300 focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
                                    />
                                </div>
                            </div>
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <Phone className="w-5 h-5 text-teal-500" />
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
                                        className={`w-full pl-9 pr-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-teal-500/20 text-sm ${fieldErrors.telefono
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-teal-500'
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
                                        className={`w-full pl-9 pr-4 py-2.5 rounded-lg border focus:ring-2 focus:ring-teal-500/20 text-sm ${fieldErrors.correoElectronico
                                            ? 'border-red-300 focus:border-red-500'
                                            : 'border-slate-300 focus:border-teal-500'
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
                        </div>
                    </section>

                    <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                        <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                            <MapPin className="w-5 h-5 text-teal-500" />
                            <h3 className="font-semibold text-slate-800">Dirección de Residencia</h3>
                        </div>
                        <div className="p-6">
                            <div className="space-y-2">
                                <label className="text-sm font-medium text-slate-700">Dirección completa</label>
                                <div className="relative">
                                    <MapPin className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                                    <input
                                        type="text"
                                        name="direccion"
                                        value={formData.direccion}
                                        placeholder="Calle 123 #45-67, Barrio, Ciudad"
                                        onChange={handleChange}
                                        className="w-full pl-9 pr-4 py-2.5 rounded-lg border border-slate-300 focus:border-teal-500 focus:ring-2 focus:ring-teal-500/20 text-sm"
                                    />
                                </div>
                            </div>
                        </div>
                    </section>

                    {!isEditing && (
                        <div className="bg-teal-50 border border-teal-200 rounded-xl p-4 flex gap-3">
                            <AlertCircle className="w-5 h-5 text-teal-600 flex-shrink-0 mt-0.5" />
                            <div className="text-sm text-teal-700">
                                <p className="font-medium">Información importante:</p>
                                <p>La contraseña inicial del recepcionista será su número de documento. Podrá cambiarla al iniciar sesión por primera vez.</p>
                            </div>
                        </div>
                    )}

                    <div className="flex flex-col-reverse md:flex-row items-center justify-end gap-4 pt-4 pb-8 border-t border-slate-200/50">
                        <button
                            type="button"
                            className="w-full md:w-auto px-6 py-2.5 rounded-xl border border-slate-300 bg-white text-slate-700 font-medium text-sm hover:bg-slate-50 transition-colors flex items-center justify-center gap-2 shadow-sm"
                            onClick={handleCancel}
                        >
                            <X className="w-4 h-4" /> Cancelar
                        </button>
                        <button
                            type="submit"
                            disabled={isValidating || saving}
                            className="w-full md:w-auto px-8 py-2.5 rounded-xl bg-teal-600 text-white font-bold text-sm hover:bg-teal-700 transition-all shadow-lg shadow-teal-500/30 hover:-translate-y-0.5 flex items-center justify-center gap-2 disabled:opacity-50 disabled:cursor-not-allowed"
                        >
                            {isValidating || saving ? (
                                <>
                                    <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                                    Guardando...
                                </>
                            ) : (
                                <>
                                    <Save className="w-4 h-4" /> {isEditing ? "Actualizar" : "Guardar"} Recepcionista
                                </>
                            )}
                        </button>
                    </div>

                </form>
            </div>
        </div>
    );
}
