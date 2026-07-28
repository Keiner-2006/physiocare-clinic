import { useEffect, useState } from 'react';
import { Stethoscope, ChevronDown } from 'lucide-react';
import especialidadesService from '../../services/especialidadesService';

export default function EspecialidadSelect({
  value,
  onChange,
  placeholder = 'Selecciona una especialidad',
  multiple = false,
  error = null,
  disabled = false,
}) {
  const [especialidades, setEspecialidades] = useState([]);
  const [loading, setLoading] = useState(true);
  const [isOpen, setIsOpen] = useState(false);

  useEffect(() => {
    const loadEspecialidades = async () => {
      const result = await especialidadesService.getAll();
      if (result.success) {
        setEspecialidades(result.data || []);
      }
      setLoading(false);
    };
    loadEspecialidades();
  }, []);

  const handleSelect = (especialidad) => {
    if (multiple) {
      const isSelected = Array.isArray(value) && value.some((v) => v.id === especialidad.id);
      if (isSelected) {
        onChange(value.filter((v) => v.id !== especialidad.id));
      } else {
        onChange([...(Array.isArray(value) ? value : []), especialidad]);
      }
    } else {
      onChange(especialidad);
      setIsOpen(false);
    }
  };

  const isSelected = (especialidad) => {
    if (multiple) {
      return Array.isArray(value) && value.some((v) => v.id === especialidad.id);
    }
    return value?.id === especialidad.id;
  };

  const getDisplayValue = () => {
    if (multiple) {
      if (Array.isArray(value) && value.length > 0) {
        return `${value.length} especialidad(es)`;
      }
    } else if (value?.nombreEspecialidad) {
      return value.nombreEspecialidad;
    }
    return placeholder;
  };

  return (
    <div className="relative">
      <button
        type="button"
        onClick={() => !disabled && setIsOpen(!isOpen)}
        disabled={loading || disabled}
        className={`w-full px-4 py-3 text-left rounded-xl border-2 transition-all flex items-center justify-between ${error
            ? 'border-red-300 focus:border-red-500 bg-red-50'
            : 'border-slate-200 focus:border-teal-500 bg-slate-50'
          } hover:bg-white disabled:opacity-50 disabled:cursor-not-allowed`}
        style={!error ? {
          boxShadow: "inset 0 1px 2px rgba(0,0,0,0.05)"
        } : {}}
        onFocus={(e) => {
          if (!error) {
            e.target.style.boxShadow = "0 0 0 3px rgba(13,148,136,0.15)";
          }
        }}
        onBlur={(e) => {
          if (!error) {
            e.target.style.boxShadow = "inset 0 1px 2px rgba(0,0,0,0.05)";
          }
        }}
      >
        <span className="text-slate-700 font-medium">{getDisplayValue()}</span>
        <ChevronDown
          size={20}
          className={`text-slate-400 transition-transform ${isOpen ? 'rotate-180' : ''}`}
        />
      </button>

      {isOpen && (
        <div
          className="absolute top-full left-0 right-0 mt-2 bg-white border border-slate-100 rounded-xl shadow-xl z-10 overflow-hidden"
          style={{ boxShadow: "0 10px 40px rgba(0,0,0,0.12)" }}
        >
          <div className="max-h-64 overflow-y-auto">
            {loading ? (
              <div className="p-4 text-center text-slate-500">Cargando...</div>
            ) : especialidades.length === 0 ? (
              <div className="p-4 text-center text-slate-500">
                Sin especialidades disponibles
              </div>
            ) : (
              especialidades.map((especialidad) => (
                <button
                  key={especialidad.id}
                  type="button"
                  onClick={() => handleSelect(especialidad)}
                  className={`w-full text-left px-4 py-3 border-b border-slate-50 hover:bg-teal-50 transition-colors flex items-start gap-3 ${isSelected(especialidad) ? 'bg-teal-50' : ''
                    }`}
                >
                  <input
                    type={multiple ? 'checkbox' : 'radio'}
                    checked={isSelected(especialidad)}
                    onChange={() => { }}
                    className="mt-0.5 accent-teal-600"
                  />
                  <div className="flex-1 min-w-0">
                    <p className="font-semibold text-slate-800">
                      {especialidad.nombreEspecialidad}
                    </p>
                    <p className="text-xs text-slate-500 line-clamp-2">
                      {especialidad.descripcion}
                    </p>
                  </div>
                </button>
              ))
            )}
          </div>
        </div>
      )}

      {error && <p className="text-red-500 text-sm mt-1.5">{error}</p>}
    </div>
  );
}
