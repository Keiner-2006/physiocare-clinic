import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, act } from '@testing-library/react';
import { useEspecialidades } from './useEspecialidades';

// ─── Mock del servicio ────────────────────────────────────────────────────────

vi.mock('../services/especialidadesService', () => ({
  default: {
    getAll: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    delete: vi.fn(),
  },
}));

import especialidadesService from '../services/especialidadesService';

const esp1 = { id: 1, nombreEspecialidad: 'Deportiva', descripcion: 'Lesiones deportivas' };
const esp2 = { id: 2, nombreEspecialidad: 'Neurológica', descripcion: 'Sistema nervioso' };

beforeEach(() => {
  vi.clearAllMocks();
});

// ─── Estado inicial ───────────────────────────────────────────────────────────

describe('useEspecialidades — estado inicial', () => {
  it('especialidades empieza como array vacío', () => {
    const { result } = renderHook(() => useEspecialidades());
    expect(result.current.especialidades).toEqual([]);
  });

  it('loading empieza en false', () => {
    const { result } = renderHook(() => useEspecialidades());
    expect(result.current.loading).toBe(false);
  });

  it('error empieza en null', () => {
    const { result } = renderHook(() => useEspecialidades());
    expect(result.current.error).toBeNull();
  });

  it('expone las funciones fetch, create, update, remove', () => {
    const { result } = renderHook(() => useEspecialidades());
    expect(typeof result.current.fetch).toBe('function');
    expect(typeof result.current.create).toBe('function');
    expect(typeof result.current.update).toBe('function');
    expect(typeof result.current.remove).toBe('function');
  });
});

// ─── fetch ────────────────────────────────────────────────────────────────────

describe('useEspecialidades — fetch', () => {
  it('actualiza especialidades con los datos del servicio en éxito', async () => {
    especialidadesService.getAll.mockResolvedValueOnce({ success: true, data: [esp1, esp2] });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.fetch(); });

    expect(result.current.especialidades).toEqual([esp1, esp2]);
  });

  it('establece error cuando el servicio falla', async () => {
    especialidadesService.getAll.mockResolvedValueOnce({ success: false, error: 'Error de red' });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.fetch(); });

    expect(result.current.error).toBe('Error de red');
    expect(result.current.especialidades).toEqual([]);
  });

  it('loading es true durante la carga y false después', async () => {
    let resolvePromise;
    const promise = new Promise((res) => { resolvePromise = res; });
    especialidadesService.getAll.mockReturnValueOnce(promise);

    const { result } = renderHook(() => useEspecialidades());

    act(() => { result.current.fetch(); });
    expect(result.current.loading).toBe(true);

    await act(async () => { resolvePromise({ success: true, data: [] }); });
    expect(result.current.loading).toBe(false);
  });

  it('maneja data null retornando array vacío', async () => {
    especialidadesService.getAll.mockResolvedValueOnce({ success: true, data: null });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.fetch(); });

    expect(result.current.especialidades).toEqual([]);
  });
});

// ─── create ───────────────────────────────────────────────────────────────────

describe('useEspecialidades — create', () => {
  it('agrega la nueva especialidad a la lista', async () => {
    especialidadesService.getAll.mockResolvedValueOnce({ success: true, data: [esp1] });
    especialidadesService.create.mockResolvedValueOnce({ success: true, data: esp2 });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.fetch(); });
    await act(async () => { await result.current.create(esp2); });

    expect(result.current.especialidades).toHaveLength(2);
    expect(result.current.especialidades[1]).toEqual(esp2);
  });

  it('establece error si create falla', async () => {
    especialidadesService.create.mockResolvedValueOnce({ success: false, error: 'Ya existe' });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.create({ nombreEspecialidad: 'Duplicada' }); });

    expect(result.current.error).toBe('Ya existe');
  });

  it('retorna el resultado del servicio', async () => {
    especialidadesService.create.mockResolvedValueOnce({ success: true, data: esp1 });

    const { result } = renderHook(() => useEspecialidades());
    let retorno;
    await act(async () => { retorno = await result.current.create(esp1); });

    expect(retorno.success).toBe(true);
  });
});

// ─── update ───────────────────────────────────────────────────────────────────

describe('useEspecialidades — update', () => {
  it('actualiza la especialidad en la lista', async () => {
    especialidadesService.getAll.mockResolvedValueOnce({ success: true, data: [esp1, esp2] });
    const esp1Actualizada = { ...esp1, nombreEspecialidad: 'Deportiva Avanzada' };
    especialidadesService.update.mockResolvedValueOnce({ success: true, data: esp1Actualizada });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.fetch(); });
    await act(async () => { await result.current.update(1, esp1Actualizada); });

    expect(result.current.especialidades[0].nombreEspecialidad).toBe('Deportiva Avanzada');
    expect(result.current.especialidades).toHaveLength(2);
  });

  it('establece error si update falla', async () => {
    especialidadesService.update.mockResolvedValueOnce({ success: false, error: 'No encontrado' });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.update(99, {}); });

    expect(result.current.error).toBe('No encontrado');
  });
});

// ─── remove ───────────────────────────────────────────────────────────────────

describe('useEspecialidades — remove', () => {
  it('elimina la especialidad de la lista', async () => {
    especialidadesService.getAll.mockResolvedValueOnce({ success: true, data: [esp1, esp2] });
    especialidadesService.delete.mockResolvedValueOnce({ success: true });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.fetch(); });
    await act(async () => { await result.current.remove(1); });

    expect(result.current.especialidades).toHaveLength(1);
    expect(result.current.especialidades[0].id).toBe(2);
  });

  it('establece error si delete falla', async () => {
    especialidadesService.delete.mockResolvedValueOnce({ success: false, error: 'No se puede eliminar' });

    const { result } = renderHook(() => useEspecialidades());
    await act(async () => { await result.current.remove(1); });

    expect(result.current.error).toBe('No se puede eliminar');
  });
});
