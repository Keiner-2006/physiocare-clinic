import { describe, it, expect, beforeEach, vi } from 'vitest';
import { renderHook, act } from '@testing-library/react';
import { useContext } from 'react';
import { AuthContext, AuthProvider } from './AuthContext';
import { ROLES } from '@/lib/roles';

// ─── Mock de authService ──────────────────────────────────────────────────────

vi.mock('@/services/authService', () => ({
  authService: {
    login: vi.fn(),
  },
}));

import { authService } from '@/services/authService';

// ─── Helpers ──────────────────────────────────────────────────────────────────

// Genera un JWT fake con exp en el futuro (o pasado si offset es negativo)
function makeJWT(expOffsetSeconds = 3600) {
  const payload = { exp: Math.floor(Date.now() / 1000) + expOffsetSeconds };
  const encoded = btoa(JSON.stringify(payload));
  return `header.${encoded}.signature`;
}

const wrapper = ({ children }) => <AuthProvider>{children}</AuthProvider>;

function renderAuthContext() {
  return renderHook(() => useContext(AuthContext), { wrapper });
}

// ─── Estado inicial ───────────────────────────────────────────────────────────

describe('AuthContext — estado inicial', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('isAuthenticated es false sin token en localStorage', () => {
    const { result } = renderAuthContext();
    expect(result.current.isAuthenticated).toBe(false);
  });

  it('user es null sin token', () => {
    const { result } = renderAuthContext();
    expect(result.current.user).toBeNull();
  });

  it('isAuthenticated es true con token válido en localStorage', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));
    const { result } = renderAuthContext();
    expect(result.current.isAuthenticated).toBe(true);
  });

  it('isAuthenticated es false con token expirado', () => {
    localStorage.setItem('token', makeJWT(-3600));
    localStorage.setItem('rol', String(ROLES.ADMIN));
    const { result } = renderAuthContext();
    expect(result.current.isAuthenticated).toBe(false);
  });
});

// ─── Roles ────────────────────────────────────────────────────────────────────

describe('AuthContext — flags de rol', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('isAdmin es true cuando rolId === ADMIN', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));
    const { result } = renderAuthContext();
    expect(result.current.isAdmin).toBe(true);
  });

  it('isAdmin es false para roles distintos a ADMIN', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.FISIO));
    const { result } = renderAuthContext();
    expect(result.current.isAdmin).toBe(false);
  });

  it('isFisio es true para rol FISIO', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.FISIO));
    const { result } = renderAuthContext();
    expect(result.current.isFisio).toBe(true);
  });

  it('isFisio es true también para ADMIN', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));
    const { result } = renderAuthContext();
    expect(result.current.isFisio).toBe(true);
  });

  it('isPaciente es true cuando rolId === PACIENTE', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.PACIENTE));
    const { result } = renderAuthContext();
    expect(result.current.isPaciente).toBe(true);
  });

  it('isPaciente es false para otros roles', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));
    const { result } = renderAuthContext();
    expect(result.current.isPaciente).toBe(false);
  });

  it('isRecepcionista es true cuando rolId === RECEPCIONISTA', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.RECEPCIONISTA));
    const { result } = renderAuthContext();
    expect(result.current.isRecepcionista).toBe(true);
  });
});

// ─── getDefaultRoute ──────────────────────────────────────────────────────────

describe('AuthContext — getDefaultRoute', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('retorna /app/dashboard para ADMIN', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));
    const { result } = renderAuthContext();
    expect(result.current.getDefaultRoute()).toBe('/app/dashboard');
  });

  it('retorna /app/paciente/dashboard para PACIENTE', () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.PACIENTE));
    const { result } = renderAuthContext();
    expect(result.current.getDefaultRoute()).toBe('/app/paciente/dashboard');
  });
});

// ─── login ────────────────────────────────────────────────────────────────────

describe('AuthContext — login', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.clearAllMocks();
  });

  it('guarda el token en localStorage tras login exitoso', async () => {
    authService.login.mockResolvedValueOnce({
      token: 'nuevo-jwt',
      rolId: ROLES.ADMIN,
      personaId: 5,
      usuarioId: 10,
    });

    const { result } = renderAuthContext();
    await act(async () => {
      await result.current.login({ email: 'admin@test.com', password: '1234' });
    });

    expect(localStorage.getItem('token')).toBe('nuevo-jwt');
  });

  it('establece isAuthenticated en true después del login', async () => {
    authService.login.mockResolvedValueOnce({
      token: 'nuevo-jwt',
      rolId: ROLES.ADMIN,
      personaId: 5,
      usuarioId: 10,
    });

    const { result } = renderAuthContext();
    await act(async () => {
      await result.current.login({ email: 'admin@test.com', password: '1234' });
    });

    expect(result.current.isAuthenticated).toBe(true);
  });

  it('establece el rol correcto después del login', async () => {
    authService.login.mockResolvedValueOnce({
      token: 'jwt-fisio',
      rolId: ROLES.FISIO,
      personaId: 7,
      usuarioId: 12,
    });

    const { result } = renderAuthContext();
    await act(async () => {
      await result.current.login({ email: 'fisio@test.com', password: '1234' });
    });

    expect(result.current.isFisio).toBe(true);
    expect(result.current.isAdmin).toBe(false);
  });

  it('guarda rol, personaId y usuarioId en localStorage', async () => {
    authService.login.mockResolvedValueOnce({
      token: 'jwt-test',
      rolId: ROLES.PACIENTE,
      personaId: 20,
      usuarioId: 30,
    });

    const { result } = renderAuthContext();
    await act(async () => {
      await result.current.login({ email: 'p@test.com', password: 'pass' });
    });

    expect(localStorage.getItem('rol')).toBe(String(ROLES.PACIENTE));
    expect(localStorage.getItem('personaId')).toBe('20');
    expect(localStorage.getItem('usuarioId')).toBe('30');
  });

  it('propaga el error si authService.login falla', async () => {
    authService.login.mockRejectedValueOnce(new Error('Credenciales inválidas'));

    const { result } = renderAuthContext();
    await expect(
      act(async () => {
        await result.current.login({ email: 'x@x.com', password: 'wrong' });
      })
    ).rejects.toThrow('Credenciales inválidas');
  });
});

// ─── logout ───────────────────────────────────────────────────────────────────

describe('AuthContext — logout', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('limpia localStorage al hacer logout', async () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));

    const { result } = renderAuthContext();

    act(() => {
      result.current.logout();
    });

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('rol')).toBeNull();
  });

  it('establece user en null después del logout', async () => {
    localStorage.setItem('token', makeJWT());
    localStorage.setItem('rol', String(ROLES.ADMIN));

    const { result } = renderAuthContext();

    act(() => {
      result.current.logout();
    });

    expect(result.current.user).toBeNull();
    expect(result.current.isAuthenticated).toBe(false);
  });
});
