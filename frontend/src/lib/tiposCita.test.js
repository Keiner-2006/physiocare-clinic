import { describe, it, expect } from 'vitest';
import {
  TIPOS_CITA,
  ESTADOS_CITA,
  NOMBRES_ESTADO_CITA,
  COLORES_ESTADO_CITA,
  ESTADOS_DIAGNOSTICO,
  ESTADOS_LISTA_ESPERA,
  NOMBRES_TIPOS_CITA,
  COLORES_TIPOS_CITA,
  DURACION_TIPOS_CITA,
  TIPOS_CITA_MOCK,
} from './tiposCita';

// ─── TIPOS_CITA ───────────────────────────────────────────────────────────────

describe('TIPOS_CITA', () => {
  it('DIAGNOSTICO tiene id 1', () => {
    expect(TIPOS_CITA.DIAGNOSTICO).toBe(1);
  });

  it('SESION tiene id 2', () => {
    expect(TIPOS_CITA.SESION).toBe(2);
  });
});

// ─── ESTADOS_CITA ─────────────────────────────────────────────────────────────

describe('ESTADOS_CITA', () => {
  it('PROGRAMADA es 1', () => {
    expect(ESTADOS_CITA.PROGRAMADA).toBe(1);
  });

  it('CONFIRMADA es 2', () => {
    expect(ESTADOS_CITA.CONFIRMADA).toBe(2);
  });

  it('CANCELADA es 3', () => {
    expect(ESTADOS_CITA.CANCELADA).toBe(3);
  });
});

// ─── NOMBRES_ESTADO_CITA ──────────────────────────────────────────────────────

describe('NOMBRES_ESTADO_CITA', () => {
  it('estado 1 es "Programada"', () => {
    expect(NOMBRES_ESTADO_CITA[1]).toBe('Programada');
  });

  it('estado 2 es "Completada"', () => {
    expect(NOMBRES_ESTADO_CITA[2]).toBe('Completada');
  });

  it('estado 3 es "Cancelada"', () => {
    expect(NOMBRES_ESTADO_CITA[3]).toBe('Cancelada');
  });

  it('cada estado tiene un nombre definido', () => {
    Object.values(ESTADOS_CITA).forEach((id) => {
      expect(NOMBRES_ESTADO_CITA[id]).toBeDefined();
      expect(typeof NOMBRES_ESTADO_CITA[id]).toBe('string');
    });
  });
});

// ─── COLORES_ESTADO_CITA ──────────────────────────────────────────────────────

describe('COLORES_ESTADO_CITA', () => {
  it('cada estado tiene propiedades bg y text', () => {
    Object.values(ESTADOS_CITA).forEach((id) => {
      expect(COLORES_ESTADO_CITA[id]).toHaveProperty('bg');
      expect(COLORES_ESTADO_CITA[id]).toHaveProperty('text');
    });
  });

  it('el estado Programada usa colores azules', () => {
    expect(COLORES_ESTADO_CITA[1].bg).toContain('blue');
    expect(COLORES_ESTADO_CITA[1].text).toContain('blue');
  });

  it('el estado Completada usa colores verdes', () => {
    expect(COLORES_ESTADO_CITA[2].bg).toContain('green');
    expect(COLORES_ESTADO_CITA[2].text).toContain('green');
  });

  it('el estado Cancelada usa colores rojos', () => {
    expect(COLORES_ESTADO_CITA[3].bg).toContain('red');
    expect(COLORES_ESTADO_CITA[3].text).toContain('red');
  });
});

// ─── ESTADOS_DIAGNOSTICO ──────────────────────────────────────────────────────

describe('ESTADOS_DIAGNOSTICO', () => {
  it('tiene los tres estados definidos', () => {
    expect(ESTADOS_DIAGNOSTICO.PENDIENTE).toBe('Pendiente');
    expect(ESTADOS_DIAGNOSTICO.EN_ESPERA).toBe('EnEspera');
    expect(ESTADOS_DIAGNOSTICO.DIAGNOSTICADO).toBe('Diagnosticado');
  });
});

