import { useState } from 'react';
import { X, Stethoscope } from 'lucide-react';

export default function EspecialidadModal({ isOpen, onClose, onSubmit, especialidad = null, loading = false }) {
  const [formData, setFormData] = useState({
    nombreEspecialidad: especialidad?.nombreEspecialidad || '',
    descripcion: especialidad?.descripcion || '',
  });

  const [errors, setErrors] = useState({});

  const validateForm = () => {
    const newErrors = {};
    if (!formData.nombreEspecialidad.trim()) {
      newErrors.nombreEspecialidad = 'El nombre es requerido';
    }
    if (!formData.descripcion.trim()) {
      newErrors.descripcion = 'La descripción es requerida';
    }
    if (formData.nombreEspecialidad.length > 100) {
      newErrors.nombreEspecialidad = 'El nombre no puede exceder 100 caracteres';
    }
    if (formData.descripcion.length > 500) {
      newErrors.descripcion = 'La descripción no puede exceder 500 caracteres';
    }
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    if (validateForm()) {
      onSubmit(formData);
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
    // Limpiar errores al cambiar
    if (errors[name]) {
      setErrors((prev) => ({
        ...prev,
        [name]: '',
      }));
    }
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
      {/* Backdrop */}
      <div
        className="absolute inset-0 bg-black/60 backdrop-blur-sm animate-fade-in"
        onClick={onClose}
      ></div>

      {/* Modal */}
      <div
        className="relative bg-white rounded-2xl shadow-2xl w-full max-w-md transform transition-all animate-in fade-in zoom-in-95 duration-200"
        style={{ boxShadow: "0 25px 50px -12px rgba(0, 0, 0, 0.25)" }}
      >
        {/* Header con gradiente */}
        <div
          className="flex justify-between items-center p-6 rounded-t-2xl"
          style={{
            background: "linear-gradient(135deg, rgba(13,148,136,0.1), rgba(99,102,241,0.05))",
            borderBottom: "1px solid rgba(13,148,136,0.1)"
          }}
        >
          <div className="flex items-center gap-3">
            <div
              className="p-2.5 rounded-xl shadow-md"
              style={{
                background: "linear-gradient(135deg, #0d9488, #0f766e)",
                boxShadow: "0 4px 12px rgba(13,148,136,0.3)"
              }}
            >
              <Stethoscope size={20} className="text-white" />
            </div>
            <div>
              <h2 className="text-xl font-bold text-slate-800">
                {especialidad ? 'Editar Especialidad' : 'Nueva Especialidad'}
              </h2>
              <p className="text-xs text-slate-500">
                {especialidad ? 'Actualiza los datos de la especialidad' : 'Completa los datos de la nueva especialidad'}
              </p>
            </div>
          </div>
          <button
            onClick={onClose}
            className="p-2 hover:bg-slate-100 rounded-xl transition-colors"
            disabled={loading}
          >
            <X size={20} className="text-slate-400" />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="p-6 space-y-5">
          <div>
            <label className="block text-sm font-semibold text-slate-700 mb-2">
              Nombre de la Especialidad
            </label>
            <input
              type="text"
              name="nombreEspecialidad"
              value={formData.nombreEspecialidad}
              onChange={handleChange}
              placeholder="Ej: Fisioterapia Deportiva"
              maxLength={100}
              className={`w-full px-4 py-3 rounded-xl border-2 focus:outline-none transition-all ${errors.nombreEspecialidad
                  ? 'border-red-300 focus:border-red-500 bg-red-50'
                  : 'border-slate-200 focus:border-teal-500 bg-slate-50'
                }`}
              style={{
                boxShadow: errors.nombreEspecialidad ? "none" : "inset 0 1px 2px rgba(0,0,0,0.05)"
              }}
              onFocus={(e) => {
                if (!errors.nombreEspecialidad) {
                  e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.15)";
                }
              }}
              onBlur={(e) => {
                e.target.style.boxShadow = errors.nombreEspecialidad ? "none" : "inset 0 1px 2px rgba(0,0,0,0.05)";
              }}
              disabled={loading}
            />
            {errors.nombreEspecialidad && (
              <p className="text-red-500 text-sm mt-1.5 flex items-center gap-1">
                {errors.nombreEspecialidad}
              </p>
            )}
            <p className="text-slate-400 text-xs mt-1.5 text-right">
              {formData.nombreEspecialidad.length}/100
            </p>
          </div>

          <div>
            <label className="block text-sm font-semibold text-slate-700 mb-2">
              Descripción
            </label>
            <textarea
              name="descripcion"
              value={formData.descripcion}
              onChange={handleChange}
              placeholder="Describe brevemente esta especialidad..."
              maxLength={500}
              rows={4}
              className={`w-full px-4 py-3 rounded-xl border-2 focus:outline-none transition-all resize-none ${errors.descripcion
                  ? 'border-red-300 focus:border-red-500 bg-red-50'
                  : 'border-slate-200 focus:border-teal-500 bg-slate-50'
                }`}
              style={{
                boxShadow: errors.descripcion ? "none" : "inset 0 1px 2px rgba(0,0,0,0.05)"
              }}
              onFocus={(e) => {
                if (!errors.descripcion) {
                  e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.15)";
                }
              }}
              onBlur={(e) => {
                e.target.style.boxShadow = errors.descripcion ? "none" : "inset 0 1px 2px rgba(0,0,0,0.05)";
              }}
              disabled={loading}
            />
            {errors.descripcion && (
              <p className="text-red-500 text-sm mt-1.5 flex items-center gap-1">
                {errors.descripcion}
              </p>
            )}
            <p className="text-slate-400 text-xs mt-1.5 text-right">
              {formData.descripcion.length}/500
            </p>
          </div>

          <div className="flex gap-3 pt-2">
            <button
              type="button"
              onClick={onClose}
              className="flex-1 px-4 py-3 text-slate-600 bg-slate-100 hover:bg-slate-200 rounded-xl font-semibold transition-colors border border-slate-200"
              disabled={loading}
            >
              Cancelar
            </button>
            <button
              type="submit"
              className="flex-1 px-4 py-3 text-white rounded-xl font-semibold transition-all hover:-translate-y-0.5 disabled:opacity-50 disabled:hover:translate-y-0"
              style={{
                background: "linear-gradient(135deg, #0d9488, #0f766e)",
                boxShadow: "0 4px 12px rgba(13,148,136,0.35)"
              }}
              disabled={loading}
            >
              {loading ? (
                <span className="flex items-center justify-center gap-2">
                  <svg className="animate-spin h-4 w-4 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                  </svg>
                  Guardando...
                </span>
              ) : (
                especialidad ? 'Actualizar' : 'Crear'
              )}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
