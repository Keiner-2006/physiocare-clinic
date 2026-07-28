import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, act, waitFor } from '@testing-library/react';
import { usePaciente } from './usePaciente';

// ─── Mocks ────────────────────────────────────────────────────────────────────

vi.mock('./useAuth', () => ({
  useAuth: vi.fn(),
}));

vi.mock('@/services/pacienteProfileService', () => ({
  pacienteProfileService: {
    getPerfilCompleto: vi.fn(),
    getCitas: vi.fn(),
    getPlanes: vi.fn(),
    getSesiones: vi.fn(),
    getDocumentos: vi.fn(),
    getHistorial: vi.fn(),
    cancelarCita: vi.fn(),
    actualizarPerfil: vi.fn(),
  },
}));

import { useAuth } from './useAuth';
import { pacienteProfileService } from '@/services/pacienteProfileService';

// ─── Helpers ──────────────────────────────────────────────────────────────────

function silenciarErrores() {
  vi.spyOn(console, 'error').mockImplementation(() => {});
}

function setupAuth(pacienteId = 42) {
  useAuth.mockReturnValue({ user: { personaId: pacienteId } });
}

function setupServiciosVacios() {
  pacienteProfileService.getPerfilCompleto.mockResolvedValue({ nombre: 'Juan' });
  pacienteProfileService.getCitas.mockResolvedValue([]);
  pacienteProfileService.getPlanes.mockResolvedValue([]);
  pacienteProfileService.getDocumentos.mockResolvedValue([]);
  pacienteProfileService.getHistorial.mockResolvedValue(null);
}

beforeEach(() => {
  vi.clearAllMocks();
  silenciarErrores();
});

// ─── Sin pacienteId ───────────────────────────────────────────────────────────

describe('usePaciente — sin pacienteId', () => {
  it('no llama a ningún servicio si no hay pacienteId', () => {
    useAuth.mockReturnValue({ user: null });

    renderHook(() => usePaciente());

    expect(pacienteProfileService.getPerfilCompleto).not.toHaveBeenCalled();
    expect(pacienteProfileService.getCitas).not.toHaveBeenCalled();
  });

  it('retorna estado inicial vacío', () => {
    useAuth.mockReturnValue({ user: null });

    const { result } = renderHook(() => usePaciente());

    expect(result.current.paciente).toBeNull();
    expect(result.current.citas).toEqual([]);
    expect(result.current.planes).toEqual([]);
    expect(result.current.documentos).toEqual([]);
    expect(result.current.historial).toBeNull();
  });
});

// ─── fetchPerfil ──────────────────────────────────────────────────────────────

describe('usePaciente — fetchPerfil', () => {
  it('establece paciente con los datos recibidos', async () => {
    setupAuth(42);
    setupServiciosVacios();
    const perfilEsperado = { nombre: 'Carlos', apellido: 'López' };
    pacienteProfileService.getPerfilCompleto.mockResolvedValue(perfilEsperado);

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingPerfil).toBe(false));

    expect(result.current.paciente).toEqual(perfilEsperado);
  });

  it('establece errorPerfil si el servicio lanza error', async () => {
    setupAuth(42);
    pacienteProfileService.getPerfilCompleto.mockRejectedValue(new Error('Sin conexión'));
    pacienteProfileService.getCitas.mockResolvedValue([]);
    pacienteProfileService.getPlanes.mockResolvedValue([]);
    pacienteProfileService.getDocumentos.mockResolvedValue([]);
    pacienteProfileService.getHistorial.mockResolvedValue(null);

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingPerfil).toBe(false));

    expect(result.current.errorPerfil).toBe('Sin conexión');
    expect(result.current.paciente).toBeNull();
  });
});

// ─── fetchCitas y computed ────────────────────────────────────────────────────