// ─── ESTADOS_LISTA_ESPERA ─────────────────────────────────────────────────────

describe('ESTADOS_LISTA_ESPERA', () => {
  it('tiene los tres estados definidos', () => {
    expect(ESTADOS_LISTA_ESPERA.PENDIENTE).toBe('Pendiente');
    expect(ESTADOS_LISTA_ESPERA.ASIGNADO).toBe('Asignado');
    expect(ESTADOS_LISTA_ESPERA.CANCELADO).toBe('Cancelado');
  });
});

// ─── NOMBRES_TIPOS_CITA ───────────────────────────────────────────────────────

describe('NOMBRES_TIPOS_CITA', () => {
  it('tipo 1 es "Diagnóstico"', () => {
    expect(NOMBRES_TIPOS_CITA[1]).toBe('Diagnóstico');
  });

  it('tipo 2 es "Sesión"', () => {
    expect(NOMBRES_TIPOS_CITA[2]).toBe('Sesión');
  });
});

// ─── COLORES_TIPOS_CITA ───────────────────────────────────────────────────────

describe('COLORES_TIPOS_CITA', () => {
  it('Diagnóstico tiene color naranja (#FF9800)', () => {
    expect(COLORES_TIPOS_CITA[1]).toBe('#FF9800');
  });

  it('Sesión tiene color verde (#4CAF50)', () => {
    expect(COLORES_TIPOS_CITA[2]).toBe('#4CAF50');
  });

  it('los colores son strings hexadecimales válidos', () => {
    Object.values(COLORES_TIPOS_CITA).forEach((color) => {
      expect(color).toMatch(/^#[0-9A-Fa-f]{6}$/);
    });
  });
});

// ─── DURACION_TIPOS_CITA ──────────────────────────────────────────────────────

describe('DURACION_TIPOS_CITA', () => {
  it('Diagnóstico dura 60 minutos', () => {
    expect(DURACION_TIPOS_CITA[1]).toBe(60);
  });

  it('Sesión dura 45 minutos', () => {
    expect(DURACION_TIPOS_CITA[2]).toBe(45);
  });

  it('el diagnóstico dura más que la sesión', () => {
    expect(DURACION_TIPOS_CITA[1]).toBeGreaterThan(DURACION_TIPOS_CITA[2]);
  });
});

// ─── TIPOS_CITA_MOCK ──────────────────────────────────────────────────────────

describe('TIPOS_CITA_MOCK', () => {
  it('contiene exactamente 2 tipos de cita', () => {
    expect(TIPOS_CITA_MOCK).toHaveLength(2);
  });

  it('cada elemento tiene las propiedades requeridas', () => {
    const camposRequeridos = ['id', 'nombre', 'descripcion', 'duracion_minutos', 'color_hex', 'es_activo'];
    TIPOS_CITA_MOCK.forEach((tipo) => {
      camposRequeridos.forEach((campo) => {
        expect(tipo).toHaveProperty(campo);
      });
    });
  });

  it('los IDs coinciden con TIPOS_CITA', () => {
    const ids = TIPOS_CITA_MOCK.map((t) => t.id);
    expect(ids).toContain(TIPOS_CITA.DIAGNOSTICO);
    expect(ids).toContain(TIPOS_CITA.SESION);
  });

  it('todos los tipos están activos', () => {
    TIPOS_CITA_MOCK.forEach((tipo) => {
      expect(tipo.es_activo).toBe(true);
    });
  });

  it('las duraciones coinciden con DURACION_TIPOS_CITA', () => {
    TIPOS_CITA_MOCK.forEach((tipo) => {
      expect(tipo.duracion_minutos).toBe(DURACION_TIPOS_CITA[tipo.id]);
    });
  });
});
