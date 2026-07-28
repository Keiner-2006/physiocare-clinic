import { useState, useCallback } from 'react';
import especialidadesService from '../services/especialidadesService';

export function useEspecialidades() {
  const [especialidades, setEspecialidades] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetch = useCallback(async () => {
    setLoading(true);
    setError(null);
    const result = await especialidadesService.getAll();
    if (result.success) {
      setEspecialidades(result.data || []);
    } else {
      setError(result.error);
    }
    setLoading(false);
  }, []);

  const create = useCallback(async (especialidad) => {
    setError(null);
    const result = await especialidadesService.create(especialidad);
    if (result.success) {
      setEspecialidades((prev) => [...prev, result.data]);
    } else {
      setError(result.error);
    }
    return result;
  }, []);

  const update = useCallback(async (id, especialidad) => {
    setError(null);
    const result = await especialidadesService.update(id, especialidad);
    if (result.success) {
      setEspecialidades((prev) =>
        prev.map((e) => (e.id === id ? result.data : e))
      );
    } else {
      setError(result.error);
    }
    return result;
  }, []);

  const remove = useCallback(async (id) => {
    setError(null);
    const result = await especialidadesService.delete(id);
    if (result.success) {
      setEspecialidades((prev) => prev.filter((e) => e.id !== id));
    } else {
      setError(result.error);
    }
    return result;
  }, []);

  return {
    especialidades,
    loading,
    error,
    fetch,
    create,
    update,
    remove,
  };
}
