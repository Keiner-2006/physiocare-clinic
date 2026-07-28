/**
 * 🏥 Constantes y Utilidades para Especialidades
 */

// Categorías predefinidas para especialidades (sugerencias)
export const ESPECIALIDADES_PREDEFINIDAS = [
  {
    nombre: 'Fisioterapia Deportiva',
    descripcion: 'Tratamiento y prevención de lesiones relacionadas con la práctica de deportes'
  },
  {
    nombre: 'Fisioterapia Neurológica',
    descripcion: 'Rehabilitación de pacientes con trastornos del sistema nervioso'
  },
  {
    nombre: 'Fisioterapia Ortopédica',
    descripcion: 'Tratamiento de lesiones músculo-esqueléticas y ortopédicas'
  },
  {
    nombre: 'Fisioterapia Cardiovascular',
    descripcion: 'Rehabilitación cardiopulmonar y cardiovascular'
  },
  {
    nombre: 'Fisioterapia Pediátrica',
    descripcion: 'Atención y tratamiento de niños con problemas motores'
  },
  {
    nombre: 'Fisioterapia Geriátrica',
    descripcion: 'Rehabilitación especializada para adultos mayores'
  },
  {
    nombre: 'Terapia Manual',
    descripcion: 'Técnicas manuales para tratamiento de dolor y movilidad'
  },
  {
    nombre: 'Reeducación Postural',
    descripcion: 'Corrección de posturas y prevención de problemas posturales'
  }
];

// Límites de validación
export const VALIDATION_LIMITS = {
  NOMBRE_MIN: 3,
  NOMBRE_MAX: 100,
  DESCRIPCION_MIN: 10,
  DESCRIPCION_MAX: 500,
};

// Mensajes de error
export const ERROR_MESSAGES = {
  NOMBRE_REQUERIDO: 'El nombre de la especialidad es requerido',
  NOMBRE_CORTO: `El nombre debe tener al menos ${VALIDATION_LIMITS.NOMBRE_MIN} caracteres`,
  NOMBRE_LARGO: `El nombre no puede exceder ${VALIDATION_LIMITS.NOMBRE_MAX} caracteres`,
  DESCRIPCION_REQUERIDA: 'La descripción es requerida',
  DESCRIPCION_CORTA: `La descripción debe tener al menos ${VALIDATION_LIMITS.DESCRIPCION_MIN} caracteres`,
  DESCRIPCION_LARGA: `La descripción no puede exceder ${VALIDATION_LIMITS.DESCRIPCION_MAX} caracteres`,
  NOMBRE_DUPLICADO: 'Ya existe una especialidad con este nombre',
  ERROR_CARGAR: 'Error al cargar las especialidades',
  ERROR_CREAR: 'Error al crear la especialidad',
  ERROR_ACTUALIZAR: 'Error al actualizar la especialidad',
  ERROR_ELIMINAR: 'Error al eliminar la especialidad',
  EXITO_CREAR: 'Especialidad creada exitosamente',
  EXITO_ACTUALIZAR: 'Especialidad actualizada exitosamente',
  EXITO_ELIMINAR: 'Especialidad eliminada exitosamente',
};

// Mensajes de confirmación
export const CONFIRMATION_MESSAGES = {
  ELIMINAR_ESPECIALIDAD: '¿Estás seguro de que deseas eliminar esta especialidad? Esta acción no se puede deshacer.',
};

/**
 * Validar datos de especialidad
 */
export function validateEspecialidad(data) {
  const errors = {};

  if (!data.nombreEspecialidad?.trim()) {
    errors.nombreEspecialidad = ERROR_MESSAGES.NOMBRE_REQUERIDO;
  } else if (data.nombreEspecialidad.length < VALIDATION_LIMITS.NOMBRE_MIN) {
    errors.nombreEspecialidad = ERROR_MESSAGES.NOMBRE_CORTO;
  } else if (data.nombreEspecialidad.length > VALIDATION_LIMITS.NOMBRE_MAX) {
    errors.nombreEspecialidad = ERROR_MESSAGES.NOMBRE_LARGO;
  }

  if (!data.descripcion?.trim()) {
    errors.descripcion = ERROR_MESSAGES.DESCRIPCION_REQUERIDA;
  } else if (data.descripcion.length < VALIDATION_LIMITS.DESCRIPCION_MIN) {
    errors.descripcion = ERROR_MESSAGES.DESCRIPCION_CORTA;
  } else if (data.descripcion.length > VALIDATION_LIMITS.DESCRIPCION_MAX) {
    errors.descripcion = ERROR_MESSAGES.DESCRIPCION_LARGA;
  }

  return errors;
}

/**
 * Formatear especialidad para mostrar
 */
export function formatEspecialidad(especialidad) {
  return {
    ...especialidad,
    nombreEspecialidad: especialidad.nombreEspecialidad?.trim(),
    descripcion: especialidad.descripcion?.trim(),
  };
}

/**
 * Buscar especialidades por término
 */
export function searchEspecialidades(especialidades, searchTerm) {
  const term = searchTerm.toLowerCase().trim();
  if (!term) return especialidades;

  return especialidades.filter((esp) =>
    esp.nombreEspecialidad.toLowerCase().includes(term) ||
    esp.descripcion.toLowerCase().includes(term)
  );
}

/**
 * Ordenar especialidades
 */
export function sortEspecialidades(especialidades, sortBy = 'nombre', order = 'asc') {
  const sorted = [...especialidades].sort((a, b) => {
    let compareA, compareB;

    if (sortBy === 'nombre') {
      compareA = a.nombreEspecialidad.toLowerCase();
      compareB = b.nombreEspecialidad.toLowerCase();
    } else if (sortBy === 'id') {
      compareA = a.id;
      compareB = b.id;
    }

    if (order === 'asc') {
      return compareA < compareB ? -1 : compareA > compareB ? 1 : 0;
    } else {
      return compareA > compareB ? -1 : compareA < compareB ? 1 : 0;
    }
  });

  return sorted;
}

/**
 * Exportar especialidades a CSV
 */
export function exportToCSV(especialidades) {
  const headers = ['ID', 'Nombre', 'Descripción'];
  const rows = especialidades.map(esp => [
    esp.id,
    esp.nombreEspecialidad,
    esp.descripcion
  ]);

  const csv = [headers, ...rows]
    .map(row => row.map(cell => `"${cell}"`).join(','))
    .join('\n');

  const blob = new Blob([csv], { type: 'text/csv' });
  const url = window.URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = `especialidades-${new Date().toISOString().split('T')[0]}.csv`;
  a.click();
  window.URL.revokeObjectURL(url);
}

/**
 * Obtener color de badge según especialidad
 */
export function getEspecialidadColor(index) {
  const colors = [
    'bg-blue-100 text-blue-800',
    'bg-green-100 text-green-800',
    'bg-red-100 text-red-800',
    'bg-yellow-100 text-yellow-800',
    'bg-purple-100 text-purple-800',
    'bg-pink-100 text-pink-800',
    'bg-indigo-100 text-indigo-800',
    'bg-cyan-100 text-cyan-800',
  ];
  return colors[index % colors.length];
}

/**
 * Generar ID temporal (para optimistic updates)
 */
export function generateTempId() {
  return `temp-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
}
