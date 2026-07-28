import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import PrivateRoute from './PrivateRoute';
import { ROLES } from '@/lib/roles';

// ─── Helpers ──────────────────────────────────────────────────────────────────

function makeJWT(expOffsetSeconds = 3600) {
  const payload = { exp: Math.floor(Date.now() / 1000) + expOffsetSeconds };
  return `header.${btoa(JSON.stringify(payload))}.sig`;
}

function renderRoute({ path = '/app/pacientes', allowPatient = false, token = null, rolId = null } = {}) {
  localStorage.clear();
  if (token) localStorage.setItem('token', token);
  if (rolId !== null) localStorage.setItem('rol', String(rolId));

  return render(
    <MemoryRouter initialEntries={[path]}>
      <Routes>
        {/* Destinos de redirección */}
        <Route path="/login" element={<div data-testid="login-page">Login</div>} />
        <Route path="/app/dashboard" element={<div data-testid="dashboard">Dashboard</div>} />
        <Route path="/app/paciente/dashboard" element={<div data-testid="paciente-dashboard">Paciente</div>} />

        {/* Rutas de staff protegidas */}
        <Route element={<PrivateRoute allowPatient={allowPatient} />}>
          <Route path="/app/pacientes" element={<div data-testid="pacientes-page">Pacientes</div>} />
          <Route path="/app/fisioterapeutas" element={<div data-testid="fisio-page">Fisios</div>} />
          <Route path="/app/citas" element={<div data-testid="citas-page">Citas</div>} />
        </Route>

        {/* Rutas de paciente protegidas */}
        <Route element={<PrivateRoute allowPatient />}>
          <Route path="/app/paciente/mis-citas" element={<div data-testid="mis-citas">Mis Citas</div>} />
        </Route>
      </Routes>
    </MemoryRouter>
  );
}

// ─── Sin autenticación ────────────────────────────────────────────────────────

describe('PrivateRoute — sin autenticación', () => {
  beforeEach(() => localStorage.clear());

  it('redirige a /login si no hay token', () => {
    renderRoute({ path: '/app/pacientes' });
    expect(screen.getByTestId('login-page')).toBeInTheDocument();
  });

  it('redirige a /login si el token ha expirado', () => {
    renderRoute({
      path: '/app/pacientes',
      token: makeJWT(-3600),
      rolId: ROLES.ADMIN,
    });
    expect(screen.getByTestId('login-page')).toBeInTheDocument();
  });

  it('redirige a /login si hay rol pero no hay token', () => {
    localStorage.setItem('rol', String(ROLES.ADMIN));
    render(
      <MemoryRouter initialEntries={['/app/pacientes']}>
        <Routes>
          <Route path="/login" element={<div data-testid="login-page" />} />
          <Route element={<PrivateRoute />}>
            <Route path="/app/pacientes" element={<div data-testid="content" />} />
          </Route>
        </Routes>
      </MemoryRouter>
    );
    expect(screen.getByTestId('login-page')).toBeInTheDocument();
  });
});

// ─── Staff autenticado ────────────────────────────────────────────────────────

describe('PrivateRoute — staff autenticado', () => {
  beforeEach(() => localStorage.clear());

  it('permite acceso a rutas de staff al Admin', () => {
    renderRoute({
      path: '/app/pacientes',
      token: makeJWT(),
      rolId: ROLES.ADMIN,
    });
    expect(screen.getByTestId('pacientes-page')).toBeInTheDocument();
  });

  it('permite acceso a rutas de staff al Fisioterapeuta', () => {
    renderRoute({
      path: '/app/pacientes',
      token: makeJWT(),
      rolId: ROLES.FISIO,
    });
    expect(screen.getByTestId('pacientes-page')).toBeInTheDocument();
  });

  it('permite acceso a rutas de staff al Recepcionista', () => {
    renderRoute({
      path: '/app/citas',
      token: makeJWT(),
      rolId: ROLES.RECEPCIONISTA,
    });
    expect(screen.getByTestId('citas-page')).toBeInTheDocument();
  });

  it('redirige al paciente a su dashboard si intenta rutas de staff', () => {
    renderRoute({
      path: '/app/pacientes',
      token: makeJWT(),
      rolId: ROLES.PACIENTE,
    });
    expect(screen.getByTestId('paciente-dashboard')).toBeInTheDocument();
  });
});

// ─── Rutas de solo Admin ──────────────────────────────────────────────────────

describe('PrivateRoute — rutas de solo Admin', () => {
  beforeEach(() => localStorage.clear());

  it('Admin puede acceder a rutas de solo admin', () => {
    renderRoute({
      path: '/app/fisioterapeutas',
      token: makeJWT(),
      rolId: ROLES.ADMIN,
    });
    expect(screen.getByTestId('fisio-page')).toBeInTheDocument();
  });

  it('Fisioterapeuta NO puede acceder a rutas de solo admin', () => {
    renderRoute({
      path: '/app/fisioterapeutas',
      token: makeJWT(),
      rolId: ROLES.FISIO,
    });
    expect(screen.getByTestId('dashboard')).toBeInTheDocument();
  });

  it('Recepcionista NO puede acceder a rutas de solo admin', () => {
    renderRoute({
      path: '/app/fisioterapeutas',
      token: makeJWT(),
      rolId: ROLES.RECEPCIONISTA,
    });
    expect(screen.getByTestId('dashboard')).toBeInTheDocument();
  });
});

// ─── allowPatient=true ────────────────────────────────────────────────────────

describe('PrivateRoute — allowPatient=true', () => {
  beforeEach(() => localStorage.clear());

  it('permite acceso a pacientes en rutas de paciente', () => {
    renderRoute({
      path: '/app/paciente/mis-citas',
      allowPatient: true,
      token: makeJWT(),
      rolId: ROLES.PACIENTE,
    });
    expect(screen.getByTestId('mis-citas')).toBeInTheDocument();
  });

  it('redirige al Admin lejos de rutas de paciente (allowPatient=true)', () => {
    renderRoute({
      path: '/app/paciente/mis-citas',
      allowPatient: true,
      token: makeJWT(),
      rolId: ROLES.ADMIN,
    });
    expect(screen.getByTestId('dashboard')).toBeInTheDocument();
  });

  it('redirige al Fisioterapeuta lejos de rutas de paciente', () => {
    renderRoute({
      path: '/app/paciente/mis-citas',
      allowPatient: true,
      token: makeJWT(),
      rolId: ROLES.FISIO,
    });
    expect(screen.getByTestId('dashboard')).toBeInTheDocument();
  });
});
