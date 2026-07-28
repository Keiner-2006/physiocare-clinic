using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Citas
{
    public class UpdateCitaStatusUseCaseTests
    {
        private readonly Mock<ICitaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UpdateCitaStatusUseCase _useCase;

        public UpdateCitaStatusUseCaseTests()
        {
            _mockRepository = new Mock<ICitaRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new UpdateCitaStatusUseCase(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithValidData_ReturnsUpdatedCitaDto()
        {
            // Arrange
            int citaId = 1;
            var cita = CitaFixture.CreateValidCita(id: citaId);
            var dto = new UpdateCitaStatusDto { EstadoCitaId = 2, MotivoCancelacion = null };
            var updatedDto = CitaFixture.CreateValidCitaDto(id: citaId);
            _mockRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync(cita);
            _mockMapper.Setup(m => m.Map<CitaDto>(cita)).Returns(updatedDto);

            // Act
            var result = await _useCase.ExecuteAsync(citaId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(citaId, result!.Id);
            _mockRepository.Verify(r => r.GetByIdAsync(citaId), Times.Once);
            _mockRepository.Verify(r => r.UpdateAsync(cita), Times.Once);
            _mockMapper.Verify(m => m.Map<CitaDto>(cita), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            int citaId = 999;
            var dto = new UpdateCitaStatusDto { EstadoCitaId = 2, MotivoCancelacion = null };
            _mockRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync((Cita)null);

            // Act
            var result = await _useCase.ExecuteAsync(citaId, dto);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.GetByIdAsync(citaId), Times.Once);
        }
    }
}
