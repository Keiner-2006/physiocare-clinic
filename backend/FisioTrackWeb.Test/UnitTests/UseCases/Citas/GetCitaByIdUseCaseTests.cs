using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Citas
{
    public class GetCitaByIdUseCaseTests
    {
        private readonly Mock<ICitaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetCitaByIdUseCase _useCase;

        public GetCitaByIdUseCaseTests()
        {
            _mockRepository = new Mock<ICitaRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetCitaByIdUseCase(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithValidId_ReturnsCitaDto()
        {
            // Arrange
            int citaId = 1;
            var cita = CitaFixture.CreateValidCita(id: citaId);
            var citaDto = CitaFixture.CreateValidCitaDto(id: citaId);
            _mockRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync(cita);
            _mockMapper.Setup(m => m.Map<CitaDto>(cita)).Returns(citaDto);

            // Act
            var result = await _useCase.ExecuteAsync(citaId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(citaId, result!.Id);
            _mockRepository.Verify(r => r.GetByIdAsync(citaId), Times.Once);
            _mockMapper.Verify(m => m.Map<CitaDto>(cita), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            int citaId = 999;
            _mockRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync((FisioTrackWeb.Domain.Entities.Cita)null);

            // Act
            var result = await _useCase.ExecuteAsync(citaId);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.GetByIdAsync(citaId), Times.Once);
            _mockMapper.Verify(m => m.Map<CitaDto>(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Never);
        }
    }
}
