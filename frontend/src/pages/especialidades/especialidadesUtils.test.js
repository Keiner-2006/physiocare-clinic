import { describe, it, expect } from 'vitest';
import {
  VALIDATION_LIMITS,
  ERROR_MESSAGES,
  validateEspecialidad,
  formatEspecialidad,
  searchEspecialidades,
  sortEspecialidades,
  getEspecialidadColor,
  generateTempId,
  ESPECIALIDADES_PREDEFINIDAS,
} from './especialidadesUtils';

// ─── Datos de prueba ──────────────────────────────────────────────────────────

const especialidadValida = {
  nombreEspecialidad: 'Fisioterapia Deportiva',
  descripcion: 'Tratamiento y prevención de lesiones deportivas',
};

const listaEspecialidades = [
  { id: 3, nombreEspecialidad: 'Terapia Manual', descripcion: 'Técnicas manuales para dolor' },
  { id: 1, nombreEspecialidad: 'Fisioterapia Deportiva', descripcion: 'Lesiones deportivas' },
  { id: 2, nombreEspecialidad: 'Neurológica', descripcion: 'Sistema nervioso' },
];

// ─── validateEspecialidad ─────────────────────────────────────────────────────

describe('validateEspecialidad', () => {
  it('retorna objeto vacío cuando los datos son válidos', () => {
    const errores = validateEspecialidad(especialidadValida);
    expect(errores).toEqual({});
  });

  describe('validación de nombreEspecialidad', () => {
    it('error cuando el nombre está vacío', () => {
      const errores = validateEspecialidad({ ...especialidadValida, nombreEspecialidad: '' });
      expect(errores.nombreEspecialidad).toBe(ERROR_MESSAGES.NOMBRE_REQUERIDO);
    });

    it('error cuando el nombre es solo espacios', () => {
      const errores = validateEspecialidad({ ...especialidadValida, nombreEspecialidad: '   ' });
      expect(errores.nombreEspecialidad).toBe(ERROR_MESSAGES.NOMBRE_REQUERIDO);
    });

    it('error cuando el nombre es undefined', () => {
      const errores = validateEspecialidad({ ...especialidadValida, nombreEspecialidad: undefined });
      expect(errores.nombreEspecialidad).toBe(ERROR_MESSAGES.NOMBRE_REQUERIDO);
    });

    it(`error cuando el nombre tiene menos de ${VALIDATION_LIMITS.NOMBRE_MIN} caracteres`, () => {
      const errores = validateEspecialidad({ ...especialidadValida, nombreEspecialidad: 'AB' });
      expect(errores.nombreEspecialidad).toBe(ERROR_MESSAGES.NOMBRE_CORTO);
    });

    it(`error cuando el nombre excede ${VALIDATION_LIMITS.NOMBRE_MAX} caracteres`, () => {
      const nombreLargo = 'A'.repeat(VALIDATION_LIMITS.NOMBRE_MAX + 1);
      const errores = validateEspecialidad({ ...especialidadValida, nombreEspecialidad: nombreLargo });
      expect(errores.nombreEspecialidad).toBe(ERROR_MESSAGES.NOMBRE_LARGO);
    });

    it('no hay error con un nombre en el límite exacto de caracteres mínimo', () => {
      const nombre = 'A'.repeat(VALIDATION_LIMITS.NOMBRE_MIN);
      const errores = validateEspecialidad({ ...especialidadValida, nombreEspecialidad: nombre });
      expect(errores.nombreEspecialidad).toBeUndefined();
    });
  });

  describe('validación de descripcion', () => {
    it('error cuando la descripción está vacía', () => {
      const errores = validateEspecialidad({ ...especialidadValida, descripcion: '' });
      expect(errores.descripcion).toBe(ERROR_MESSAGES.DESCRIPCION_REQUERIDA);
    });

    it('error cuando la descripción es solo espacios', () => {
      const errores = validateEspecialidad({ ...especialidadValida, descripcion: '   ' });
      expect(errores.descripcion).toBe(ERROR_MESSAGES.DESCRIPCION_REQUERIDA);
    });

    it(`error cuando la descripción tiene menos de ${VALIDATION_LIMITS.DESCRIPCION_MIN} caracteres`, () => {
      const errores = validateEspecialidad({ ...especialidadValida, descripcion: 'Corta' });
      expect(errores.descripcion).toBe(ERROR_MESSAGES.DESCRIPCION_CORTA);
    });

    it(`error cuando la descripción excede ${VALIDATION_LIMITS.DESCRIPCION_MAX} caracteres`, () => {
      const descripcionLarga = 'A'.repeat(VALIDATION_LIMITS.DESCRIPCION_MAX + 1);
      const errores = validateEspecialidad({ ...especialidadValida, descripcion: descripcionLarga });
      expect(errores.descripcion).toBe(ERROR_MESSAGES.DESCRIPCION_LARGA);
    });
  });

  it('puede retornar múltiples errores al mismo tiempo', () => {
    const errores = validateEspecialidad({ nombreEspecialidad: '', descripcion: '' });
    expect(errores.nombreEspecialidad).toBeDefined();
    expect(errores.descripcion).toBeDefined();
  });
});

// ─── formatEspecialidad ───────────────────────────────────────────────────────

