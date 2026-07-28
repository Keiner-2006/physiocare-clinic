import { useEffect, useState } from 'react';
import {
  Plus,
  Search,
  AlertCircle,
  CheckCircle,
  Download,
  Filter,
  Sparkles,
  Stethoscope
} from 'lucide-react';
import EspecialidadCard from '../../components/especialidades/EspecialidadCard';
import EspecialidadModal from '../../components/especialidades/EspecialidadModal';
import EspecialidadesStats from '../../components/especialidades/EspecialidadesStats';
import especialidadesService from '../../services/especialidadesService';
import {
  exportToCSV,
  searchEspecialidades,
  sortEspecialidades,
  ESPECIALIDADES_PREDEFINIDAS
} from './especialidadesUtils';

export default function EspecialidadesAdminPagePro() {
  const [especialidades, setEspecialidades] = useState([]);
  const [filteredEspecialidades, setFilteredEspecialidades] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedEspecialidad, setSelectedEspecialidad] = useState(null);
  const [notification, setNotification] = useState(null);
  const [sortBy, setSortBy] = useState('nombre');
  const [showFilters, setShowFilters] = useState(false);
  const [viewMode, setViewMode] = useState('grid'); // grid o list

  useEffect(() => {
    loadEspecialidades();
  }, []);

  useEffect(() => {
    const searched = searchEspecialidades(especialidades, searchTerm);
    const sorted = sortEspecialidades(searched, sortBy);
    setFilteredEspecialidades(sorted);
  }, [searchTerm, especialidades, sortBy]);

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

  const handleAddPredefined = (predefined) => {
    setSelectedEspecialidad(null);
    setIsModalOpen(true);
    // El modal debe manejar datos iniciales
    setTimeout(() => {
      const inputs = document.querySelectorAll('input[name="nombreEspecialidad"], textarea[name="descripcion"]');
      if (inputs[0]) inputs[0].value = predefined.nombre;
      if (inputs[1]) inputs[1].value = predefined.descripcion;
    }, 100);
  };

  const handleExportCSV = () => {
    if (filteredEspecialidades.length === 0) {
      showNotification('No hay especialidades para exportar', 'error');
      return;
    }
    exportToCSV(filteredEspecialidades);
    showNotification('Especialidades exportadas a CSV', 'success');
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
        {/* Header Heroico - Diseño moderno con gradiente teal */}
        <div
          className="rounded-2xl p-8 text-white relative overflow-hidden shadow-xl"
          style={{
            background: "linear-gradient(135deg, #0d9488 0%, #0f766e 50%, #6366f1 100%)",
            boxShadow: "0 12px 40px rgba(13,148,136,0.35)"
          }}
        >
          {/* Background decorativo */}
          <div className="absolute top-0 right-0 w-40 h-40 bg-white opacity-10 rounded-full -mr-20 -mt-20"></div>
          <div className="absolute bottom-0 left-0 w-32 h-32 bg-white opacity-5 rounded-full -ml-16 -mb-16"></div>

          <div className="relative z-10 flex flex-col md:flex-row justify-between items-start md:items-center gap-6">
            <div>
              <div className="flex items-center gap-3 mb-3">
                <Sparkles size={20} className="animate-pulse" />
                <span className="text-sm font-semibold opacity-90">Panel de Control</span>
              </div>
              <h1 className="text-3xl md:text-4xl font-extrabold mb-2 tracking-tight">
                Especialidades
              </h1>
              <p className="text-teal-100 text-base md:text-lg">
                Gestiona todas las especialidades disponibles en tu clínica
              </p>
            </div>
            <button
              onClick={() => handleOpenModal()}
              className="flex items-center gap-2 px-6 py-3 bg-white text-teal-700 rounded-xl font-bold shadow-lg hover:shadow-xl transition-all transform hover:scale-105 active:scale-95 whitespace-nowrap"
              style={{ boxShadow: "0 8px 20px rgba(0,0,0,0.2)" }}
            >
              <Plus size={20} />
              Nueva Especialidad
            </button>
          </div>
        </div>

        {/* Stats */}
        {!loading && (
          <EspecialidadesStats
            totalEspecialidades={especialidades.length}
            activos={especialidades.length}
          />
        )}

        {/* Search y Filtros */}
        <div
          className="bg-white rounded-2xl p-6 shadow-sm border border-slate-100"
        >
          <div className="flex flex-col md:flex-row gap-4">
            {/* Search */}
            <div className="flex-1 relative group">
              <Search
                size={18}
                className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-400 group-focus-within:text-teal-500 transition-colors"
              />
              <input
                type="text"
                placeholder="Buscar especialidades..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pl-11 pr-4 py-3 rounded-xl border-2 border-slate-200 focus:border-teal-500 focus:outline-none transition-all bg-slate-50 text-sm"
                style={{
                  boxShadow: "inset 0 1px 2px rgba(0,0,0,0.05)"
                }}
                onFocus={(e) => {
                  e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.15)";
                }}
                onBlur={(e) => {
                  e.target.style.boxShadow = "inset 0 1px 2px rgba(0,0,0,0.05)";
                }}
              />
            </div>

            {/* Controles */}
            <div className="flex gap-2 flex-wrap">
              <select
                value={sortBy}
                onChange={(e) => setSortBy(e.target.value)}
                className="px-4 py-3 rounded-xl border-2 border-slate-200 focus:border-teal-500 focus:outline-none transition-all bg-slate-50 text-sm font-medium text-slate-700"
              >
                <option value="nombre">Ordenar por Nombre</option>
                <option value="id">Ordenar por ID</option>
              </select>

              <button
                onClick={handleExportCSV}
                className="px-4 py-3 text-emerald-700 bg-emerald-50 hover:bg-emerald-100 rounded-xl border border-emerald-200 font-semibold transition-all flex items-center gap-2 text-sm"
              >
                <Download size={16} />
                Exportar
              </button>

              <button
                onClick={() => setShowFilters(!showFilters)}
                className="px-4 py-3 text-teal-700 bg-teal-50 hover:bg-teal-100 rounded-xl border border-teal-200 font-semibold transition-all flex items-center gap-2 text-sm"
              >
                <Filter size={16} />
                Filtros
              </button>
            </div>
          </div>

          {/* Panel de Filtros Avanzados */}
          {showFilters && (
            <div className="mt-6 pt-6 border-t border-slate-100">
              <h3 className="font-bold text-slate-800 mb-4 flex items-center gap-2">
                <Sparkles size={18} className="text-teal-600" />
                Especialidades Predefinidas
              </h3>
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-3">
                {ESPECIALIDADES_PREDEFINIDAS.map((esp, idx) => (
                  <button
                    key={idx}
                    onClick={() => handleAddPredefined(esp)}
                    className="p-3 bg-slate-50 hover:bg-teal-50 border border-slate-200 hover:border-teal-300 rounded-xl text-left transition-all group"
                  >
                    <p className="font-semibold text-sm text-slate-800 group-hover:text-teal-700">
                      {esp.nombre}
                    </p>
                    <p className="text-xs text-slate-500 mt-1 line-clamp-2">
                      {esp.descripcion}
                    </p>
                  </button>
                ))}
              </div>
            </div>
          )}
        </div>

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
                : 'Comienza creando tu primera especialidad o selecciona una de las predefinidas.'}
            </p>
            {!searchTerm && (
              <div className="flex flex-col sm:flex-row gap-3 justify-center">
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
                <button
                  onClick={() => setShowFilters(true)}
                  className="inline-flex items-center gap-2 px-6 py-3 bg-slate-100 text-slate-700 hover:bg-slate-200 rounded-xl font-semibold transition-all text-sm"
                >
                  <Sparkles size={16} />
                  Ver predefinidas
                </button>
              </div>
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
