import { describe, it, expect, beforeEach, vi, afterEach } from 'vitest';
import { getToken, setToken, clearSession, apiFetch, apiJson } from './api';

// ─── Mock global.fetch ────────────────────────────────────────────────────────

const mockFetch = vi.fn();
vi.stubGlobal('fetch', mockFetch);

// Helper para construir respuestas mock
function fakeResponse({ status = 200, ok = true, body = null, contentType = 'application/json' } = {}) {
  return {
    status,
    ok,
    headers: { get: (key) => (key === 'content-type' ? contentType : null) },
    json: () => Promise.resolve(body),
    text: () => Promise.resolve(typeof body === 'string' ? body : JSON.stringify(body)),
  };
}

// Silenciar console.log durante los tests
beforeEach(() => {
  vi.spyOn(console, 'log').mockImplementation(() => {});
  localStorage.clear();
  mockFetch.mockClear();
});

afterEach(() => {
  vi.restoreAllMocks();
});

// ─── getToken ─────────────────────────────────────────────────────────────────

describe('getToken', () => {
  it('retorna null cuando no hay token en localStorage', () => {
    expect(getToken()).toBeNull();
  });

  it('retorna el token guardado en localStorage', () => {
    localStorage.setItem('token', 'mi-jwt-123');
    expect(getToken()).toBe('mi-jwt-123');
  });
});

// ─── setToken ─────────────────────────────────────────────────────────────────

describe('setToken', () => {
  it('guarda el token en localStorage', () => {
    setToken('nuevo-token');
    expect(localStorage.getItem('token')).toBe('nuevo-token');
  });

  it('no hace nada si el token es null', () => {
    setToken(null);
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('no hace nada si el token es string vacío', () => {
    setToken('');
    expect(localStorage.getItem('token')).toBeNull();
  });
});

// ─── clearSession ─────────────────────────────────────────────────────────────

describe('clearSession', () => {
  it('limpia todos los items de localStorage', () => {
    localStorage.setItem('token', 'tok');
    localStorage.setItem('rol', '1');
    localStorage.setItem('personaId', '5');

    clearSession();

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('rol')).toBeNull();
    expect(localStorage.getItem('personaId')).toBeNull();
  });
});

// ─── apiFetch ─────────────────────────────────────────────────────────────────

describe('apiFetch', () => {
  it('agrega el header Authorization cuando hay token', async () => {
    localStorage.setItem('token', 'jwt-test');
    mockFetch.mockResolvedValueOnce(fakeResponse());

    await apiFetch('/api/test');

    const [, options] = mockFetch.mock.calls[0];
    expect(options.headers.get('Authorization')).toBe('Bearer jwt-test');
  });

  it('NO agrega Authorization si no hay token', async () => {
    mockFetch.mockResolvedValueOnce(fakeResponse());

    await apiFetch('/api/test');

    const [, options] = mockFetch.mock.calls[0];
    expect(options.headers.get('Authorization')).toBeNull();
  });

  it('serializa el body objeto a JSON string', async () => {
    mockFetch.mockResolvedValueOnce(fakeResponse());

    await apiFetch('/api/test', { method: 'POST', body: { nombre: 'Juan' } });

    const [, options] = mockFetch.mock.calls[0];
    expect(options.body).toBe('{"nombre":"Juan"}');
  });

  it('establece Content-Type application/json para body objeto', async () => {
    mockFetch.mockResolvedValueOnce(fakeResponse());

    await apiFetch('/api/test', { method: 'POST', body: { nombre: 'Juan' } });

    const [, options] = mockFetch.mock.calls[0];
    expect(options.headers.get('Content-Type')).toBe('application/json');
  });

  it('no serializa FormData', async () => {
    mockFetch.mockResolvedValueOnce(fakeResponse());
    const formData = new FormData();
    formData.append('archivo', 'datos');

    await apiFetch('/api/upload', { method: 'POST', body: formData });

    const [, options] = mockFetch.mock.calls[0];
    expect(options.body).toBeInstanceOf(FormData);
  });

  it('retorna la respuesta del fetch', async () => {
    mockFetch.mockResolvedValueOnce(fakeResponse({ status: 200 }));

    const result = await apiFetch('/api/test');
    expect(result.status).toBe(200);
  });

  it('llama a fetch incluyendo el path correcto en la URL', async () => {
    mockFetch.mockResolvedValueOnce(fakeResponse());

    await apiFetch('/api/pacientes');

    const [url] = mockFetch.mock.calls[0];
    expect(url).toContain('/api/pacientes');
  });
});

// ─── apiJson ──────────────────────────────────────────────────────────────────

describe('apiJson', () => {
  it('retorna el JSON parseado en respuesta exitosa', async () => {
    const datos = { id: 1, nombre: 'Juan' };
    mockFetch.mockResolvedValueOnce(fakeResponse({ body: datos }));

    const result = await apiJson('/api/pacientes/1');
    expect(result).toEqual(datos);
  });

  it('lanza error en respuesta no-ok (404)', async () => {
    mockFetch.mockResolvedValueOnce(
      fakeResponse({ status: 404, ok: false, body: { message: 'No encontrado' } })
    );

    await expect(apiJson('/api/pacientes/999')).rejects.toThrow('No encontrado');
  });

  it('adjunta el status al error lanzado', async () => {
    mockFetch.mockResolvedValueOnce(
      fakeResponse({ status: 401, ok: false, body: { message: 'No autorizado' } })
    );

    try {
      await apiJson('/api/pacientes');
    } catch (e) {
      expect(e.status).toBe(401);
    }
  });

  it('lanza error con mensaje genérico si la respuesta no tiene message', async () => {
    mockFetch.mockResolvedValueOnce(
      fakeResponse({ status: 500, ok: false, body: { error: 'Internal' } })
    );

    await expect(apiJson('/api/test')).rejects.toThrow('Error de solicitud');
  });

  it('retorna texto plano cuando Content-Type no es JSON', async () => {
    mockFetch.mockResolvedValueOnce(
      fakeResponse({ body: 'texto plano', contentType: 'text/plain' })
    );

    const result = await apiJson('/api/test');
    expect(result).toBe('texto plano');
  });

  it('adjunta data al error lanzado', async () => {
    const errorData = { message: 'Forbidden', detalles: 'sin permisos' };
    mockFetch.mockResolvedValueOnce(
      fakeResponse({ status: 403, ok: false, body: errorData })
    );

    try {
      await apiJson('/api/admin');
    } catch (e) {
      expect(e.data).toEqual(errorData);
    }
  });
});
