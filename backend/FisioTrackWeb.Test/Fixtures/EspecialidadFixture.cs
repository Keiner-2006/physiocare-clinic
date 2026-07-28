using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class EspecialidadFixture
    {
        // Entidades
        public static Especialidad CreateEspecialidad(
            int id = 1, 
            string nombreEspecialidad = "Fisioterapia Respiratoria",
            string descripcion = "Tratamiento de enfermedades respiratorias")
        {
            return new Especialidad
            {
                Id = id,
                NombreEspecialidad = nombreEspecialidad,
                Descripcion = descripcion
            };
        }

        public static IEnumerable<Especialidad> CreateMultipleEspecialidades()
        {
            return new List<Especialidad>
            {
                new Especialidad { Id = 1, NombreEspecialidad = "Fisioterapia Respiratoria", Descripcion = "Tratamiento respiratorio" },
                new Especialidad { Id = 2, NombreEspecialidad = "Fisioterapia Neurológica", Descripcion = "Tratamiento neurológico" },
                new Especialidad { Id = 3, NombreEspecialidad = "Fisioterapia Deportiva", Descripcion = "Tratamiento deportivo" }
            };
        }

        // DTOs
        public static EspecialidadDto CreateEspecialidadDto(
            int id = 1,
            string nombreEspecialidad = "Fisioterapia Respiratoria",
            string descripcion = "Tratamiento de enfermedades respiratorias")
        {
            return new EspecialidadDto
            {
                Id = id,
                NombreEspecialidad = nombreEspecialidad,
                Descripcion = descripcion
            };
        }

        public static IEnumerable<EspecialidadDto> CreateMultipleEspecialidadesDto()
        {
            return new List<EspecialidadDto>
            {
                new EspecialidadDto { Id = 1, NombreEspecialidad = "Fisioterapia Respiratoria", Descripcion = "Tratamiento respiratorio" },
                new EspecialidadDto { Id = 2, NombreEspecialidad = "Fisioterapia Neurológica", Descripcion = "Tratamiento neurológico" },
                new EspecialidadDto { Id = 3, NombreEspecialidad = "Fisioterapia Deportiva", Descripcion = "Tratamiento deportivo" }
            };
        }

        public static CreateEspecialidadDto CreateCreateEspecialidadDto(
            string nombreEspecialidad = "Fisioterapia Respiratoria",
            string descripcion = "Tratamiento de enfermedades respiratorias")
        {
            return new CreateEspecialidadDto
            {
                NombreEspecialidad = nombreEspecialidad,
                Descripcion = descripcion
            };
        }
    }
}
