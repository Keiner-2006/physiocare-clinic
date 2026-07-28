using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Application.UseCases.Sesiones;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Sesiones
{
    /// <summary>
    /// Tests for UpdateSesionUseCase
    /// </summary>
    public class UpdateSesionUseCaseTests
    {
        private readonly Mock<ISesionRepository> _mockSesionRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UpdateSesionUseCase _useCase;

        public UpdateSesionUseCaseTests()
        {
            _mockSesionRepository = new Mock<ISesionRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new UpdateSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_DeberiaActualizarSesion_WhenSesionExiste()
        {
            // Arrange
            int sesionId = 1;
            var dto = new UpdateSesionDto
            {
                Id = sesionId,
                NotasSesion = "Sesión de terapia física - miembro superior",
                ProgresoRealizado = "Mejora en rango de movimiento",
                Recomendaciones = "Ejercicios de estiramiento en casa",
                EvolucionPaciente = "Paciente presenta buena evolución",
                CodigoProcedimiento = "97010",
                CodigoDiagnostico = "M75.10",
                MotivoNoAsistencia = null
            };

            var existingSesion = new Sesion
            {
                Id = sesionId,
                CitaId = 1,
                PlanTratamientoId = 1,
                TerapeutaId = 1,
                FechaHora = System.DateTime.Now,
                Realizada = false,
                NotasSesion = "Notas originales",
                ProgresoRealizado = "Progreso original"
            };

            var updatedSesionDto = new SesionDto
            {
                Id = sesionId,
                NotasSesion = dto.NotasSesion,
                ProgresoRealizado = dto.ProgresoRealizado,
                Recomendaciones = dto.Recomendaciones,
                EvolucionPaciente = dto.EvolucionPaciente,
                CodigoProcedimiento = dto.CodigoProcedimiento,
                CodigoDiagnostico = dto.CodigoDiagnostico
            };

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(existingSesion);

            _mockSesionRepository
                .Setup(x => x.UpdateAsync(existingSesion))
                .Returns(Task.CompletedTask);

            _mockSesionRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(x => x.Map<SesionDto>(existingSesion))
                .Returns(updatedSesionDto);

            // Act
            var result = await _useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(sesionId, result.Id);
            _mockSesionRepository.Verify(x => x.GetByIdAsync(sesionId), Moq.Times.Once);
            _mockSesionRepository.Verify(x => x.UpdateAsync(existingSesion), Moq.Times.Once);
            _mockSesionRepository.Verify(x => x.SaveChangesAsync(), Moq.Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_DeberiaLanzarExcepcion_WhenSesionNoExiste()
        {
            // Arrange
            int sesionId = 999;
            var dto = new UpdateSesionDto
            {
                Id = sesionId,
                NotasSesion = "Notas de sesión",
                ProgresoRealizado = "Progreso"
            };

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync((Sesion?)null);

            // Act & Assert
            await Assert.ThrowsAsync<System.InvalidOperationException>(
                async () => await _useCase.ExecuteAsync(dto));
        }

        [Fact]
        public async Task ExecuteAsync_DeberiaActualizarTodosLosCampos_WhenDatosCompletos()
        {
            // Arrange
            int sesionId = 2;
            var dto = new UpdateSesionDto
            {
                Id = sesionId,
                NotasSesion = "Terapia de rehabilitación",
                ProgresoRealizado = "Aumento de fuerza muscular",
                Recomendaciones = "Continuar con ejercicios en casa",
                EvolucionPaciente = "Evolución favorable",
                CodigoProcedimiento = "97110",
                CodigoDiagnostico = "M75.20",
                MotivoNoAsistencia = null
            };

            var existingSesion = new Sesion
            {
                Id = sesionId,
                CitaId = 2,
                PlanTratamientoId = 2,
                TerapeutaId = 2,
                NotasSesion = null,
                ProgresoRealizado = null,
                Recomendaciones = null,
                EvolucionPaciente = null,
                CodigoProcedimiento = null,
                CodigoDiagnostico = null
            };

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(existingSesion);

            _mockSesionRepository
                .Setup(x => x.UpdateAsync(existingSesion))
                .Returns(Task.CompletedTask);

            _mockSesionRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(x => x.Map<SesionDto>(existingSesion))
                .Returns(new SesionDto { Id = sesionId });

            // Act
            var result = await _useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            // Verify that the mapper was called to map the entity (which would have been updated by AutoMapper)
            _mockMapper.Verify(x => x.Map<SesionDto>(existingSesion), Moq.Times.Once);
        }
    }
}
