import { useState, useEffect } from "react";
import { FileText, Filter, Search, Download, Eye, AlertCircle, File, Image } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";

/**
 * Página de Mis Documentos - Paciente
 * Muestra los documentos clínicos del paciente
 */
export default function MisDocumentosPage() {
    const { user } = useAuth();
    const {
        documentos,
        loadingDocumentos,
        errorDocumentos,
        fetchDocumentos,
    } = usePaciente();

    const [filtroTipo, setFiltroTipo] = useState("todos");
    const [busqueda, setBusqueda] = useState("");

    useEffect(() => {
        fetchDocumentos();
    }, [fetchDocumentos]);

    // Función para obtener el icono según el tipo de documento
    const getFileIcon = (tipo) => {
        if (!tipo) return <File className="w-8 h-8 text-slate-400" />;

        const tipoLower = tipo.toLowerCase();
        if (tipoLower.includes("pdf")) return <FileText className="w-8 h-8 text-red-500" />;
        if (tipoLower.includes("image") || tipoLower.includes("jpg") || tipoLower.includes("png") || tipoLower.includes("jpeg")) {
            return <Image className="w-8 h-8 text-green-500" />;
        }
        return <FileText className="w-8 h-8 text-blue-500" />;
    };

    // Función para formatear el tamaño
    const formatFileSize = (bytes) => {
        if (!bytes) return "";
        if (bytes < 1024) return bytes + " B";
        if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + " KB";
        return (bytes / (1024 * 1024)).toFixed(1) + " MB";
    };

    // Filtrar documentos
    const documentosFiltrados = documentos.filter((doc) => {
        // Filtro por tipo
        if (filtroTipo !== "todos" && doc.tipo !== filtroTipo) return false;

        // Filtro por búsqueda
        if (busqueda) {
            const searchLower = busqueda.toLowerCase();
            return (
                (doc.nombre?.toLowerCase().includes(searchLower)) ||
                (doc.descripcion?.toLowerCase().includes(searchLower)) ||
                (doc.tipo?.toLowerCase().includes(searchLower))
            );
        }

        return true;
    });

    // Ordenar por fecha (más recientes primero)
    const documentosOrdenados = [...documentosFiltrados].sort((a, b) => {
        const fechaA = new Date(a.fechaSubida || a.fecha || 0);
        const fechaB = new Date(b.fechaSubida || b.fecha || 0);
        return fechaB - fechaA;
    });

    // Obtener tipos únicos de documentos
    const tiposDocumentos = [...new Set(documentos.map((doc) => doc.tipo).filter(Boolean))];

    if (loadingDocumentos && documentos.length === 0) {
        return <LoadingSpinner />;
    }

    return (
        <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
            <div className="max-w-5xl mx-auto space-y-6">
                {/* Header */}
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
                    <div className="flex items-center gap-4">
                        <div className="p-4 bg-orange-600 rounded-xl shadow-lg shadow-orange-500/20 text-white">
                            <FileText className="w-8 h-8" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mis Documentos</h1>
                            <p className="text-slate-500 text-sm mt-1">Documentos clínicos y resultados</p>
                        </div>
                    </div>
                </div>

                {/* Estadísticas Rápidas */}
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-orange-100 rounded-lg">
                            <FileText className="w-6 h-6 text-orange-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">{documentos.length}</p>
                            <p className="text-sm text-slate-500">Total Documentos</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-red-100 rounded-lg">
                            <FileText className="w-6 h-6 text-red-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">
                                {documentos.filter((d) => d.tipo?.toLowerCase().includes("pdf")).length}
                            </p>
                            <p className="text-sm text-slate-500">PDFs</p>
                        </div>
                    </div>
                    <div className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 flex items-center gap-4">
                        <div className="p-3 bg-green-100 rounded-lg">
                            <Image className="w-6 h-6 text-green-600" />
                        </div>
                        <div>
                            <p className="text-2xl font-bold text-slate-800">
                                {documentos.filter((d) => d.tipo?.toLowerCase().includes("image")).length}
                            </p>
                            <p className="text-sm text-slate-500">Imágenes</p>
                        </div>
                    </div>
                </div>

                {/* Filtros y Búsqueda */}
                <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-4">
                    <div className="flex flex-col lg:flex-row gap-4">
                        {/* Buscador */}
                        <div className="flex-1 relative">
                            <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-5 h-5 text-slate-400" />
                            <input
                                type="text"
                                placeholder="Buscar documentos..."
                                value={busqueda}
                                onChange={(e) => setBusqueda(e.target.value)}
                                className="w-full pl-10 pr-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-orange-500 focus:border-orange-500 outline-none transition-all"
                            />
                        </div>

                        {/* Filtro por Tipo */}
                        <div className="flex items-center gap-2">
                            <Filter className="w-5 h-5 text-slate-400" />
                            <select
                                value={filtroTipo}
                                onChange={(e) => setFiltroTipo(e.target.value)}
                                className="px-4 py-2.5 border border-slate-200 rounded-lg focus:ring-2 focus:ring-orange-500 focus:border-orange-500 outline-none bg-white"
                            >
                                <option value="todos">Todos los tipos</option>
                                {tiposDocumentos.map((tipo) => (
                                    <option key={tipo} value={tipo}>
                                        {tipo}
                                    </option>
                                ))}
                            </select>
                        </div>
                    </div>
                </div>

                {/* Lista de Documentos */}
                <div className="space-y-4">
                    {errorDocumentos ? (
                        <div className="bg-red-50 border border-red-200 rounded-xl p-6 text-center">
                            <AlertCircle className="w-12 h-12 text-red-600 mx-auto mb-3" />
                            <h2 className="text-lg font-bold text-red-900 mb-2">Error al cargar documentos</h2>
                            <p className="text-red-700">{errorDocumentos}</p>
                            <button
                                onClick={fetchDocumentos}
                                className="mt-4 px-4 py-2 bg-red-600 hover:bg-red-700 text-white font-medium rounded-lg"
                            >
                                Reintentar
                            </button>
                        </div>
                    ) : documentosOrdenados.length > 0 ? (
                        documentosOrdenados.map((doc) => (
                            <div
                                key={doc.id}
                                className="bg-white rounded-xl shadow-sm border border-slate-100 p-4 hover:shadow-md transition-shadow"
                            >
                                <div className="flex items-center gap-4">
                                    {/* Icono */}
                                    <div className="flex-shrink-0">
                                        <div className="w-12 h-12 rounded-lg bg-slate-100 flex items-center justify-center">
                                            {getFileIcon(doc.tipo)}
                                        </div>
                                    </div>

                                    {/* Información */}
                                    <div className="flex-1 min-w-0">
                                        <h3 className="font-semibold text-slate-800 truncate">{doc.nombre}</h3>
                                        <div className="flex flex-wrap items-center gap-3 mt-1 text-sm text-slate-500">
                                            {doc.tipo && <span className="px-2 py-0.5 bg-slate-100 rounded">{doc.tipo}</span>}
                                            {doc.tamano && <span>{formatFileSize(doc.tamano)}</span>}
                                            {doc.fechaSubida && (
                                                <span>
                                                    {new Date(doc.fechaSubida).toLocaleDateString("es-ES", {
                                                        day: "numeric",
                                                        month: "short",
                                                        year: "numeric",
                                                    })}
                                                </span>
                                            )}
                                        </div>
                                        {doc.descripcion && (
                                            <p className="text-sm text-slate-600 mt-2 line-clamp-2">{doc.descripcion}</p>
                                        )}
                                    </div>

                                    {/* Acciones */}
                                    <div className="flex items-center gap-2">
                                        {doc.url && (
                                            <>
                                                <button
                                                    onClick={() => window.open(doc.url, "_blank")}
                                                    className="p-2 text-slate-600 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
                                                    title="Ver documento"
                                                >
                                                    <Eye className="w-5 h-5" />
                                                </button>
                                                <a
                                                    href={doc.url}
                                                    download={doc.nombre}
                                                    className="p-2 text-slate-600 hover:text-green-600 hover:bg-green-50 rounded-lg transition-colors"
                                                    title="Descargar"
                                                >
                                                    <Download className="w-5 h-5" />
                                                </a>
                                            </>
                                        )}
                                    </div>
                                </div>
                            </div>
                        ))
                    ) : (
                        <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-12 text-center">
                            <FileText className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                            <h3 className="text-lg font-bold text-slate-800 mb-2">
                                {busqueda ? "No se encontraron resultados" : "No hay documentos"}
                            </h3>
                            <p className="text-slate-500">
                                {busqueda
                                    ? "Intenta con otros términos de búsqueda"
                                    : "Aún no tienes documentos clínicos cargados"}
                            </p>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
}
