import { describe, it, expect, beforeEach } from 'vitest';
import { renderHook } from '@testing-library/react';
import { useAuth } from './useAuth';
import { AuthProvider } from '@/context/AuthContext';

vi.mock('@/services/authService', () => ({
  authService: { login: vi.fn() },
}));

const wrapper = ({ children }) => <AuthProvider>{children}</AuthProvider>;

describe('useAuth — dentro de AuthProvider', () => {
  beforeEach(() => localStorage.clear());

  it('no lanza error cuando se usa dentro del AuthProvider', () => {
    expect(() => {
      renderHook(() => useAuth(), { wrapper });
    }).not.toThrow();
  });

  it('retorna el objeto de contexto con las propiedades esperadas', () => {
    const { result } = renderHook(() => useAuth(), { wrapper });
    const keys = ['user', 'isAuthenticated', 'isAdmin', 'isFisio', 'isPaciente', 'isRecepcionista', 'login', 'logout', 'getDefaultRoute'];
    keys.forEach((key) => {
      expect(result.current).toHaveProperty(key);
    });
  });

  it('retorna isAuthenticated false sin token en localStorage', () => {
    const { result } = renderHook(() => useAuth(), { wrapper });
    expect(result.current.isAuthenticated).toBe(false);
  });

  it('retorna login y logout como funciones', () => {
    const { result } = renderHook(() => useAuth(), { wrapper });
    expect(typeof result.current.login).toBe('function');
    expect(typeof result.current.logout).toBe('function');
  });
});
