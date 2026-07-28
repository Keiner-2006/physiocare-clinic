import { describe, it, expect, beforeEach, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import RoleGuard from './RoleGuard';
import { ROLES } from '@/lib/roles';

// ─── Mock de useAuth ──────────────────────────────────────────────────────────

vi.mock('@/hooks/useAuth', () => ({
  useAuth: vi.fn(),
}));

import { useAuth } from '@/hooks/useAuth';

// ─── Helpers ──────────────────────────────────────────────────────────────────

function setAuth(rolId) {
  localStorage.setItem('token', 'fake-jwt');
  localStorage.setItem('rol', String(rolId));
  useAuth.mockReturnValue({ user: { rolId } });
}

function clearAuth() {
  localStorage.clear();
  useAuth.mockReturnValue({ user: null });
}

function renderGuard({ roles = [], permissions = [], fallback = '/fallback', rolId = null } = {}) {
  return render(
    <MemoryRouter initialEntries={['/protected']}>
      <Routes>
        <Route path="/login" element={<div data-testid="login">Login</div>} />
        <Route path="/fallback" element={<div data-testid="fallback">Fallback</div>} />
        <Route
          path="/protected"
          element={
            <RoleGuard roles={roles} permissions={permissions} fallback={fallback}>
              <div data-testid="contenido-protegido">Contenido</div>
            </RoleGuard>
          }
        />
      </Routes>
    </MemoryRouter>
  );
}

// ─── Sin autenticación ────────────────────────────────────────────────────────

describe('RoleGuard — sin autenticación', () => {
  beforeEach(() => clearAuth());

  it('redirige a /login si no hay token', () => {
    renderGuard();
    expect(screen.getByTestId('login')).toBeInTheDocument();
  });

  it('redirige a /login si hay user en contexto pero no token en localStorage', () => {
    useAuth.mockReturnValue({ user: { rolId: ROLES.ADMIN } });
    localStorage.clear();
    renderGuard({ roles: [ROLES.ADMIN] });
    expect(screen.getByTestId('login')).toBeInTheDocument();
  });
});

// ─── Sin restricción de rol ───────────────────────────────────────────────────

describe('RoleGuard — sin restricción de roles', () => {
  beforeEach(() => setAuth(ROLES.ADMIN));

  it('renderiza los children si roles está vacío (sin restricción)', () => {
    renderGuard({ roles: [] });
    expect(screen.getByTestId('contenido-protegido')).toBeInTheDocument();
  });
});

// ─── Verificación de roles ────────────────────────────────────────────────────

describe('RoleGuard — verificación de roles', () => {
  beforeEach(() => localStorage.clear());

  it('renderiza children si el rol del usuario está en la lista permitida', () => {
    setAuth(ROLES.ADMIN);
    renderGuard({ roles: [ROLES.ADMIN, ROLES.FISIO] });
    expect(screen.getByTestId('contenido-protegido')).toBeInTheDocument();
  });

  it('redirige al fallback si el rol NO está en la lista permitida', () => {
    setAuth(ROLES.PACIENTE);
    renderGuard({ roles: [ROLES.ADMIN, ROLES.FISIO] });
    expect(screen.getByTestId('fallback')).toBeInTheDocument();
  });

  it('Fisioterapeuta puede acceder con su rol en la lista', () => {
    setAuth(ROLES.FISIO);
    renderGuard({ roles: [ROLES.FISIO] });
    expect(screen.getByTestId('contenido-protegido')).toBeInTheDocument();
  });

  it('Recepcionista es redirigido si solo ADMIN y FISIO están permitidos', () => {
    setAuth(ROLES.RECEPCIONISTA);
    renderGuard({ roles: [ROLES.ADMIN, ROLES.FISIO] });
    expect(screen.getByTestId('fallback')).toBeInTheDocument();
  });

  it('usa el fallback personalizado para redirigir', () => {
    setAuth(ROLES.PACIENTE);
    render(
      <MemoryRouter initialEntries={['/protected']}>
        <Routes>
          <Route path="/mi-fallback" element={<div data-testid="mi-fallback" />} />
          <Route
            path="/protected"
            element={
              <RoleGuard roles={[ROLES.ADMIN]} fallback="/mi-fallback">
                <div data-testid="contenido" />
              </RoleGuard>
            }
          />
        </Routes>
      </MemoryRouter>
    );
    expect(screen.getByTestId('mi-fallback')).toBeInTheDocument();
  });
});

// ─── Verificación de permisos ─────────────────────────────────────────────────

describe('RoleGuard — verificación de permisos', () => {
  beforeEach(() => localStorage.clear());

  it('renderiza children si alguna función de permiso retorna true', () => {
    setAuth(ROLES.ADMIN);
    const permiso = vi.fn(() => true);
    renderGuard({ permissions: [permiso] });
    expect(screen.getByTestId('contenido-protegido')).toBeInTheDocument();
  });

  it('redirige si todas las funciones de permiso retornan false', () => {
    setAuth(ROLES.PACIENTE);
    const permiso = vi.fn(() => false);
    renderGuard({ permissions: [permiso] });
    expect(screen.getByTestId('fallback')).toBeInTheDocument();
  });

  it('llama a la función de permiso con el rolId del usuario', () => {
    setAuth(ROLES.FISIO);
    const permiso = vi.fn(() => true);
    renderGuard({ permissions: [permiso] });
    expect(permiso).toHaveBeenCalledWith(ROLES.FISIO);
  });

  it('basta con que UNA función de permiso retorne true (OR logic)', () => {
    setAuth(ROLES.RECEPCIONISTA);
    const permisoDenegado = vi.fn(() => false);
    const permisoAprobado = vi.fn(() => true);
    renderGuard({ permissions: [permisoDenegado, permisoAprobado] });
    expect(screen.getByTestId('contenido-protegido')).toBeInTheDocument();
  });

  it('ignora permisos que no son funciones', () => {
    setAuth(ROLES.ADMIN);
    renderGuard({ permissions: ['no-es-funcion', null, 42] });
    expect(screen.getByTestId('fallback')).toBeInTheDocument();
  });
});
