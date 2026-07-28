import { describe, it, expect } from 'vitest';
import {
  ROLES,
  isAdminRole,
  isProfesionalRole,
  isPacienteRole,
  hasRole,
  puedoAgregarAListaEspera,
  puedoVerListaEspera,
  puedoTomarPacienteListaEspera,
  puedoAgendarDiagnostico,
  puedoGestionarSesiones,
  puedoDiagnosticar,
  puedoRegistrarPagos,
  puedoConsultarPlanes,
  puedoCrearPlanes,
  puedoCrearSesiones,
  getPermisosParaRol,
} from './roles';

// ─── Constantes ───────────────────────────────────────────────────────────────

describe('ROLES', () => {
  it('tiene los valores correctos', () => {
    expect(ROLES.ADMIN).toBe(1);
    expect(ROLES.PROFESIONAL).toBe(2);
    expect(ROLES.FISIO).toBe(2);
    expect(ROLES.PACIENTE).toBe(3);
    expect(ROLES.RECEPCIONISTA).toBe(4);
  });

  it('FISIO y PROFESIONAL son el mismo valor', () => {
    expect(ROLES.FISIO).toBe(ROLES.PROFESIONAL);
  });
});

// ─── isAdminRole ──────────────────────────────────────────────────────────────

describe('isAdminRole', () => {
  it('retorna true para Admin (1)', () => {
    expect(isAdminRole(ROLES.ADMIN)).toBe(true);
  });

  it('retorna false para Profesional (2)', () => {
    expect(isAdminRole(ROLES.PROFESIONAL)).toBe(false);
  });

  it('retorna false para Paciente (3)', () => {
    expect(isAdminRole(ROLES.PACIENTE)).toBe(false);
  });

  it('retorna false para Recepcionista (4)', () => {
    expect(isAdminRole(ROLES.RECEPCIONISTA)).toBe(false);
  });

  it('retorna false para un rol inexistente', () => {
    expect(isAdminRole(99)).toBe(false);
  });
});

// ─── isProfesionalRole ────────────────────────────────────────────────────────

describe('isProfesionalRole', () => {
  it('retorna true para Admin (el admin también tiene acceso profesional)', () => {
    expect(isProfesionalRole(ROLES.ADMIN)).toBe(true);
  });

  it('retorna true para Profesional (2)', () => {
    expect(isProfesionalRole(ROLES.PROFESIONAL)).toBe(true);
  });

  it('retorna false para Paciente', () => {
    expect(isProfesionalRole(ROLES.PACIENTE)).toBe(false);
  });

  it('retorna false para Recepcionista', () => {
    expect(isProfesionalRole(ROLES.RECEPCIONISTA)).toBe(false);
  });
});

// ─── isPacienteRole ───────────────────────────────────────────────────────────

describe('isPacienteRole', () => {
  it('retorna true para Paciente (3)', () => {
    expect(isPacienteRole(ROLES.PACIENTE)).toBe(true);
  });

  it('retorna false para Admin', () => {
    expect(isPacienteRole(ROLES.ADMIN)).toBe(false);
  });

  it('retorna false para Profesional', () => {
    expect(isPacienteRole(ROLES.PROFESIONAL)).toBe(false);
  });

  it('retorna false para Recepcionista', () => {
    expect(isPacienteRole(ROLES.RECEPCIONISTA)).toBe(false);
  });
});

// ─── hasRole ──────────────────────────────────────────────────────────────────

describe('hasRole', () => {
  it('retorna true si el rol está en la lista', () => {
    expect(hasRole(ROLES.ADMIN, [ROLES.ADMIN, ROLES.PROFESIONAL])).toBe(true);
  });

  it('retorna false si el rol NO está en la lista', () => {
    expect(hasRole(ROLES.PACIENTE, [ROLES.ADMIN, ROLES.PROFESIONAL])).toBe(false);
  });

  it('retorna false con lista vacía', () => {
    expect(hasRole(ROLES.ADMIN, [])).toBe(false);
  });

  it('retorna false con lista undefined (default)', () => {
    expect(hasRole(ROLES.ADMIN)).toBe(false);
  });
});

