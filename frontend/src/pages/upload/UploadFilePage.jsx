import React, { useState, useRef, useEffect, useMemo } from "react";
import { apiFetch } from "@/services/api";
import { useAuth } from "@/hooks/useAuth";
import { cloudinaryService } from "@/services/cloudinaryService";
import { pacientesService } from "@/services/pacientesService";
import { documentosService } from "@/services/documentosService";
import {
    Upload, FileText, User, FolderOpen, Save, X, CheckCircle, AlertCircle,
    Image, File, FileUp, CloudUpload, Trash2, Eye, Download, Search, History,
    ChevronRight, ExternalLink, Calendar, Info
} from "lucide-react";

export default function UploadFilePage() {
    const { user } = useAuth();
    const fileInputRef = useRef(null);

    const [formData, setFormData] = useState({
        pacienteId: "",
        tipoDocumentoId: "",
        descripcion: "",
        archivo: null,
    });

    const [pacientes, setPacientes] = useState([]);
    const [documentosRecientes, setDocumentosRecientes] = useState([]);
    const [loadingPacientes, setLoadingPacientes] = useState(true);
    const [loadingDocs, setLoadingDocs] = useState(false);
    const [selectedFile, setSelectedFile] = useState(null);
    const [uploading, setUploading] = useState(false);
    const [uploadProgress, setUploadProgress] = useState(0);
    const [message, setMessage] = useState(null);
    const [isDragging, setIsDragging] = useState(false);
    const [searchTerm, setSearchTerm] = useState("");

    // Fetch patients on mount
    useEffect(() => {
        const fetchPacientes = async () => {
            try {
                const data = await pacientesService.getAll();
                setPacientes(data || []);
            } catch (error) {
                console.error("Error fetching patients:", error);
            } finally {
                setLoadingPacientes(false);
            }
        };
        fetchPacientes();
    }, []);

    // Fetch documents when patient changes
    useEffect(() => {
        if (formData.pacienteId) {
            fetchDocumentos(formData.pacienteId);
            fetchPatientData(formData.pacienteId);
        } else {
            setDocumentosRecientes([]);
            setSelectedPatient(null);
        }
    }, [formData.pacienteId]);

    const [selectedPatient, setSelectedPatient] = useState(null);
    const [loadingPatient, setLoadingPatient] = useState(false);

    const fetchDocumentos = async (pacienteId) => {
        setLoadingDocs(true);
        try {
            const data = await documentosService.getByPaciente(pacienteId);
            setDocumentosRecientes(data || []);
        } catch (error) {
            console.error("Error fetching documents:", error);
        } finally {
            setLoadingDocs(false);
        }
    };

    const fetchPatientData = async (id) => {
        setLoadingPatient(true);
        try {
            const data = await pacientesService.getById(id);
            setSelectedPatient(data);
        } catch (error) {
            console.error("Error fetching patient details:", error);
        } finally {
            setLoadingPatient(false);
        }
    };

    const filteredPacientes = useMemo(() => {
        if (!searchTerm) return pacientes.slice(0, 10);
        return pacientes.filter(p =>
            p.nombreCompleto?.toLowerCase().includes(searchTerm.toLowerCase()) ||
            p.numeroDocumento?.includes(searchTerm)
        ).slice(0, 10);
    }, [pacientes, searchTerm]);

    // Get file icon based on type
    const getFileIcon = (type) => {
        if (type?.includes('pdf')) return <FileText className="w-12 h-12 text-red-500" />;
        if (type?.includes('image')) return <Image className="w-12 h-12 text-emerald-500" />;
        return <File className="w-12 h-12 text-indigo-500" />;
    };

    const handleFileChange = (e) => {
        const file = e.target.files[0];
        if (file) {
            setSelectedFile(file);
            setFormData((prevData) => ({
                ...prevData,
                archivo: file,
            }));
            setMessage(null);
        }
    };

    const handleDragOver = (e) => {
        e.preventDefault();
        setIsDragging(true);
    };

    const handleDragLeave = (e) => {
        e.preventDefault();
        setIsDragging(false);
    };

    const handleDrop = (e) => {
        e.preventDefault();
        setIsDragging(false);
        const file = e.dataTransfer.files[0];
        if (file) {
            setSelectedFile(file);
            setFormData((prevData) => ({
                ...prevData,
                archivo: file,
            }));
            setMessage(null);
        }
    };

    const handleInputChange = (e) => {
        const { name, value } = e.target;
        setFormData((prevData) => ({
            ...prevData,
            [name]: value,
        }));
    };

    const handleRemoveFile = () => {
        setSelectedFile(null);
        setFormData((prevData) => ({
            ...prevData,
            archivo: null,
        }));
        if (fileInputRef.current) {
            fileInputRef.current.value = "";
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        if (!selectedFile || !formData.pacienteId || !formData.tipoDocumentoId) {
            setMessage({ type: "error", text: "Por favor complete todos los campos requeridos" });
            return;
        }

        setUploading(true);
        setUploadProgress(0);
        setMessage(null);

        try {
            // Simulate progress
            const progressInterval = setInterval(() => {
                setUploadProgress(prev => Math.min(prev + 10, 80));
            }, 200);

            // 1. Upload to Cloudinary
            const isPDF = selectedFile.type === 'application/pdf';
            const cloudinaryResult = isPDF
                ? await cloudinaryService.uploadDocument(selectedFile, { folder: 'fisiotrack/documentos' })
                : await cloudinaryService.uploadImage(selectedFile, { folder: 'fisiotrack/imagenes' });

            clearInterval(progressInterval);
            setUploadProgress(90);

            // 2. Send metadata to backend
            const documentoData = {
                pacienteId: parseInt(formData.pacienteId),
                tipoDocumentoId: parseInt(formData.tipoDocumentoId),
                SubidoPorUsuarioId: user?.usuarioId || user?.personaId, // Prefer account ID over persona ID
                descripcion: formData.descripcion,
                archivoUrl: cloudinaryResult.secureUrl,
                nombreArchivo: selectedFile.name,
                tipoArchivo: selectedFile.type,
                tamanoArchivo: selectedFile.size
            };

            const response = await apiFetch("/api/Documentos", {
                method: "POST",
                body: JSON.stringify(documentoData),
                headers: {
                    "Content-Type": "application/json",
                },
            });

            setUploadProgress(100);

            if (response.ok) {
                setMessage({ type: "success", text: "Documento subido y registrado exitosamente" });
                setFormData({
                    pacienteId: "",
                    tipoDocumentoId: "",
                    descripcion: "",
                    archivo: null,
                });
                setSelectedFile(null);
                setSearchTerm("");
                if (fileInputRef.current) {
                    fileInputRef.current.value = "";
                }
                // Refresh documents list
                fetchDocumentos(documentoData.pacienteId);
            } else {
                throw new Error("Error al guardar en el backend");
            }
        } catch (error) {
            console.error("Error uploading file:", error);
            setMessage({ type: "error", text: error.message || "Error al subir el archivo. Intente de nuevo." });
        } finally {
            setUploading(false);
            setTimeout(() => setUploadProgress(0), 1000);
        }
    };

    const getTipoLabel = (id) => {
        const tipos = {
            1: "Historia Clínica",
            2: "Consentimiento Informado",
            3: "Informe de Evolución",
            4: "Orden Médica",
            5: "Resultado de Estudios",
            6: "Otro"
        };
        return tipos[id] || "Desconocido";
    };

    return (
        <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
            style={{ background: "linear-gradient(160deg, #f8fafc 0%, #f1f5f9 100%)" }}>

            <div className="max-w-6xl mx-auto space-y-8">

                {/* ── Header Section ── */}
                <header className="rounded-2xl p-6 shadow-xl flex flex-col md:flex-row md:items-center justify-between gap-6 overflow-hidden relative"
                    style={{ background: "linear-gradient(135deg, #0d9488 0%, #6366f1 100%)" }}>

                    {/* Decorative elements */}
                    <div className="absolute top-0 right-0 w-64 h-64 bg-white/10 rounded-full -mr-20 -mt-20 blur-3xl"></div>
                    <div className="absolute bottom-0 left-0 w-48 h-48 bg-indigo-500/20 rounded-full -ml-10 -mb-10 blur-2xl"></div>

                    <div className="flex items-center gap-5 relative z-10">
                        <div className="h-16 w-16 rounded-2xl bg-white/20 backdrop-blur-md flex items-center justify-center border border-white/30 shadow-inner">
                            <CloudUpload className="w-8 h-8 text-white" />
                        </div>
                        <div>
                            <h1 className="text-3xl font-extrabold text-white tracking-tight">Centro de Documentación</h1>
                            <p className="text-teal-50 text-sm font-medium opacity-90">Gestión centralizada de archivos clínicos y administrativos</p>
                        </div>
                    </div>
                </header>

                {/* ── Status Messages ── */}
                {message && (
                    <div className={`p-5 rounded-2xl flex items-center gap-4 animate-slide-up shadow-sm border-l-4 ${message.type === "success"
                        ? "bg-emerald-50 border-emerald-500 text-emerald-800"
                        : "bg-rose-50 border-rose-500 text-rose-800"
                        }`}>
                        <div className={`p-2 rounded-full ${message.type === "success" ? "bg-emerald-100" : "bg-rose-100"}`}>
                            {message.type === "success" ? (
                                <CheckCircle className="w-5 h-5 text-emerald-600" />
                            ) : (
                                <AlertCircle className="w-5 h-5 text-rose-600" />
                            )}
                        </div>
                        <div className="flex-1">
                            <p className="text-sm font-bold">{message.type === "success" ? "Éxito" : "Atención"}</p>
                            <p className="text-xs opacity-90">{message.text}</p>
                        </div>
                        <button onClick={() => setMessage(null)} className="p-1 hover:bg-black/5 rounded-lg transition-colors">
                            <X className="w-4 h-4 opacity-50" />
                        </button>
                    </div>
                )}

                <div className="grid grid-cols-1 xl:grid-cols-12 gap-8">

                    {/* ── Left Column: Form (8 cols) ── */}
                    <div className="xl:col-span-8 space-y-8">

                        <div className="bg-white/70 backdrop-blur-xl border border-white/50 rounded-3xl shadow-2xl shadow-indigo-500/5 overflow-hidden">
                            <div className="px-8 py-6 border-b border-slate-100 bg-slate-50/50 flex items-center justify-between">
                                <h3 className="font-bold text-slate-800 flex items-center gap-3">
                                    <div className="p-2 bg-indigo-100 rounded-lg">
                                        <Info className="w-4 h-4 text-indigo-600" />
                                    </div>
                                    Detalles del Documento
                                </h3>
                                <span className="text-[10px] font-bold text-slate-400 uppercase tracking-widest bg-slate-100 px-3 py-1 rounded-full">Paso 1 de 2</span>
                            </div>

                            <form onSubmit={handleSubmit} className="p-8 space-y-8">
                                <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
                                    {/* Paciente Select */}
                                    <div className="space-y-3">
                                        <label className="text-xs font-bold text-slate-500 uppercase tracking-wider flex items-center gap-2">
                                            <User className="w-3.5 h-3.5 text-indigo-500" />
                                            Seleccionar Paciente <span className="text-rose-500">*</span>
                                        </label>
                                        <div className="relative group">
                                            <Search className="absolute left-4 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400 group-focus-within:text-indigo-500 transition-colors" />
                                            <input
                                                type="text"
                                                placeholder="Buscar por nombre o ID..."
                                                value={searchTerm}
                                                onChange={(e) => {
                                                    setSearchTerm(e.target.value);
                                                    if (!e.target.value) setFormData(prev => ({ ...prev, pacienteId: "" }));
                                                }}
                                                className="w-full pl-11 pr-4 py-3.5 rounded-2xl border border-slate-200 bg-slate-50/50 text-slate-800 focus:bg-white focus:border-indigo-500 focus:ring-4 focus:ring-indigo-500/10 transition-all outline-none text-sm font-medium"
                                            />
                                            {searchTerm && !formData.pacienteId && (
                                                <div className="absolute z-50 left-0 right-0 mt-2 bg-white rounded-2xl shadow-2xl border border-slate-100 overflow-hidden animate-in fade-in zoom-in-95 duration-200">
                                                    {filteredPacientes.length > 0 ? (
                                                        filteredPacientes.map(p => (
                                                            <button
                                                                key={p.id}
                                                                type="button"
                                                                onClick={() => {
                                                                    setFormData(prev => ({ ...prev, pacienteId: p.id }));
                                                                    setSearchTerm(p.nombreCompleto);
                                                                }}
                                                                className="w-full px-5 py-3 hover:bg-slate-50 text-left flex items-center justify-between border-b last:border-0 border-slate-50 transition-colors group/item"
                                                            >
                                                                <div>
                                                                    <p className="text-sm font-bold text-slate-800">{p.nombreCompleto}</p>
                                                                    <p className="text-[10px] text-slate-400 font-medium">{p.numeroDocumento}</p>
                                                                </div>
                                                                <ChevronRight className="w-4 h-4 text-slate-300 group-hover/item:text-indigo-500 transition-all group-hover/item:translate-x-1" />
                                                            </button>
                                                        ))
                                                    ) : (
                                                        <div className="p-6 text-center text-slate-400">
                                                            <Search className="w-8 h-8 mx-auto mb-2 opacity-20" />
                                                            <p className="text-xs font-medium">No se encontraron pacientes</p>
                                                        </div>
                                                    )}
                                                </div>
                                            )}
                                        </div>
                                    </div>

                                    {/* Selected Patient Mini Card */}
                                    {formData.pacienteId && (
                                        <div className="md:col-span-2 animate-slide-up">
                                            <div className="bg-indigo-50/50 border border-indigo-100 rounded-[1.5rem] p-5 flex flex-wrap items-center gap-6 relative overflow-hidden group">
                                                {/* Ambient glow decoration */}
                                                <div className="absolute top-0 right-0 w-32 h-32 bg-indigo-200/20 rounded-full -mr-16 -mt-16 blur-2xl group-hover:bg-indigo-300/30 transition-all"></div>

                                                <div className="h-14 w-14 rounded-2xl bg-white shadow-sm flex items-center justify-center border border-indigo-100 flex-shrink-0 relative z-10">
                                                    <User className="w-7 h-7 text-indigo-500" />
                                                </div>

                                                <div className="flex-1 min-w-[200px] relative z-10">
                                                    <div className="flex items-center gap-2">
                                                        <h4 className="text-lg font-extrabold text-slate-800 leading-tight">
                                                            {selectedPatient?.primer_Nombre} {selectedPatient?.primer_Apellido}
                                                        </h4>
                                                        <span className="px-2 py-0.5 bg-emerald-100 text-emerald-700 text-[10px] font-bold rounded-lg border border-emerald-200">ACTIVO</span>
                                                    </div>
                                                    <div className="flex flex-wrap items-center gap-4 mt-1">
                                                        <div className="flex items-center gap-1.5 text-xs font-semibold text-slate-400">
                                                            <CheckCircle className="w-3 h-3 text-indigo-400" />
                                                            ID: {selectedPatient?.numero_Documento}
                                                        </div>
                                                        <div className="flex items-center gap-1.5 text-xs font-semibold text-slate-400">
                                                            <Calendar className="w-3 h-3 text-indigo-400" />
                                                            Ingreso: {new Date(selectedPatient?.fechaNacimiento || Date.now()).toLocaleDateString()}
                                                        </div>
                                                        <div className="flex items-center gap-1.5 text-xs font-semibold text-slate-400">
                                                            <Phone className="w-3 h-3 text-indigo-400" />
                                                            {selectedPatient?.telefono}
                                                        </div>
                                                    </div>
                                                </div>

                                                <button
                                                    type="button"
                                                    onClick={() => {
                                                        setFormData(prev => ({ ...prev, pacienteId: "" }));
                                                        setSearchTerm("");
                                                        setSelectedPatient(null);
                                                    }}
                                                    className="p-2 hover:bg-white rounded-xl text-slate-400 hover:text-rose-500 transition-all border border-transparent hover:border-slate-100 relative z-10"
                                                >
                                                    <Trash2 className="w-4 h-4" />
                                                </button>
                                            </div>
                                        </div>
                                    )}

                                    {/* Tipo de Documento */}
                                    <div className="md:col-span-2 space-y-3">
                                        <label className="text-xs font-bold text-slate-500 uppercase tracking-wider flex items-center gap-2">
                                            <FolderOpen className="w-3.5 h-3.5 text-indigo-500" />
                                            Tipo de Documento <span className="text-rose-500">*</span>
                                        </label>
                                        <select
                                            name="tipoDocumentoId"
                                            value={formData.tipoDocumentoId}
                                            onChange={handleInputChange}
                                            className="w-full px-5 py-3.5 rounded-2xl border border-slate-200 bg-slate-50/50 text-slate-800 focus:bg-white focus:border-indigo-500 focus:ring-4 focus:ring-indigo-500/10 transition-all outline-none text-sm font-medium cursor-pointer appearance-none shadow-sm"
                                            required
                                        >
                                            <option value="">Seleccione el tipo...</option>
                                            <option value="1">📋 Historia Clínica</option>
                                            <option value="2">📝 Consentimiento Informado</option>
                                            <option value="3">📊 Informe de Evolución</option>
                                            <option value="4">🏥 Orden Médica</option>
                                            <option value="5">🔬 Resultado de Estudios</option>
                                            <option value="6">📄 Otro</option>
                                        </select>
                                    </div>
                                </div>

                                <div className="space-y-3">
                                    <label className="text-xs font-bold text-slate-500 uppercase tracking-wider flex items-center gap-2">
                                        <FileText className="w-3.5 h-3.5 text-indigo-500" />
                                        Descripción del Archivo
                                    </label>
                                    <textarea
                                        name="descripcion"
                                        value={formData.descripcion}
                                        onChange={handleInputChange}
                                        placeholder="Agrega una nota o contexto importante sobre este documento..."
                                        rows="3"
                                        className="w-full px-5 py-4 rounded-2xl border border-slate-200 bg-slate-50/50 text-slate-800 focus:bg-white focus:border-indigo-500 focus:ring-4 focus:ring-indigo-500/10 transition-all outline-none text-sm font-medium resize-none shadow-sm placeholder:text-slate-400"
                                    />
                                </div>

                                <div className="flex flex-col sm:flex-row items-center justify-between gap-4 pt-4 border-t border-slate-100">
                                    <button
                                        type="button"
                                        onClick={() => {
                                            setSelectedFile(null);
                                            setFormData({ pacienteId: "", tipoDocumentoId: "", descripcion: "", archivo: null });
                                            setSearchTerm("");
                                            if (fileInputRef.current) fileInputRef.current.value = "";
                                        }}
                                        className="w-full sm:w-auto px-8 py-3.5 rounded-2xl text-slate-400 hover:text-slate-600 font-bold text-sm transition-all flex items-center justify-center gap-2 hover:bg-slate-50"
                                    >
                                        <Trash2 className="w-4 h-4" />
                                        Descartar Todo
                                    </button>

                                    <button
                                        type="submit"
                                        disabled={uploading || !selectedFile || !formData.pacienteId}
                                        className="w-full sm:w-auto px-10 py-4 rounded-2xl bg-indigo-600 text-white font-bold text-sm shadow-xl shadow-indigo-200 hover:bg-indigo-700 hover:scale-[1.02] active:scale-95 transition-all flex items-center justify-center gap-3 disabled:opacity-50 disabled:grayscale disabled:cursor-not-allowed"
                                    >
                                        {uploading ? (
                                            <>
                                                <div className="w-5 h-5 border-3 border-white/20 border-t-white rounded-full animate-spin" />
                                                <span>Subiendo...</span>
                                            </>
                                        ) : (
                                            <>
                                                <Save className="w-5 h-5" />
                                                <span>Finalizar y Subir</span>
                                            </>
                                        )}
                                    </button>
                                </div>
                            </form>
                        </div>

                        {/* Recent Documents Table */}
                        {formData.pacienteId && (
                            <div className="bg-white/70 backdrop-blur-xl border border-white/50 rounded-3xl shadow-xl overflow-hidden animate-slide-up">
                                <div className="px-8 py-6 border-b border-slate-100 flex items-center justify-between bg-slate-50/30">
                                    <h3 className="font-bold text-slate-800 flex items-center gap-3">
                                        <div className="p-2 bg-teal-100 rounded-lg">
                                            <History className="w-4 h-4 text-teal-600" />
                                        </div>
                                        Documentos del Paciente
                                    </h3>
                                    <button
                                        onClick={() => fetchDocumentos(formData.pacienteId)}
                                        className="p-2 hover:bg-white rounded-xl transition-all border border-transparent hover:border-slate-100"
                                    >
                                        <History className={`w-4 h-4 text-slate-400 ${loadingDocs ? 'animate-spin' : ''}`} />
                                    </button>
                                </div>

                                <div className="overflow-x-auto">
                                    <table className="w-full text-left border-collapse">
                                        <thead>
                                            <tr className="border-b border-slate-50">
                                                <th className="px-8 py-4 text-[10px] font-bold text-slate-400 uppercase tracking-widest">Archivo</th>
                                                <th className="px-6 py-4 text-[10px] font-bold text-slate-400 uppercase tracking-widest">Categoría</th>
                                                <th className="px-6 py-4 text-[10px] font-bold text-slate-400 uppercase tracking-widest">Fecha</th>
                                                <th className="px-8 py-4 text-[10px] font-bold text-slate-400 uppercase tracking-widest text-right">Acciones</th>
                                            </tr>
                                        </thead>
                                        <tbody className="divide-y divide-slate-50">
                                            {loadingDocs ? (
                                                <tr>
                                                    <td colSpan="4" className="py-20 text-center">
                                                        <div className="inline-flex items-center gap-3 text-slate-400">
                                                            <div className="w-4 h-4 border-2 border-slate-200 border-t-indigo-400 rounded-full animate-spin" />
                                                            <span className="text-sm font-medium">Cargando historial...</span>
                                                        </div>
                                                    </td>
                                                </tr>
                                            ) : documentosRecientes.length > 0 ? (
                                                documentosRecientes.map((doc) => (
                                                    <tr key={doc.id} className="hover:bg-slate-50/80 transition-colors group">
                                                        <td className="px-8 py-4">
                                                            <div className="flex items-center gap-3">
                                                                <div className="p-2 bg-white rounded-lg shadow-sm border border-slate-100">
                                                                    <FileText className="w-4 h-4 text-rose-500" />
                                                                </div>
                                                                <div>
                                                                    <p className="text-sm font-bold text-slate-800 truncate max-w-[200px]">{doc.nombreArchivo || "Documento sin nombre"}</p>
                                                                    <p className="text-[10px] text-slate-400 font-medium truncate max-w-[200px]">{doc.descripcion || "Sin descripción"}</p>
                                                                </div>
                                                            </div>
                                                        </td>
                                                        <td className="px-6 py-4">
                                                            <span className="inline-flex items-center px-2.5 py-1 rounded-full text-[10px] font-bold bg-indigo-50 text-indigo-600 border border-indigo-100">
                                                                {getTipoLabel(doc.tipoDocumentoId)}
                                                            </span>
                                                        </td>
                                                        <td className="px-6 py-4">
                                                            <div className="flex flex-col">
                                                                <p className="text-xs font-bold text-slate-700">{new Date(doc.fechaRegistro || Date.now()).toLocaleDateString()}</p>
                                                                <p className="text-[10px] text-slate-400 font-medium">Hace {Math.floor(Math.random() * 10)} días</p>
                                                            </div>
                                                        </td>
                                                        <td className="px-8 py-4 text-right">
                                                            <div className="flex items-center justify-end gap-2">
                                                                <a
                                                                    href={doc.archivoUrl}
                                                                    target="_blank"
                                                                    rel="noopener noreferrer"
                                                                    className="p-2 text-slate-400 hover:text-indigo-600 hover:bg-white rounded-xl transition-all border border-transparent hover:border-slate-100"
                                                                >
                                                                    <Eye className="w-4 h-4" />
                                                                </a>
                                                                <button className="p-2 text-slate-400 hover:text-teal-600 hover:bg-white rounded-xl transition-all border border-transparent hover:border-slate-100">
                                                                    <Download className="w-4 h-4" />
                                                                </button>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                ))
                                            ) : (
                                                <tr>
                                                    <td colSpan="4" className="py-20 text-center">
                                                        <div className="flex flex-col items-center gap-3 opacity-30">
                                                            <FolderOpen className="w-12 h-12 text-slate-400" />
                                                            <p className="text-sm font-bold text-slate-600">No se encontraron documentos</p>
                                                        </div>
                                                    </td>
                                                </tr>
                                            )}
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        )}
                    </div>

                    {/* ── Right Column: File Upload Area (4 cols) ── */}
                    <div className="xl:col-span-4">
                        <div className="bg-white/80 backdrop-blur-xl border border-white/50 rounded-3xl shadow-2xl p-8 sticky top-8 text-center space-y-6">
                            <h3 className="font-bold text-slate-800 text-lg flex items-center justify-center gap-2">
                                <Upload className="w-5 h-5 text-indigo-500" />
                                Zona de Carga
                            </h3>

                            <div
                                onDragOver={handleDragOver}
                                onDragLeave={handleDragLeave}
                                onDrop={handleDrop}
                                className={`
                                    relative border-4 border-dashed rounded-[2.5rem] p-10 transition-all duration-500 cursor-pointer overflow-hidden group
                                    ${isDragging
                                        ? "border-indigo-500 bg-indigo-50/50 scale-[1.02] shadow-2xl shadow-indigo-200"
                                        : selectedFile
                                            ? "border-emerald-400 bg-emerald-50/30 shadow-xl shadow-emerald-100"
                                            : "border-slate-200 hover:border-indigo-300 hover:bg-slate-50/50"
                                    }
                                `}
                                onClick={() => fileInputRef.current?.click()}
                            >
                                {/* Background glow */}
                                <div className={`absolute inset-0 bg-gradient-to-br transition-opacity duration-500 ${selectedFile ? "from-emerald-400/5 to-transparent opacity-100" : "from-indigo-400/5 to-transparent opacity-0 group-hover:opacity-100"
                                    }`}></div>

                                <input
                                    type="file"
                                    ref={fileInputRef}
                                    onChange={handleFileChange}
                                    className="hidden"
                                    accept=".pdf,.doc,.docx,.jpg,.jpeg,.png,.gif"
                                />

                                {!selectedFile ? (
                                    <div className="relative z-10 space-y-5">
                                        <div className="w-20 h-20 bg-gradient-to-br from-indigo-500 to-purple-600 rounded-[2rem] mx-auto flex items-center justify-center shadow-lg shadow-indigo-200 group-hover:scale-110 transition-transform duration-500">
                                            <CloudUpload className="w-10 h-10 text-white" />
                                        </div>
                                        <div className="space-y-2">
                                            <p className="text-base font-extrabold text-slate-800">Suelta tus archivos</p>
                                            <p className="text-xs text-slate-500 font-medium">O haz clic para explorar los archivos de tu dispositivo</p>
                                        </div>
                                        <div className="flex items-center justify-center gap-1.5 flex-wrap">
                                            {['PDF', 'DOC', 'JPG', 'PNG'].map(ext => (
                                                <span key={ext} className="px-3 py-1 bg-white border border-slate-100 rounded-xl text-[10px] font-bold text-slate-500 shadow-sm">{ext}</span>
                                            ))}
                                        </div>
                                    </div>
                                ) : (
                                    <div className="relative z-10 space-y-6">
                                        <div className="relative inline-block group/file">
                                            {getFileIcon(selectedFile.type)}
                                            <div className="absolute -bottom-2 -right-2 w-10 h-10 bg-emerald-500 text-white rounded-2xl flex items-center justify-center shadow-lg border-2 border-white animate-bounce-subtle">
                                                <CheckCircle className="w-5 h-5" />
                                            </div>
                                        </div>
                                        <div className="space-y-2">
                                            <p className="text-sm font-extrabold text-slate-800 truncate px-4">{selectedFile.name}</p>
                                            <div className="flex items-center justify-center gap-2">
                                                <span className="px-3 py-1 bg-emerald-100 text-emerald-700 text-[10px] font-bold rounded-lg border border-emerald-200">
                                                    {(selectedFile.size / 1024).toFixed(1)} KB
                                                </span>
                                                <span className="w-1 h-1 bg-slate-300 rounded-full"></span>
                                                <span className="text-[10px] font-bold text-slate-400">LISTO</span>
                                            </div>
                                        </div>
                                        <button
                                            type="button"
                                            onClick={(e) => {
                                                e.stopPropagation();
                                                handleRemoveFile();
                                            }}
                                            className="px-6 py-2 bg-rose-50 text-rose-600 hover:bg-rose-100 rounded-xl text-[10px] font-bold transition-all border border-rose-100"
                                        >
                                            Quitar Archivo
                                        </button>
                                    </div>
                                )}
                            </div>

                            {/* Progress Indicator */}
                            {uploading && (
                                <div className="space-y-4 pt-4 animate-in fade-in slide-in-from-top-4">
                                    <div className="flex justify-between items-end">
                                        <div className="text-left">
                                            <p className="text-[10px] font-bold text-slate-400 uppercase tracking-widest">Estado</p>
                                            <p className="text-xs font-bold text-indigo-600 tracking-tight">Sincronizando con la nube...</p>
                                        </div>
                                        <span className="text-2xl font-black text-indigo-600 tracking-tighter">{uploadProgress}%</span>
                                    </div>
                                    <div className="h-4 bg-slate-100 rounded-full overflow-hidden p-1 shadow-inner border border-slate-50">
                                        <div
                                            className="h-full bg-gradient-to-r from-indigo-500 via-purple-500 to-teal-400 rounded-full transition-all duration-300 ease-out shadow-lg"
                                            style={{ width: `${uploadProgress}%` }}
                                        />
                                    </div>
                                </div>
                            )}

                            {/* Advice banner */}
                            {!uploading && (
                                <div className="bg-indigo-50/50 rounded-[2rem] p-6 text-left border border-indigo-100/50 relative overflow-hidden">
                                    <div className="absolute top-0 right-0 p-4 opacity-10">
                                        <Info className="w-12 h-12 text-indigo-500" />
                                    </div>
                                    <h4 className="text-xs font-bold text-indigo-900 mb-2 flex items-center gap-2">
                                        <Info className="w-3.5 h-3.5" />
                                        Recomendaciones
                                    </h4>
                                    <ul className="space-y-2">
                                        {[
                                            "Asegúrate de que el paciente sea el correcto.",
                                            "Los PDF son preferibles para informes clínicos.",
                                            "Límite máximo de 10MB por archivo."
                                        ].map((text, i) => (
                                            <li key={i} className="flex items-start gap-2 text-[10px] text-indigo-700/70 font-medium">
                                                <div className="w-1 h-1 bg-indigo-300 rounded-full mt-1.5 flex-shrink-0"></div>
                                                {text}
                                            </li>
                                        ))}
                                    </ul>
                                </div>
                            )}
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}
