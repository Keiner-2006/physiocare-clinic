import { describe, it, expect, vi, beforeEach } from 'vitest';
import { citasService } from './citasService';

// ─── Mocks ────────────────────────────────────────────────────────────────────

vi.mock('./api', () => ({
  apiJson: vi.fn(),
}));

import { apiJson } from './api';

beforeEach(() => {
  vi.clearAllMocks();
});

// ─── getAll ───────────────────────────────────────────────────────────────────

describe('citasService.getAll', () => {
  it('llama a GET /api/Citas', () => {
    apiJson.mockResolvedValueOnce([]);
    citasService.getAll();
    expect(apiJson).toHaveBeenCalledWith('/api/Citas');
  });

  it('retorna la lista de citas', async () => {
    const citas = [{ id: 1 }, { id: 2 }];
    apiJson.mockResolvedValueOnce(citas);
    const result = await citasService.getAll();
    expect(result).toEqual(citas);
  });
});

// ─── getById ──────────────────────────────────────────────────────────────────

describe('citasService.getById', () => {
  it('llama a GET /api/Citas/{id}', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.getById(42);
    expect(apiJson).toHaveBeenCalledWith('/api/Citas/42');
  });

  it('retorna la cita correcta', async () => {
    const cita = { id: 42, fecha: '2025-06-01' };
    apiJson.mockResolvedValueOnce(cita);
    expect(await citasService.getById(42)).toEqual(cita);
  });
});

// ─── create ───────────────────────────────────────────────────────────────────

describe('citasService.create', () => {
  it('llama a POST /api/Citas con los datos', () => {
    const datos = { pacienteId: 1, fecha: '2025-07-01', tipoCitaId: 1 };
    apiJson.mockResolvedValueOnce({ id: 99, ...datos });
    citasService.create(datos);
    expect(apiJson).toHaveBeenCalledWith('/api/Citas', {
      method: 'POST',
      body: datos,
    });
  });

  it('retorna la cita creada', async () => {
    const datos = { pacienteId: 1, fecha: '2025-07-01' };
    const creada = { id: 99, ...datos };
    apiJson.mockResolvedValueOnce(creada);
    const result = await citasService.create(datos);
    expect(result.id).toBe(99);
  });
});

// ─── cancel ───────────────────────────────────────────────────────────────────

describe('citasService.cancel', () => {
  it('llama a PATCH /api/Citas/{id}/status', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.cancel(5, 'El paciente no puede asistir');
    expect(apiJson).toHaveBeenCalledWith('/api/Citas/5/status', {
      method: 'PATCH',
      body: expect.objectContaining({ estadoCitaId: 3 }),
    });
  });

  it('envía estadoCitaId=3 (Cancelada)', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.cancel(5, 'Motivo');
    const [, opts] = apiJson.mock.calls[0];
    expect(opts.body.estadoCitaId).toBe(3);
  });

  it('envía el motivo de cancelación', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.cancel(5, 'No puede asistir');
    const [, opts] = apiJson.mock.calls[0];
    expect(opts.body.motivoCancelacion).toBe('No puede asistir');
  });
});

// ─── updateStatus ─────────────────────────────────────────────────────────────

describe('citasService.updateStatus', () => {
  it('llama a PATCH /api/Citas/{id}/status', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.updateStatus(10, 2);
    expect(apiJson).toHaveBeenCalledWith('/api/Citas/10/status', {
      method: 'PATCH',
      body: expect.objectContaining({ estadoCitaId: 2 }),
    });
  });

  it('envía el estadoCitaId correcto', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.updateStatus(10, 2, null);
    const [, opts] = apiJson.mock.calls[0];
    expect(opts.body.estadoCitaId).toBe(2);
  });

  it('envía motivoCancelacion null por defecto', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.updateStatus(10, 2);
    const [, opts] = apiJson.mock.calls[0];
    expect(opts.body.motivoCancelacion).toBeNull();
  });

  it('envía motivoCancelacion cuando se pasa', () => {
    apiJson.mockResolvedValueOnce({});
    citasService.updateStatus(10, 3, 'Urgencia');
    const [, opts] = apiJson.mock.calls[0];
    expect(opts.body.motivoCancelacion).toBe('Urgencia');
  });

  it('propaga el error si falla', async () => {
    apiJson.mockRejectedValueOnce(new Error('Server error'));
    await expect(citasService.updateStatus(10, 2)).rejects.toThrow('Server error');
  });
});
