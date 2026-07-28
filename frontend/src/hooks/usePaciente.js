import { useState, useEffect, useCallback } from "react";
import { useAuth } from "./useAuth";
import { pacienteProfileService } from "@/services/pacienteProfileService";

/**
 * Hook personalizado para obtener datos del perfil del paciente actual
 * Maneja carga, errores y proporciona métodos para acciones comunes
 */
export function usePaciente() {
  const { user } = useAuth();
  const pacienteId = user?.personaId;

  // Estados principales
  const [paciente, setPaciente] = useState(null);
  const [citas, setCitas] = useState([]);
  const [planes, setPlanes] = useState([]);
  const [sesiones, setSesiones] = useState([]);
  const [documentos, setDocumentos] = useState([]);
  const [historial, setHistorial] = useState(null);

  // Estados de carga
  const [loadingPerfil, setLoadingPerfil] = useState(false);
  const [loadingCitas, setLoadingCitas] = useState(false);
  const [loadingPlanes, setLoadingPlanes] = useState(false);
  const [loadingSesiones, setLoadingSesiones] = useState(false);
  const [loadingDocumentos, setLoadingDocumentos] = useState(false);
  const [loadingHistorial, setLoadingHistorial] = useState(false);

  // Estados de error
  const [errorPerfil, setErrorPerfil] = useState(null);
  const [errorCitas, setErrorCitas] = useState(null);
  const [errorPlanes, setErrorPlanes] = useState(null);
  const [errorSesiones, setErrorSesiones] = useState(null);
  const [errorDocumentos, setErrorDocumentos] = useState(null);
  const [errorHistorial, setErrorHistorial] = useState(null);

  /**
   * Obtiene el perfil del paciente
   */
  const fetchPerfil = useCallback(async () => {
    if (!pacienteId) return;

    setLoadingPerfil(true);
    setErrorPerfil(null);
    try {
      const data = await pacienteProfileService.getPerfilCompleto(pacienteId);
      setPaciente(data);
    } catch (error) {
      console.error("Error fetching paciente profile:", error);
      setErrorPerfil(error.message || "Error al cargar el perfil");
    } finally {
      setLoadingPerfil(false);
    }
  }, [pacienteId]);

  /**
   * Obtiene las citas del paciente
   */
  const fetchCitas = useCallback(async () => {
    if (!pacienteId) return;

    setLoadingCitas(true);
    setErrorCitas(null);
    try {
      const data = await pacienteProfileService.getCitas(pacienteId);
      setCitas(data || []);
    } catch (error) {
      console.error("Error fetching citas:", error);
      setErrorCitas(error.message || "Error al cargar citas");
    } finally {
      setLoadingCitas(false);
    }
  }, [pacienteId]);

  /**
   * Obtiene los planes de tratamiento del paciente
   */
  const fetchPlanes = useCallback(async () => {
    if (!pacienteId) return;

    setLoadingPlanes(true);
    setErrorPlanes(null);
    try {
      const data = await pacienteProfileService.getPlanes(pacienteId);
      setPlanes(data || []);

      // Cargar sesiones para cada plan
      if (data && data.length > 0) {
        data.forEach((plan) => {
          fetchSesionesById(plan.id);
        });
      }
    } catch (error) {
      console.error("Error fetching planes:", error);
      setErrorPlanes(error.message || "Error al cargar planes");
    } finally {
      setLoadingPlanes(false);
    }
  }, [pacienteId]);

  /**
   * Obtiene sesiones de un plan específico
   */
  const fetchSesionesById = useCallback(async (planId) => {
    setLoadingSesiones(true);
    setErrorSesiones(null);
    try {
      const data = await pacienteProfileService.getSesiones(planId);
      setSesiones((prev) => [...prev, ...data]);
    } catch (error) {
      console.error("Error fetching sesiones:", error);
      setErrorSesiones(error.message || "Error al cargar sesiones");
    } finally {
      setLoadingSesiones(false);
    }
  }, []);

  /**
   * Obtiene documentos del paciente
   */
  const fetchDocumentos = useCallback(async () => {
    if (!pacienteId) return;

    setLoadingDocumentos(true);
    setErrorDocumentos(null);
    try {
      const data = await pacienteProfileService.getDocumentos(pacienteId);
      setDocumentos(data || []);
    } catch (error) {
      console.error("Error fetching documentos:", error);
      setErrorDocumentos(error.message || "Error al cargar documentos");
    } finally {
      setLoadingDocumentos(false);
    }
  }, [pacienteId]);

  /**
   * Obtiene historial clínico
   */
  const fetchHistorial = useCallback(async () => {
    if (!pacienteId) return;

    setLoadingHistorial(true);
    setErrorHistorial(null);
    try {
      const data = await pacienteProfileService.getHistorial(pacienteId);
      setHistorial(data);
    } catch (error) {
      console.error("Error fetching historial:", error);
      setErrorHistorial(error.message || "Error al cargar historial");
    } finally {
      setLoadingHistorial(false);
    }
  }, [pacienteId]);

  /**
   * Cancela una cita
   */
  const cancelarCita = useCallback(
    async (citaId) => {
      try {
        await pacienteProfileService.cancelarCita(citaId);
        // Refrescar lista de citas
        await fetchCitas();
        return true;
      } catch (error) {
        console.error("Error canceling cita:", error);
        throw error;
      }
    },
    [fetchCitas]
  );

  /**
   * Actualiza el perfil del paciente
   */
  const actualizarPerfil = useCallback(
    async (data) => {
      if (!pacienteId) return;

      try {
        await pacienteProfileService.actualizarPerfil(pacienteId, data);
        await fetchPerfil();
        return true;
      } catch (error) {
        console.error("Error updating profile:", error);
        throw error;
      }
    },
    [pacienteId, fetchPerfil]
  );

  /**
   * Refrescar todos los datos
   */
  const refreshAll = useCallback(async () => {
    await Promise.all([
      fetchPerfil(),
      fetchCitas(),
      fetchPlanes(),
      fetchDocumentos(),
      fetchHistorial(),
    ]);
  }, [fetchPerfil, fetchCitas, fetchPlanes, fetchDocumentos, fetchHistorial]);

  // Cargar datos al montar el componente o cuando cambia pacienteId
  useEffect(() => {
    if (pacienteId) {
      refreshAll();
    }
  }, [pacienteId, refreshAll]);

  // Helpers para validar citas próximas
  const citasProximas = citas.filter(
    (cita) => new Date(cita.fecha) > new Date()
  );
  const citasCompletadas = citas.filter(
    (cita) => new Date(cita.fecha) <= new Date()
  );

  // Helpers para planes
  const planesActivos = planes.filter((plan) => plan.estado === "Activo");
  const planesCompletados = planes.filter((plan) => plan.estado === "Completado");

  return {
    // Datos
    paciente,
    citas,
    planes,
    sesiones,
    documentos,
    historial,

    // Helpers
    citasProximas,
    citasCompletadas,
    planesActivos,
    planesCompletados,

    // Estados de carga
    loadingPerfil,
    loadingCitas,
    loadingPlanes,
    loadingSesiones,
    loadingDocumentos,
    loadingHistorial,
    isLoading:
      loadingPerfil ||
      loadingCitas ||
      loadingPlanes ||
      loadingSesiones ||
      loadingDocumentos ||
      loadingHistorial,

    // Estados de error
    errorPerfil,
    errorCitas,
    errorPlanes,
    errorSesiones,
    errorDocumentos,
    errorHistorial,

    // Métodos
    fetchPerfil,
    fetchCitas,
    fetchPlanes,
    fetchSesionesById,
    fetchDocumentos,
    fetchHistorial,
    cancelarCita,
    actualizarPerfil,
    refreshAll,
  };
}