describe('usePaciente — citas y computed values', () => {
  it('separa citasProximas y citasCompletadas por fecha', async () => {
    setupAuth(42);

    const futuro = new Date();
    futuro.setFullYear(futuro.getFullYear() + 1);
    const pasado = new Date();
    pasado.setFullYear(pasado.getFullYear() - 1);

    const citaFutura = { id: 1, fecha: futuro.toISOString() };
    const citaPasada = { id: 2, fecha: pasado.toISOString() };

    pacienteProfileService.getPerfilCompleto.mockResolvedValue({});
    pacienteProfileService.getCitas.mockResolvedValue([citaFutura, citaPasada]);
    pacienteProfileService.getPlanes.mockResolvedValue([]);
    pacienteProfileService.getDocumentos.mockResolvedValue([]);
    pacienteProfileService.getHistorial.mockResolvedValue(null);

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingCitas).toBe(false));

    expect(result.current.citasProximas).toHaveLength(1);
    expect(result.current.citasProximas[0].id).toBe(1);
    expect(result.current.citasCompletadas).toHaveLength(1);
    expect(result.current.citasCompletadas[0].id).toBe(2);
  });

  it('establece errorCitas si el servicio lanza error', async () => {
    setupAuth(42);
    pacienteProfileService.getPerfilCompleto.mockResolvedValue({});
    pacienteProfileService.getCitas.mockRejectedValue(new Error('Error citas'));
    pacienteProfileService.getPlanes.mockResolvedValue([]);
    pacienteProfileService.getDocumentos.mockResolvedValue([]);
    pacienteProfileService.getHistorial.mockResolvedValue(null);

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingCitas).toBe(false));

    expect(result.current.errorCitas).toBe('Error citas');
  });
});

// ─── planes y computed ────────────────────────────────────────────────────────

describe('usePaciente — planes y computed values', () => {
  it('separa planesActivos y planesCompletados por estado', async () => {
    setupAuth(42);

    const planActivo = { id: 1, estado: 'Activo' };
    const planCompletado = { id: 2, estado: 'Completado' };

    pacienteProfileService.getPerfilCompleto.mockResolvedValue({});
    pacienteProfileService.getCitas.mockResolvedValue([]);
    pacienteProfileService.getPlanes.mockResolvedValue([planActivo, planCompletado]);
    pacienteProfileService.getSesiones.mockResolvedValue([]);
    pacienteProfileService.getDocumentos.mockResolvedValue([]);
    pacienteProfileService.getHistorial.mockResolvedValue(null);

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingPlanes).toBe(false));

    expect(result.current.planesActivos).toHaveLength(1);
    expect(result.current.planesActivos[0].id).toBe(1);
    expect(result.current.planesCompletados).toHaveLength(1);
    expect(result.current.planesCompletados[0].id).toBe(2);
  });
});

// ─── cancelarCita ─────────────────────────────────────────────────────────────

describe('usePaciente — cancelarCita', () => {
  it('llama al servicio cancelarCita y refresca las citas', async () => {
    setupAuth(42);
    setupServiciosVacios();

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingCitas).toBe(false));

    pacienteProfileService.cancelarCita.mockResolvedValue(true);
    pacienteProfileService.getCitas.mockResolvedValue([]);

    await act(async () => {
      await result.current.cancelarCita(5);
    });

    expect(pacienteProfileService.cancelarCita).toHaveBeenCalledWith(5);
  });

  it('retorna true al cancelar exitosamente', async () => {
    setupAuth(42);
    setupServiciosVacios();

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingCitas).toBe(false));

    pacienteProfileService.cancelarCita.mockResolvedValue(true);
    pacienteProfileService.getCitas.mockResolvedValue([]);

    let retorno;
    await act(async () => {
      retorno = await result.current.cancelarCita(5);
    });

    expect(retorno).toBe(true);
  });

  it('propaga el error si el servicio falla', async () => {
    setupAuth(42);
    setupServiciosVacios();

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.loadingCitas).toBe(false));

    pacienteProfileService.cancelarCita.mockRejectedValue(new Error('No se puede cancelar'));

    await expect(
      act(async () => { await result.current.cancelarCita(5); })
    ).rejects.toThrow('No se puede cancelar');
  });
});

// ─── isLoading combinado ──────────────────────────────────────────────────────

describe('usePaciente — isLoading', () => {
  it('isLoading es false cuando todas las cargas terminan', async () => {
    setupAuth(42);
    setupServiciosVacios();

    const { result } = renderHook(() => usePaciente());
    await waitFor(() => expect(result.current.isLoading).toBe(false));

    expect(result.current.isLoading).toBe(false);
  });
});