// ─── Funciones de permisos ────────────────────────────────────────────────────

describe('Permisos del sistema', () => {
  const rolesConAcceso = [ROLES.ADMIN, ROLES.PROFESIONAL];
  const rolesSinAcceso = [ROLES.PACIENTE, ROLES.RECEPCIONISTA];

  const permisosAVerificar = [
    { fn: puedoAgregarAListaEspera, nombre: 'puedoAgregarAListaEspera' },
    { fn: puedoVerListaEspera, nombre: 'puedoVerListaEspera' },
    { fn: puedoTomarPacienteListaEspera, nombre: 'puedoTomarPacienteListaEspera' },
    { fn: puedoAgendarDiagnostico, nombre: 'puedoAgendarDiagnostico' },
    { fn: puedoGestionarSesiones, nombre: 'puedoGestionarSesiones' },
    { fn: puedoDiagnosticar, nombre: 'puedoDiagnosticar' },
    { fn: puedoRegistrarPagos, nombre: 'puedoRegistrarPagos' },
    { fn: puedoConsultarPlanes, nombre: 'puedoConsultarPlanes' },
    { fn: puedoCrearPlanes, nombre: 'puedoCrearPlanes' },
    { fn: puedoCrearSesiones, nombre: 'puedoCrearSesiones' },
  ];

  permisosAVerificar.forEach(({ fn, nombre }) => {
    describe(nombre, () => {
      rolesConAcceso.forEach((rol) => {
        it(`retorna true para rol ${rol}`, () => {
          expect(fn(rol)).toBe(true);
        });
      });

      rolesSinAcceso.forEach((rol) => {
        it(`retorna false para rol ${rol}`, () => {
          expect(fn(rol)).toBe(false);
        });
      });
    });
  });
});

// ─── getPermisosParaRol ───────────────────────────────────────────────────────

describe('getPermisosParaRol', () => {
  it('retorna el objeto completo de permisos para Admin', () => {
    const permisos = getPermisosParaRol(ROLES.ADMIN);
    expect(permisos.rolId).toBe(ROLES.ADMIN);
    expect(permisos.isAdmin).toBe(true);
    expect(permisos.isProfesional).toBe(true);
    expect(permisos.isPaciente).toBe(false);
    expect(permisos.puedoCrearPlanes).toBe(true);
    expect(permisos.puedoRegistrarPagos).toBe(true);
  });

  it('retorna el objeto completo de permisos para Paciente', () => {
    const permisos = getPermisosParaRol(ROLES.PACIENTE);
    expect(permisos.rolId).toBe(ROLES.PACIENTE);
    expect(permisos.isAdmin).toBe(false);
    expect(permisos.isProfesional).toBe(false);
    expect(permisos.isPaciente).toBe(true);
    expect(permisos.puedoCrearPlanes).toBe(false);
    expect(permisos.puedoRegistrarPagos).toBe(false);
  });

  it('el objeto tiene todas las claves esperadas', () => {
    const permisos = getPermisosParaRol(ROLES.PROFESIONAL);
    const clavesEsperadas = [
      'rolId', 'isAdmin', 'isProfesional', 'isPaciente',
      'puedoAgregarAListaEspera', 'puedoVerListaEspera',
      'puedoTomarPacienteListaEspera', 'puedoAgendarDiagnostico',
      'puedoGestionarSesiones', 'puedoDiagnosticar', 'puedoRegistrarPagos',
      'puedoConsultarPlanes', 'puedoCrearPlanes', 'puedoCrearSesiones',
    ];
    clavesEsperadas.forEach((clave) => {
      expect(permisos).toHaveProperty(clave);
    });
  });
});
