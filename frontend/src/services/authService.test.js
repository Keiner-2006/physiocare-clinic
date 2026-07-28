import { describe, it, expect, vi, beforeEach } from 'vitest';
import { authService } from './authService';

// ─── Mocks ────────────────────────────────────────────────────────────────────

vi.mock('./api', () => ({
  apiJson: vi.fn(),
  setToken: vi.fn(),
  clearSession: vi.fn(),
}));

import { apiJson, clearSession } from './api';

beforeEach(() => {
  vi.clearAllMocks();
});

// ─── login ────────────────────────────────────────────────────────────────────

describe('authService.login', () => {
  it('llama a apiJson con el endpoint correcto', async () => {
    apiJson.mockResolvedValueOnce({ token: 'jwt', rolId: 1, personaId: 5 });

    await authService.login({ email: 'admin@test.com', password: '1234' });

    expect(apiJson).toHaveBeenCalledWith(
      '/api/Usuarios/login',
      expect.objectContaining({ method: 'POST' })
    );
  });

  it('envía email y password en el body', async () => {
    apiJson.mockResolvedValueOnce({ token: 'jwt', rolId: 1, personaId: 5 });

    await authService.login({ email: 'user@test.com', password: 'secret' });

    expect(apiJson).toHaveBeenCalledWith(
      expect.any(String),
      expect.objectContaining({
        body: { email: 'user@test.com', password: 'secret' },
      })
    );
  });

  it('retorna los datos del backend (token, rolId, personaId)', async () => {
    const respuesta = { token: 'mi-jwt', rolId: 2, personaId: 10 };
    apiJson.mockResolvedValueOnce(respuesta);

    const resultado = await authService.login({ email: 'a@b.com', password: 'x' });

    expect(resultado).toEqual(respuesta);
  });

  it('propaga el error si apiJson falla', async () => {
    apiJson.mockRejectedValueOnce(new Error('Credenciales inválidas'));

    await expect(
      authService.login({ email: 'x@x.com', password: 'wrong' })
    ).rejects.toThrow('Credenciales inválidas');
  });

  it('propaga el status del error HTTP', async () => {
    const err = new Error('No autorizado');
    err.status = 401;
    apiJson.mockRejectedValueOnce(err);

    try {
      await authService.login({ email: 'x@x.com', password: 'wrong' });
    } catch (e) {
      expect(e.status).toBe(401);
    }
  });
});

// ─── logout ───────────────────────────────────────────────────────────────────

describe('authService.logout', () => {
  it('llama a clearSession', () => {
    authService.logout();
    expect(clearSession).toHaveBeenCalledOnce();
  });

  it('no lanza errores', () => {
    expect(() => authService.logout()).not.toThrow();
  });
});
