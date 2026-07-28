using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using System.Linq;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Citas
{
    public class GetCitasByPacienteUseCaseTests
    {
        private readonly Mock<ICitaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetCitasByPacienteUseCase _useCase;

        public GetCitasByPacienteUseCaseTests()
        {
            _mockRepository = new Mock<ICitaRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetCitasByPacienteUseCase(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithValidPaciente_ReturnsCitas()
        {
            // Arrange
            int pacienteId = 1;
            var citas = CitaFixture.CreateMultipleCitas(3);
            var citasDto = CitaFixture.CreateMultipleCitasDto(3);

            _mockRepository.Setup(r => r.GetByPacienteIdAsync(pacienteId)).ReturnsAsync(citas);
            _mockMapper.Setup(m => m.Map<IEnumerable<CitaDto>>(citas)).Returns(citasDto);

            // Act
            var result = await _useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockRepository.Verify(r => r.GetByPacienteIdAsync(pacienteId), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<CitaDto>>(citas), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithNoCitasForPaciente_ReturnsEmptyList()
        {
            // Arrange
            int pacienteId = 2;
            var emptyList = new List<FisioTrackWeb.Domain.Entities.Cita>();
            var emptyDto = new List<CitaDto>();
            _mockRepository.Setup(r => r.GetByPacienteIdAsync(pacienteId)).ReturnsAsync(emptyList);
            _mockMapper.Setup(m => m.Map<IEnumerable<CitaDto>>(emptyList)).Returns(emptyDto);

            // Act
            var result = await _useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
