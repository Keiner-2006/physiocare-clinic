import { useEffect, useState } from 'react';
import { Plus, Search, AlertCircle, CheckCircle, Stethoscope } from 'lucide-react';
import EspecialidadCard from '../../components/especialidades/EspecialidadCard';
import EspecialidadModal from '../../components/especialidades/EspecialidadModal';
import especialidadesService from '../../services/especialidadesService';

export default function EspecialidadesAdminPage() {
  const [especialidades, setEspecialidades] = useState([]);
  const [filteredEspecialidades, setFilteredEspecialidades] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedEspecialidad, setSelectedEspecialidad] = useState(null);
  const [notification, setNotification] = useState(null);

  // Cargar especialidades al montar el componente
  useEffect(() => {
    loadEspecialidades();
  }, []);

  // Filtrar especialidades cuando cambia el término de búsqueda
  useEffect(() => {
    const filtered = especialidades.filter((e) =>
      e.nombreEspecialidad.toLowerCase().includes(searchTerm.toLowerCase()) ||
      e.descripcion.toLowerCase().includes(searchTerm.toLowerCase())
    );
    setFilteredEspecialidades(filtered);
  }, [searchTerm, especialidades]);

  const loadEspecialidades = async () => {
    setLoading(true);
    const result = await especialidadesService.getAll();
    if (result.success) {
      setEspecialidades(result.data || []);
    } else {
      showNotification(result.error, 'error');
    }
    setLoading(false);
  };

  const handleOpenModal = (especialidad = null) => {
    setSelectedEspecialidad(especialidad);
    setIsModalOpen(true);
  };

  const handleCloseModal = () => {
    setIsModalOpen(false);
    setSelectedEspecialidad(null);
  };

  const handleSubmit = async (formData) => {
    setSubmitting(true);
    let result;

    if (selectedEspecialidad) {
      result = await especialidadesService.update(selectedEspecialidad.id, formData);
    } else {
      result = await especialidadesService.create(formData);
    }

    if (result.success) {
      showNotification(result.message, 'success');
      loadEspecialidades();
      handleCloseModal();
    } else {
      showNotification(result.error, 'error');
    }
    setSubmitting(false);
  };

  const handleDelete = async (id) => {
    if (window.confirm('¿Estás seguro de que deseas eliminar esta especialidad?')) {
      const result = await especialidadesService.delete(id);
      if (result.success) {
        showNotification(result.message, 'success');
        loadEspecialidades();
      } else {
        showNotification(result.error, 'error');
      }
    }
  };

  const showNotification = (message, type = 'info') => {
    setNotification({ message, type });
    setTimeout(() => setNotification(null), 4000);
  };

  return (
    <div className="min-h-screen p-6 lg:p-8 font-sans animate-fade-in"
      style={{ background: "linear-gradient(160deg, #f0fdfa 0%, #f8fafc 50%, #f0f4ff 100%)" }}>
      {/* Notificación */}
      {notification && (
        <div
          className={`fixed top-4 right-4 flex items-center gap-3 px-6 py-4 rounded-xl shadow-lg z-40 animate-in fade-in slide-in-from-top-2 ${notification.type === 'success'
              ? 'bg-emerald-500 text-white'
              : notification.type === 'error'
                ? 'bg-red-500 text-white'
                : 'bg-teal-500 text-white'
            }`}
          style={{ boxShadow: "0 10px 25px rgba(0,0,0,0.15)" }}
        >
          {notification.type === 'success' ? (
            <CheckCircle size={20} />
          ) : (
            <AlertCircle size={20} />
          )}
          <span className="font-medium">{notification.message}</span>
        </div>
      )}

      <div className="max-w-7xl mx-auto space-y-6">
        {/* Header - Diseño moderno igual a otros módulos */}
        <div className="rounded-2xl p-6 shadow-lg"
          style={{
            background: "linear-gradient(135deg, rgba(13,148,136,0.08) 0%, rgba(99,102,241,0.05) 100%)",
            border: "1px solid rgba(13,148,136,0.15)",
            backdropFilter: "blur(12px)"
          }}>
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-6">
            <div className="flex items-center gap-4">
              <div className="flex h-14 w-14 items-center justify-center rounded-2xl shadow-lg"
                style={{
                  background: "linear-gradient(135deg, #0d9488, #0f766e)",
                  boxShadow: "0 8px 20px rgba(13,148,136,0.3)"
                }}>
                <Stethoscope className="h-7 w-7 text-white" />
              </div>
              <div>
                <h1 className="text-2xl font-extrabold text-slate-800 tracking-tight">
                  Especialidades
                </h1>
                <p className="text-sm text-slate-500 mt-0.5">
                  <span className="font-semibold text-teal-700">{especialidades.length}</span> especialidades registradas
                </p>
              </div>
            </div>

            <div className="flex flex-col sm:flex-row items-center gap-3 w-full md:w-auto flex-1 justify-end">
              <div className="relative w-full sm:max-w-sm group">
                <Search
                  className="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400 group-focus-within:text-teal-500 transition-colors"
                />
                <input
                  type="text"
                  placeholder="Buscar especialidades..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="w-full rounded-xl py-2.5 pl-10 pr-4 text-sm placeholder:text-slate-400 outline-none transition-all shadow-sm"
                  style={{
                    border: "1.5px solid #e2e8f0",
                    background: "rgba(255,255,255,0.9)"
                  }}
                  onFocus={(e) => {
                    e.target.style.borderColor = "#0d9488";
                    e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.12)";
                  }}
                  onBlur={(e) => {
                    e.target.style.borderColor = "#e2e8f0";
                    e.target.style.boxShadow = "none";
                  }}
                />
              </div>
              <button
                onClick={() => handleOpenModal()}
                className="w-full sm:w-auto flex items-center justify-center gap-2 px-5 py-2.5 rounded-xl text-white text-sm font-semibold transition-all hover:-translate-y-0.5"
                style={{
                  background: "linear-gradient(135deg, #0d9488, #0f766e)",
                  boxShadow: "0 6px 16px rgba(13,148,136,0.35)"
                }}
              >
                <Plus size={18} />
                Nueva Especialidad
              </button>
            </div>
          </div>
        </div>

        {/* Stats - Diseño moderno */}
        {!loading && (
          <div className="grid grid-cols-2 md:grid-cols-3 gap-4">
            <div className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100 flex items-center gap-3">
              <div className="h-10 w-10 rounded-xl flex items-center justify-center flex-shrink-0"
                style={{ background: "rgba(13,148,136,0.08)" }}>
                <Stethoscope className="h-5 w-5" style={{ color: "#0d9488" }} />
              </div>
              <div>
                <p className="text-2xl font-extrabold text-slate-800">{especialidades.length}</p>
                <p className="text-xs text-slate-500 font-medium">Total</p>
              </div>
            </div>
            <div className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100 flex items-center gap-3">
              <div className="h-10 w-10 rounded-xl flex items-center justify-center flex-shrink-0"
                style={{ background: "rgba(16,185,129,0.08)" }}>
                <CheckCircle className="h-5 w-5" style={{ color: "#10b981" }} />
              </div>
              <div>
                <p className="text-2xl font-extrabold text-slate-800">{filteredEspecialidades.length}</p>
                <p className="text-xs text-slate-500 font-medium">Resultados</p>
              </div>
            </div>
            <div className="bg-white rounded-2xl p-4 shadow-sm border border-slate-100 flex items-center gap-3 col-span-2 md:col-span-1">
              <div className="h-10 w-10 rounded-xl flex items-center justify-center flex-shrink-0"
                style={{ background: "rgba(99,102,241,0.08)" }}>
                <Search className="h-5 w-5" style={{ color: "#6366f1" }} />
              </div>
              <div>
                <p className="text-2xl font-extrabold text-slate-800">{searchTerm ? 'Filtrado' : 'Activo'}</p>
                <p className="text-xs text-slate-500 font-medium">Estado</p>
              </div>
            </div>
          </div>
        )}

        {/* Contenido principal */}
        {loading ? (
          <div className="flex justify-center items-center h-96">
            <div className="relative w-16 h-16">
              <div className="absolute inset-0 rounded-full border-4 border-slate-200"></div>
              <div className="absolute inset-0 rounded-full border-4 border-transparent border-t-teal-600 animate-spin"></div>
            </div>
          </div>
        ) : filteredEspecialidades.length === 0 ? (
          <div className="bg-white rounded-2xl shadow-sm border border-slate-100 p-12 text-center">
            <div className="inline-block p-4 bg-slate-50 rounded-full mb-4">
              <Stethoscope size={32} className="text-slate-300" />
            </div>
            <h3 className="text-xl font-bold text-slate-800 mb-2">
              {searchTerm ? 'Sin resultados' : 'Sin especialidades'}
            </h3>
            <p className="text-slate-500 mb-6">
              {searchTerm
                ? 'No encontramos especialidades que coincidan con tu búsqueda.'
                : 'Comienza creando la primera especialidad.'}
            </p>
            {!searchTerm && (
              <button
                onClick={() => handleOpenModal()}
                className="inline-flex items-center gap-2 px-6 py-3 text-white text-sm font-semibold rounded-xl transition-all hover:-translate-y-0.5"
                style={{
                  background: "linear-gradient(135deg, #0d9488, #0f766e)",
                  boxShadow: "0 6px 16px rgba(13,148,136,0.35)"
                }}
              >
                <Plus size={18} />
                Crear especialidad
              </button>
            )}
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {filteredEspecialidades.map((especialidad) => (
              <EspecialidadCard
                key={especialidad.id}
                especialidad={especialidad}
                onEdit={handleOpenModal}
                onDelete={handleDelete}
                loading={submitting}
              />
            ))}
          </div>
        )}
      </div>

      {/* Modal */}
      <EspecialidadModal
        isOpen={isModalOpen}
        onClose={handleCloseModal}
        onSubmit={handleSubmit}
        especialidad={selectedEspecialidad}
        loading={submitting}
      />
    </div>
  );
}