describe('formatEspecialidad', () => {
  it('elimina espacios al inicio y al final del nombre', () => {
    const resultado = formatEspecialidad({ nombreEspecialidad: '  Fisioterapia  ', descripcion: 'Desc' });
    expect(resultado.nombreEspecialidad).toBe('Fisioterapia');
  });

  it('elimina espacios al inicio y al final de la descripción', () => {
    const resultado = formatEspecialidad({ nombreEspecialidad: 'Nombre', descripcion: '  Descripción  ' });
    expect(resultado.descripcion).toBe('Descripción');
  });

  it('conserva las demás propiedades del objeto', () => {
    const especialidad = { id: 5, nombreEspecialidad: 'Nombre', descripcion: 'Desc', activo: true };
    const resultado = formatEspecialidad(especialidad);
    expect(resultado.id).toBe(5);
    expect(resultado.activo).toBe(true);
  });

  it('maneja nombre undefined sin lanzar error', () => {
    const resultado = formatEspecialidad({ nombreEspecialidad: undefined, descripcion: 'Desc' });
    expect(resultado.nombreEspecialidad).toBeUndefined();
  });
});

// ─── searchEspecialidades ─────────────────────────────────────────────────────

describe('searchEspecialidades', () => {
  it('retorna todas las especialidades con término vacío', () => {
    const resultado = searchEspecialidades(listaEspecialidades, '');
    expect(resultado).toHaveLength(listaEspecialidades.length);
  });

  it('filtra por nombre (case-insensitive)', () => {
    const resultado = searchEspecialidades(listaEspecialidades, 'deportiva');
    expect(resultado).toHaveLength(1);
    expect(resultado[0].nombreEspecialidad).toBe('Fisioterapia Deportiva');
  });

  it('filtra por descripción', () => {
    const resultado = searchEspecialidades(listaEspecialidades, 'nervioso');
    expect(resultado).toHaveLength(1);
    expect(resultado[0].nombreEspecialidad).toBe('Neurológica');
  });

  it('retorna arreglo vacío si no hay coincidencias', () => {
    const resultado = searchEspecialidades(listaEspecialidades, 'zzz_no_existe');
    expect(resultado).toHaveLength(0);
  });

  it('ignora espacios al inicio del término de búsqueda', () => {
    const resultado = searchEspecialidades(listaEspecialidades, '  terapia');
    expect(resultado.length).toBeGreaterThan(0);
  });
});

// ─── sortEspecialidades ───────────────────────────────────────────────────────

describe('sortEspecialidades', () => {
  it('ordena por nombre ascendente (default)', () => {
    const resultado = sortEspecialidades(listaEspecialidades, 'nombre', 'asc');
    expect(resultado[0].nombreEspecialidad).toBe('Fisioterapia Deportiva');
    expect(resultado[resultado.length - 1].nombreEspecialidad).toBe('Terapia Manual');
  });

  it('ordena por nombre descendente', () => {
    const resultado = sortEspecialidades(listaEspecialidades, 'nombre', 'desc');
    expect(resultado[0].nombreEspecialidad).toBe('Terapia Manual');
    expect(resultado[resultado.length - 1].nombreEspecialidad).toBe('Fisioterapia Deportiva');
  });

  it('ordena por id ascendente', () => {
    const resultado = sortEspecialidades(listaEspecialidades, 'id', 'asc');
    expect(resultado[0].id).toBe(1);
    expect(resultado[resultado.length - 1].id).toBe(3);
  });

  it('ordena por id descendente', () => {
    const resultado = sortEspecialidades(listaEspecialidades, 'id', 'desc');
    expect(resultado[0].id).toBe(3);
    expect(resultado[resultado.length - 1].id).toBe(1);
  });

  it('no modifica el arreglo original', () => {
    const original = [...listaEspecialidades];
    sortEspecialidades(listaEspecialidades, 'nombre', 'asc');
    expect(listaEspecialidades).toEqual(original);
  });

  it('retorna arreglo vacío si la entrada está vacía', () => {
    const resultado = sortEspecialidades([], 'nombre', 'asc');
    expect(resultado).toEqual([]);
  });
});

// ─── getEspecialidadColor ─────────────────────────────────────────────────────

describe('getEspecialidadColor', () => {
  it('retorna una cadena de clases CSS', () => {
    const color = getEspecialidadColor(0);
    expect(typeof color).toBe('string');
    expect(color.length).toBeGreaterThan(0);
  });

  it('rota los colores correctamente (índice 0 y 8 retornan el mismo color)', () => {
    expect(getEspecialidadColor(0)).toBe(getEspecialidadColor(8));
  });

  it('índices distintos dentro del rango retornan colores distintos', () => {
    expect(getEspecialidadColor(0)).not.toBe(getEspecialidadColor(1));
  });

  it('funciona con índices grandes', () => {
    expect(() => getEspecialidadColor(999)).not.toThrow();
  });
});

// ─── generateTempId ───────────────────────────────────────────────────────────

describe('generateTempId', () => {
  it('retorna una cadena que comienza con "temp-"', () => {
    expect(generateTempId()).toMatch(/^temp-/);
  });

  it('genera IDs únicos en llamadas consecutivas', () => {
    const id1 = generateTempId();
    const id2 = generateTempId();
    expect(id1).not.toBe(id2);
  });

  it('retorna un string', () => {
    expect(typeof generateTempId()).toBe('string');
  });
});

// ─── ESPECIALIDADES_PREDEFINIDAS ──────────────────────────────────────────────

describe('ESPECIALIDADES_PREDEFINIDAS', () => {
  it('contiene al menos una especialidad', () => {
    expect(ESPECIALIDADES_PREDEFINIDAS.length).toBeGreaterThan(0);
  });

  it('cada especialidad tiene nombre y descripción', () => {
    ESPECIALIDADES_PREDEFINIDAS.forEach((esp) => {
      expect(esp).toHaveProperty('nombre');
      expect(esp).toHaveProperty('descripcion');
      expect(esp.nombre.length).toBeGreaterThan(0);
      expect(esp.descripcion.length).toBeGreaterThan(0);
    });
  });
});
