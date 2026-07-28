import api, { apiJson } from './api';

const ApiUrl = '/api/Especialidades';

class EspecialidadesService {
  // Obtener todas las especialidades
  getAll = async () => {
    try {
      const data = await apiJson(ApiUrl);
      return {
        success: true,
        data: data,
      };
    } catch (error) {
      return {
        success: false,
        error: error.response?.data?.message || 'Error al obtener especialidades',
      };
    }
  };

  // Crear nueva especialidad
  create = async (especialidad) => {
    try {
      const response = await api.post(ApiUrl, {
        nombreEspecialidad: especialidad.nombreEspecialidad,
        descripcion: especialidad.descripcion,
      });
      return {
        success: true,
        data: response.data,
        message: 'Especialidad creada exitosamente',
      };
    } catch (error) {
      return {
        success: false,
        error: error.response?.data?.message || 'Error al crear especialidad',
      };
    }
  };


}

export default new EspecialidadesService();
