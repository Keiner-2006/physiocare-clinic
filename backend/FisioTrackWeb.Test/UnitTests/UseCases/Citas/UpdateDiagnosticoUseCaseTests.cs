using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Test.Fixtures;
using System;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Citas
{
    public class UpdateDiagnosticoUseCaseTests
    {
        private readonly Mock<ICitaRepository> _mockCitaRepository;
        private readonly Mock<IPacienteRepository> _mockPacienteRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UpdateDiagnosticoUseCase _useCase;

        public UpdateDiagnosticoUseCaseTests()
        {
            _mockCitaRepository = new Mock<ICitaRepository>();
            _mockPacienteRepository = new Mock<IPacienteRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new UpdateDiagnosticoUseCase(_mockCitaRepository.Object, _mockPacienteRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithExistingCita_UpdatesDiagnosticoAndPacienteWhenNeeded()
        {
            // Arrange
            int citaId = 1;
            var cita = CitaFixture.CreateValidCita(id: citaId);
            var dto = new UpdateDiagnosticoDto
            {
                EstadoDiagnostico = "Diagnosticado",
                FechaHoraDiagnostico = DateTime.Now
            };
            var updatedCitaDto = CitaFixture.CreateValidCitaDto(id: citaId);
            _mockCitaRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync(cita);
            _mockPacienteRepository.Setup(r => r.GetByIdAsync(cita.PacienteId)).ReturnsAsync(PacienteFixture.CreateValidPaciente(id: cita.PacienteId));
            _mockMapper.Setup(m => m.Map<CitaDto>(cita)).Returns(updatedCitaDto);

            // Act
            var result = await _useCase.ExecuteAsync(citaId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(citaId, result!.Id);
            _mockCitaRepository.Verify(r => r.GetByIdAsync(citaId), Times.Once);
            _mockPacienteRepository.Verify(r => r.GetByIdAsync(cita.PacienteId), Times.Once);
            _mockCitaRepository.Verify(r => r.UpdateAsync(cita), Times.Once);
            _mockPacienteRepository.Verify(r => r.UpdateAsync(It.IsAny<Paciente>()), Times.Once);
            _mockMapper.Verify(m => m.Map<CitaDto>(cita), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithInvalidCitaId_ReturnsNull()
        {
            // Arrange
            int citaId = 999;
            _mockCitaRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync((Cita)null);
            // Act
            var result = await _useCase.ExecuteAsync(citaId, new UpdateDiagnosticoDto { EstadoDiagnostico = "Diagnosticado" , FechaHoraDiagnostico = DateTime.Now});
            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public async Task ExecuteAsync_WhenNotDiagnosticado_SkipsPatientUpdate()
        {
            int citaId = 1;
            var cita = CitaFixture.CreateValidCita(id: citaId);
            var dto = new UpdateDiagnosticoDto
            {
                EstadoDiagnostico = "Pendiente",
                FechaHoraDiagnostico = DateTime.Now
            };
            var updatedCitaDto = CitaFixture.CreateValidCitaDto(id: citaId);

            _mockCitaRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync(cita);
            _mockMapper.Setup(m => m.Map<CitaDto>(cita)).Returns(updatedCitaDto);

            var result = await _useCase.ExecuteAsync(citaId, dto);

            Assert.NotNull(result);
            _mockPacienteRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
            _mockPacienteRepository.Verify(r => r.UpdateAsync(It.IsAny<Paciente>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_WhenDiagnosticadoWithPacienteIdZero_SkipsPatientUpdate()
        {
            int citaId = 1;
            var cita = CitaFixture.CreateValidCita(id: citaId, pacienteId: 0);
            var dto = new UpdateDiagnosticoDto
            {
                EstadoDiagnostico = "Diagnosticado",
                FechaHoraDiagnostico = DateTime.Now
            };
            var updatedCitaDto = CitaFixture.CreateValidCitaDto(id: citaId);

            _mockCitaRepository.Setup(r => r.GetByIdAsync(citaId)).ReturnsAsync(cita);
            _mockMapper.Setup(m => m.Map<CitaDto>(cita)).Returns(updatedCitaDto);

            var result = await _useCase.ExecuteAsync(citaId, dto);

            Assert.NotNull(result);
            _mockPacienteRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
            _mockPacienteRepository.Verify(r => r.UpdateAsync(It.IsAny<Paciente>()), Times.Never);
        }

        // Helper to satisfy DateTime reference
        private static Paciente CreateDummyPaciente(int id) => PacienteFixture.CreateValidPaciente(id: id);
    }
}
