import React, { useState, useCallback, useMemo, useEffect } from 'react';
import { useSearchParams, useNavigate } from 'react-router-dom';
import { Upload, FileText, User, X, CloudUpload, FolderOpen, Search, AlertCircle, CheckCircle2, Loader2, FileUp, FileArchive, FileSearch } from 'lucide-react';
import { useAuth } from '@/hooks/useAuth';
import { documentosService } from '@/services/documentosService';
import { pacientesService } from '@/services/pacientesService';
import LoadingSpinner from '@/components/ui/LoadingSpinner';

const sampleDocumentTypes = [
  { id: 1, label: 'Informe Clínico' },
  { id: 2, label: 'Consentimiento Informado' },
  { id: 3, label: 'Receta Médica' },
  { id: 4, label: 'Resultados de Imagen' },
  { id: 5, label: 'Examen de Laboratorio' },
  { id: 6, label: 'Historia Clínica Externa' },
  { id: 7, label: 'Otro' },
];

export default function DocumentUploadPage() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { user } = useAuth();
  const pacienteIdParam = searchParams.get('pacienteId');

  const [pacientes, setPacientes] = useState([]);
  const [busqueda, setBusqueda] = useState('');
  const [loading, setLoading] = useState(true);
  const [uploading, setUploading] = useState(false);
  const [notification, setNotification] = useState(null);

  const [selectedPatientId, setSelectedPatientId] = useState(
    pacienteIdParam ? parseInt(pacienteIdParam) : ''
  );
  const [tipoDocumentoClinico, setTipoDocumentoClinico] = useState(1);
  const [descripcion, setDescripcion] = useState('');
  const [nombreArchivo, setNombreArchivo] = useState('');
  const [dragOver, setDragOver] = useState(false);
  const [file, setFile] = useState(null);
  const [existingDocs, setExistingDocs] = useState([]);

  // Cargar lista de pacientes
  useEffect(() => {
    const fetchData = async () => {
      try {
        const data = await pacientesService.getAll();
        setPacientes(data);
      } catch (err) {
        console.error('Error cargando pacientes:', err);
        showNotification('Error al cargar la lista de pacientes', 'error');
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);

  // Cargar documentos del paciente seleccionado
  useEffect(() => {
    if (selectedPatientId) {
      const fetchDocs = async () => {
        try {
          const docs = await documentosService.getByPaciente(selectedPatientId);
          setExistingDocs(docs);
        } catch (err) {
          console.error('Error cargando documentos:', err);
        }
      };
      fetchDocs();
    } else {
      setExistingDocs([]);
    }
  }, [selectedPatientId]);

  const showNotification = (message, type = 'success') => {
    setNotification({ message, type });
    setTimeout(() => setNotification(null), 4000);
  };

  const pacientesFiltrados = useMemo(() => {
    if (!busqueda) return pacientes.slice(0, 10);
    const term = busqueda.toLowerCase();
    return pacientes.filter(p =>
      `${p.primer_Nombre} ${p.primer_Apellido}`.toLowerCase().includes(term) ||
      p.numero_Documento.includes(term)
    ).slice(0, 10);
  }, [pacientes, busqueda]);

  const onDrop = useCallback((e) => {
    e.preventDefault();
    setDragOver(false);
    const f = e.dataTransfer.files?.[0];
    if (f) {
      setNombreArchivo(f.name);
      setFile(f);
    }
  }, []);

  const onDragOver = (e) => {
    e.preventDefault();
    setDragOver(true);
  };
  const onDragLeave = () => setDragOver(false);

  const handleFileChange = (e) => {
    const f = e.target.files?.[0];
    if (f) {
      setNombreArchivo(f.name);
      setFile(f);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!selectedPatientId) return showNotification('Selecciona un paciente', 'error');
    if (!file) return showNotification('Selecciona un archivo para subir', 'error');

    setUploading(true);
    try {
      const formData = new FormData();
      formData.append('PacienteId', selectedPatientId);
      formData.append('SubidoPorUsuarioId', user.usuarioId);
      formData.append('TipoDocumentoClinico', tipoDocumentoClinico);
      formData.append('Descripcion', descripcion || 'Sin descripción');
      formData.append('Archivo', file);

      await documentosService.upload(formData);

      showNotification('Documento subido correctamente');

      // Resetear form
      setFile(null);
      setNombreArchivo('');
      setDescripcion('');

      // Recargar lista de documentos
      const docs = await documentosService.getByPaciente(selectedPatientId);
      setExistingDocs(docs);
    } catch (err) {
      console.error('Error subiendo documento:', err);
      showNotification(err.message || 'Error al subir el documento', 'error');
    } finally {
      setUploading(false);
    }
  };

  if (loading) return <LoadingSpinner />;

  return (
    <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 animate-fade-in font-sans">
      <div className="max-w-6xl mx-auto space-y-6">

        {/* Toast Notificación */}
        {notification && (
          <div className={`fixed top-6 right-6 z-50 flex items-center gap-3 px-4 py-3 rounded-xl shadow-2xl border animate-in slide-in-from-right-4 transition-all ${notification.type === 'success' ? 'bg-emerald-50 border-emerald-100 text-emerald-800' : 'bg-red-50 border-red-100 text-red-800'
            }`}>
            {notification.type === 'success' ? <CheckCircle2 className="w-5 h-5 text-emerald-500" /> : <AlertCircle className="w-5 h-5 text-red-500" />}
            <span className="font-medium text-sm">{notification.message}</span>
            <button onClick={() => setNotification(null)} className="ml-2 hover:opacity-70"><X className="w-4 h-4" /></button>
          </div>
        )}

        {/* Header Premium */}
        <div className="bg-white rounded-2xl p-6 shadow-sm border border-slate-200 overflow-hidden relative">
          <div className="absolute top-0 right-0 w-64 h-64 bg-indigo-50/50 rounded-full -mr-32 -mt-32 blur-3xl opacity-50"></div>
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-6 relative z-10">
            <div className="flex items-center gap-4">
              <div className="p-4 bg-indigo-600 rounded-2xl shadow-lg shadow-indigo-500/30 text-white">
                <FileUp className="w-8 h-8" />
              </div>
              <div>
                <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Repositorio Digital de Documentos</h1>
                <p className="text-slate-500 text-sm">Centraliza la documentación clínica de tus pacientes de forma segura</p>
              </div>
            </div>

            <div className="flex items-center gap-3">
              <div className="px-4 py-2 bg-slate-100 text-slate-600 rounded-xl text-xs font-semibold flex items-center gap-2">
                <User className="w-3 h-3" />
                <span>Sesión: {user.nombre || 'Administrador'}</span>
              </div>
            </div>
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">

          {/* Columna Izquierda: Selección de Paciente y Archivo */}
          <div className="lg:col-span-5 space-y-6">

            {/* Buscador de Paciente */}
            <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
              <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                <Search className="w-4 h-4 text-indigo-500" />
                <h3 className="font-semibold text-slate-800 text-sm">Seleccionar Paciente</h3>
              </div>
              <div className="p-6 space-y-4">
                <div className="relative">
                  <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                  <input
                    type="text"
                    placeholder="DNI o Nombre del paciente..."
                    value={busqueda}
                    onChange={(e) => setBusqueda(e.target.value)}
                    className="w-full pl-9 pr-4 py-2.5 rounded-xl border border-slate-300 focus:ring-2 focus:ring-indigo-500/20 focus:border-indigo-500 text-sm transition-all"
                  />
                </div>

                <div className="space-y-1 max-h-48 overflow-y-auto pr-2 custom-scrollbar">
                  {pacientesFiltrados.map(p => (
                    <button
                      key={p.id}
                      onClick={() => {
                        setSelectedPatientId(p.id);
                        setBusqueda('');
                      }}
                      className={`w-full flex items-center justify-between p-3 rounded-xl text-left transition-all group ${selectedPatientId === p.id
                        ? 'bg-indigo-50 border-indigo-200 border ring-1 ring-indigo-200'
                        : 'hover:bg-slate-50 border border-transparent'
                        }`}
                    >
                      <div className="flex items-center gap-3">
                        <div className={`w-8 h-8 rounded-full flex items-center justify-center font-bold text-xs ${selectedPatientId === p.id ? 'bg-indigo-600 text-white' : 'bg-slate-100 text-slate-500'
                          }`}>
                          {p.primer_Nombre.charAt(0)}
                        </div>
                        <div>
                          <p className={`text-sm font-semibold ${selectedPatientId === p.id ? 'text-indigo-900' : 'text-slate-700'}`}>
                            {p.primer_Nombre} {p.primer_Apellido}
                          </p>
                          <p className="text-[11px] text-slate-500">CC: {p.numero_Documento}</p>
                        </div>
                      </div>
                      {selectedPatientId === p.id && <CheckCircle2 className="w-4 h-4 text-indigo-500" />}
                    </button>
                  ))}
                  {pacientesFiltrados.length === 0 && (
                    <p className="text-center py-4 text-xs text-slate-400 italic">No se encontraron pacientes...</p>
                  )}
                </div>
              </div>
            </section>

            {/* Dropzone Versión Premium */}
            <div
              className={`relative rounded-2xl border-2 border-dashed transition-all p-8 flex flex-col items-center justify-center gap-4 cursor-pointer group ${dragOver
                ? 'border-indigo-500 bg-indigo-50 shadow-xl shadow-indigo-500/10 scale-[1.02]'
                : 'border-slate-300 bg-white hover:border-indigo-400 hover:bg-slate-50'
                }`}
              onDrop={onDrop}
              onDragOver={onDragOver}
              onDragLeave={onDragLeave}
            >
              <input
                type="file"
                className="absolute inset-0 w-full h-full opacity-0 cursor-pointer"
                onChange={handleFileChange}
              />
              <div className={`p-4 rounded-2xl transition-all ${dragOver ? 'bg-indigo-600 text-white rotate-12 scale-110' : 'bg-slate-100 text-slate-500 group-hover:bg-indigo-100 group-hover:text-indigo-600'
                }`}>
                <CloudUpload className="w-10 h-10" />
              </div>
              <div className="text-center">
                <p className="text-sm font-bold text-slate-800">
                  {file ? 'Archivo listo para subir' : 'Arrastra el documento aquí'}
                </p>
                <p className="text-xs text-slate-500 mt-1">
                  O haz clic para explorar en tu equipo
                </p>
              </div>
              {file && (
                <div className="mt-2 px-3 py-1 bg-indigo-100 text-indigo-700 rounded-full text-xs font-bold flex items-center gap-2 animate-in zoom-in-50">
                  <FileArchive className="w-3 h-3" />
                  {file.name}
                  <button onClick={(e) => { e.stopPropagation(); setFile(null); setNombreArchivo(''); }} className="hover:text-red-500 transition-colors">
                    <X className="w-3 h-3 font-bold" />
                  </button>
                </div>
              )}
            </div>
          </div>

          {/* Columna Derecha: Formulario de Subida */}
          <div className="lg:col-span-7">
            <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden h-full flex flex-col">
              <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center gap-2">
                <FileText className="w-4 h-4 text-indigo-500" />
                <h3 className="font-semibold text-slate-800 text-sm">Detalles del Documento</h3>
              </div>

              <form onSubmit={handleSubmit} className="p-6 flex flex-col flex-1">
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
                  <div className="space-y-2">
                    <label className="text-xs font-bold text-slate-500 uppercase tracking-wider">Tipo de Documento</label>
                    <div className="relative">
                      <FileSearch className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                      <select
                        value={tipoDocumentoClinico}
                        onChange={(e) => setTipoDocumentoClinico(parseInt(e.target.value))}
                        className="w-full pl-9 pr-4 py-2.5 rounded-xl border border-slate-300 bg-white focus:ring-2 focus:ring-indigo-500/20 focus:border-indigo-500 text-sm appearance-none cursor-pointer"
                      >
                        {sampleDocumentTypes.map(t => (
                          <option value={t.id} key={t.id}>{t.label}</option>
                        ))}
                      </select>
                    </div>
                  </div>

                  <div className="space-y-2">
                    <label className="text-xs font-bold text-slate-500 uppercase tracking-wider">Nombre del Archivo</label>
                    <div className="relative">
                      <FolderOpen className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                      <input
                        type="text"
                        value={nombreArchivo}
                        onChange={(e) => setNombreArchivo(e.target.value)}
                        placeholder="Ej: Análisis Lumbar 2024"
                        className="w-full pl-9 pr-4 py-2.5 rounded-xl border border-slate-300 focus:ring-2 focus:ring-indigo-500/20 focus:border-indigo-500 text-sm transition-all"
                      />
                    </div>
                  </div>
                </div>

                <div className="space-y-2 mb-8 h-full">
                  <label className="text-xs font-bold text-slate-500 uppercase tracking-wider">Descripción del Hallazgo</label>
                  <textarea
                    value={descripcion}
                    onChange={(e) => setDescripcion(e.target.value)}
                    placeholder="Escriba aquí los detalles relevantes sobre este documento..."
                    className="w-full flex-1 min-h-[120px] p-4 rounded-xl border border-slate-300 focus:ring-2 focus:ring-indigo-500/20 focus:border-indigo-500 text-sm transition-all resize-none"
                  />
                </div>

                <div className="flex items-center justify-between pt-6 border-t border-slate-100 mt-auto">
                  <div className="text-xs text-slate-400 font-medium">
                    {file ? `Tamaño: ${(file.size / 1024).toFixed(1)} KB` : 'Ningún archivo cargado'}
                  </div>
                  <button
                    type="submit"
                    disabled={uploading || !selectedPatientId || !file}
                    className="px-8 py-3 bg-indigo-600 hover:bg-indigo-700 disabled:bg-slate-300 text-white rounded-xl font-bold text-sm shadow-xl shadow-indigo-500/20 transition-all active:scale-95 flex items-center gap-2"
                  >
                    {uploading ? (
                      <>
                        <Loader2 className="w-4 h-4 animate-spin" />
                        Subiendo...
                      </>
                    ) : (
                      <>
                        <Upload className="w-4 h-4" />
                        Guardar Documento
                      </>
                    )}
                  </button>
                </div>
              </form>
            </section>
          </div>
        </div>

        {/* Listado de Documentos del Paciente */}
        {selectedPatientId && (
          <section className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden animate-in fade-in slide-in-from-bottom-4 duration-500">
            <div className="bg-slate-50/50 px-6 py-4 border-b border-slate-100 flex items-center justify-between">
              <div className="flex items-center gap-2">
                <FolderOpen className="w-5 h-5 text-indigo-500" />
                <h3 className="font-bold text-slate-800">Caja de Documentos</h3>
              </div>
              <span className="px-3 py-1 bg-indigo-100 text-indigo-700 rounded-full text-xs font-bold">
                {existingDocs.length} Documentos
              </span>
            </div>

            <div className="p-6">
              {existingDocs.length > 0 ? (
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                  {existingDocs.map((d) => (
                    <div key={d.id} className="p-4 rounded-2xl border border-slate-100 bg-slate-50/50 hover:bg-white hover:shadow-md hover:border-indigo-100 transition-all group flex items-start gap-4">
                      <div className="p-3 bg-white rounded-xl shadow-sm border border-slate-100 text-slate-400 group-hover:text-indigo-500 transition-colors">
                        <FileText className="w-6 h-6" />
                      </div>
                      <div className="flex-1 overflow-hidden">
                        <h4 className="font-bold text-slate-800 text-sm truncate uppercase tracking-tight">{d.nombreArchivo}</h4>
                        <p className="text-xs text-slate-500 line-clamp-2 mt-1 min-h-[2rem]">{d.descripcion}</p>
                        <div className="flex items-center justify-between mt-3 text-[10px] font-bold">
                          <span className="text-indigo-600 bg-indigo-50 px-2 py-0.5 rounded">
                            {sampleDocumentTypes.find(t => t.id === d.tipoDocumentoClinico)?.label || 'Documento'}
                          </span>
                          <span className="text-slate-400">{new Date(d.fechaSubida).toLocaleDateString()}</span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <div className="py-12 flex flex-col items-center justify-center text-center">
                  <div className="w-16 h-16 bg-slate-50 rounded-full flex items-center justify-center mb-4">
                    <FolderOpen className="w-8 h-8 text-slate-300" />
                  </div>
                  <h4 className="font-bold text-slate-700">No hay documentos registrados</h4>
                  <p className="text-sm text-slate-400 mt-1 max-w-xs">Aún no se han subido archivos clínicos para este paciente.</p>
                </div>
              )}
            </div>
          </section>
        )}
      </div>
    </div>
  );
}


