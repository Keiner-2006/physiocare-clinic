using FisioTrackWeb.Application.DTOs.Sesiones;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class RecursosUtilizadosDtoTests
    {
        [Fact]
        public void RecursoUtilizadoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new RecursoUtilizadoDto
            {
                Id = 1,
                RecursoTerapiaId = 5,
                NombreRecurso = "Bandas Elásticas",
                CantidadUtilizada = 3
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal(5, dto.RecursoTerapiaId);
            Assert.Equal("Bandas Elásticas", dto.NombreRecurso);
            Assert.Equal(3, dto.CantidadUtilizada);
        }

        [Fact]
        public void CreateRecursoUtilizadoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreateRecursoUtilizadoDto
            {
                RecursoTerapiaId = 5,
                CantidadUtilizada = 2
            };

            // Assert
            Assert.Equal(5, dto.RecursoTerapiaId);
            Assert.Equal(2, dto.CantidadUtilizada);
        }

        [Fact]
        public void SesionConRecursosDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new SesionConRecursosDto
            {
                Id = 1,
                CitaId = 2,
                PlanTratamientoId = 3,
                FisioterapeutaId = 4,
                NotasSesion = "Nota de prueba",
                SalaId = 1,
                Realizada = true,
                Estado = "Completada",
                RecursosUtilizados = new System.Collections.Generic.List<RecursoUtilizadoDto>
                {
                    new RecursoUtilizadoDto { Id = 1, RecursoTerapiaId = 1, NombreRecurso = "Camilla", CantidadUtilizada = 1 }
                }
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.True(dto.Realizada);
            Assert.NotNull(dto.RecursosUtilizados);
            Assert.Single(dto.RecursosUtilizados);
            Assert.Equal("Camilla", dto.RecursosUtilizados[0].NombreRecurso);
        }
    }
}
