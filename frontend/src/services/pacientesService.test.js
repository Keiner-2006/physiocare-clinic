import { describe, it, expect, vi, beforeEach } from 'vitest';
import { pacientesService } from './pacientesService';

// ─── Mocks ────────────────────────────────────────────────────────────────────

vi.mock('./api', () => ({
  apiJson: vi.fn(),
}));

import { apiJson } from './api';

beforeEach(() => {
  vi.clearAllMocks();
});

// ─── getAll ───────────────────────────────────────────────────────────────────

describe('pacientesService.getAll', () => {
  it('llama a GET /api/Pacientes', () => {
    apiJson.mockResolvedValueOnce([]);
    pacientesService.getAll();
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes');
  });

  it('retorna la lista de pacientes', async () => {
    const lista = [{ id: 1, nombre: 'Juan' }, { id: 2, nombre: 'Ana' }];
    apiJson.mockResolvedValueOnce(lista);
    const result = await pacientesService.getAll();
    expect(result).toEqual(lista);
  });
});

// ─── getById ──────────────────────────────────────────────────────────────────

describe('pacientesService.getById', () => {
  it('llama a GET /api/Pacientes/{id}', () => {
    apiJson.mockResolvedValueOnce({});
    pacientesService.getById(5);
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes/5');
  });

  it('retorna el paciente correcto', async () => {
    const paciente = { id: 5, nombre: 'Carlos' };
    apiJson.mockResolvedValueOnce(paciente);
    const result = await pacientesService.getById(5);
    expect(result).toEqual(paciente);
  });

  it('propaga error si el paciente no existe', async () => {
    const err = new Error('No encontrado');
    err.status = 404;
    apiJson.mockRejectedValueOnce(err);
    await expect(pacientesService.getById(999)).rejects.toThrow('No encontrado');
  });
});

// ─── create ───────────────────────────────────────────────────────────────────

describe('pacientesService.create', () => {
  it('llama a POST /api/Pacientes con los datos', () => {
    const datos = { nombre: 'Nuevo', apellido: 'Paciente' };
    apiJson.mockResolvedValueOnce({ id: 10, ...datos });
    pacientesService.create(datos);
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes', {
      method: 'POST',
      body: datos,
    });
  });

  it('retorna el paciente creado con su id', async () => {
    const datos = { nombre: 'Nuevo' };
    const creado = { id: 10, ...datos };
    apiJson.mockResolvedValueOnce(creado);
    const result = await pacientesService.create(datos);
    expect(result.id).toBe(10);
  });
});

// ─── update ───────────────────────────────────────────────────────────────────

describe('pacientesService.update', () => {
  it('llama a PUT /api/Pacientes/{id} con los datos', () => {
    const datos = { nombre: 'Actualizado' };
    apiJson.mockResolvedValueOnce({});
    pacientesService.update(3, datos);
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes/3', {
      method: 'PUT',
      body: datos,
    });
  });
});

// ─── getCitas ─────────────────────────────────────────────────────────────────

describe('pacientesService.getCitas', () => {
  it('llama a GET /api/Pacientes/{id}/citas', () => {
    apiJson.mockResolvedValueOnce([]);
    pacientesService.getCitas(7);
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes/7/citas');
  });

  it('retorna las citas del paciente', async () => {
    const citas = [{ id: 1, fecha: '2025-01-01' }];
    apiJson.mockResolvedValueOnce(citas);
    const result = await pacientesService.getCitas(7);
    expect(result).toEqual(citas);
  });
});

// ─── getPlanes ────────────────────────────────────────────────────────────────

describe('pacientesService.getPlanes', () => {
  it('llama a GET /api/Pacientes/{id}/planes', () => {
    apiJson.mockResolvedValueOnce([]);
    pacientesService.getPlanes(7);
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes/7/planes');
  });
});

// ─── getDocumentos ────────────────────────────────────────────────────────────

describe('pacientesService.getDocumentos', () => {
  it('llama a GET /api/Pacientes/{id}/documentos', () => {
    apiJson.mockResolvedValueOnce([]);
    pacientesService.getDocumentos(7);
    expect(apiJson).toHaveBeenCalledWith('/api/Pacientes/7/documentos');
  });
});
