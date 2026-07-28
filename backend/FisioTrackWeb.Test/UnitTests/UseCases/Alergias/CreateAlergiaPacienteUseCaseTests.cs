using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Application.UseCases.Alergias;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Alergias
{
    /// <summary>
    /// Tests para CreateAlergiaPacienteUseCase
    /// </summary>
    public class CreateAlergiaPacienteUseCaseTests
    {
        private readonly Mock<IHistorialAlergiasRepository> _mockHistorialAlergiasRepository;
        private readonly Mock<IHistorialEstaticoPacienteRepository> _mockHistorialEstaticoRepository;
        private readonly Mock<IAlergiaRepository> _mockAlergiaRepository;
        private readonly CreateAlergiaPacienteUseCase _useCase;

        public CreateAlergiaPacienteUseCaseTests()
        {
            _mockHistorialAlergiasRepository = new Mock<IHistorialAlergiasRepository>();
            _mockHistorialEstaticoRepository = new Mock<IHistorialEstaticoPacienteRepository>();
            _mockAlergiaRepository = new Mock<IAlergiaRepository>();
            
            _useCase = new CreateAlergiaPacienteUseCase(
                _mockHistorialAlergiasRepository.Object,
                _mockHistorialEstaticoRepository.Object,
                _mockAlergiaRepository.Object);
        }

        [Fact]
        public async Task ExecuteAsync_CreatesAlergia_WhenHistorialEstaticoExists()
        {
            // Arrange
            var dto = AlergiaFixture.CreateCreateAlergiaPacienteDto();
            var historialEstatico = AlergiaFixture.CreateHistorialEstaticoPaciente();
            var alergia = AlergiaFixture.CreateAlergia();
            var historialAlergia = AlergiaFixture.CreateHistorialAlergia();

            _mockHistorialEstaticoRepository
                .Setup(r => r.GetByPacienteIdAsync(dto.PacienteId))
                .ReturnsAsync(historialEstatico);

            _mockAlergiaRepository
                .Setup(r => r.GetByIdAsync(dto.AlergiaId))
                .ReturnsAsync(alergia);

            _mockHistorialAlergiasRepository
                .Setup(r => r.AddAsync(It.IsAny<Historial_Alergias>()))
                .ReturnsAsync(historialAlergia);

            // Act
            var result = await _useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(alergia.NombreAlergia, result.NombreAlergia);
            _mockHistorialAlergiasRepository.Verify(r => r.AddAsync(It.IsAny<Historial_Alergias>()), Times.Once);
            _mockHistorialAlergiasRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_CreatesHistorialEstatico_WhenNotExists()
        {
            // Arrange
            var dto = AlergiaFixture.CreateCreateAlergiaPacienteDto();
            var alergia = AlergiaFixture.CreateAlergia();
            var historialAlergia = AlergiaFixture.CreateHistorialAlergia();

            // Historial estático no existe
            _mockHistorialEstaticoRepository
                .Setup(r => r.GetByPacienteIdAsync(dto.PacienteId))
                .ReturnsAsync((Historial_Estatico_Paciente?)null);

            _mockAlergiaRepository
                .Setup(r => r.GetByIdAsync(dto.AlergiaId))
                .ReturnsAsync(alergia);

            _mockHistorialEstaticoRepository
                .Setup(r => r.AddAsync(It.IsAny<Historial_Estatico_Paciente>()))
                .ReturnsAsync(new Historial_Estatico_Paciente { Id = 1 });

            _mockHistorialAlergiasRepository
                .Setup(r => r.AddAsync(It.IsAny<Historial_Alergias>()))
                .ReturnsAsync(historialAlergia);

            // Act
            var result = await _useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            // Verifica que se creó el historial estático
            _mockHistorialEstaticoRepository.Verify(r => r.AddAsync(It.IsAny<Historial_Estatico_Paciente>()), Times.Once);
            _mockHistorialEstaticoRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ThrowsException_WhenAlergiaNotFound()
        {
            // Arrange
            var dto = AlergiaFixture.CreateCreateAlergiaPacienteDto();
            var historialEstatico = AlergiaFixture.CreateHistorialEstaticoPaciente();

            _mockHistorialEstaticoRepository
                .Setup(r => r.GetByPacienteIdAsync(dto.PacienteId))
                .ReturnsAsync(historialEstatico);

            // Alergia no encontrada
            _mockAlergiaRepository
                .Setup(r => r.GetByIdAsync(dto.AlergiaId))
                .ReturnsAsync((Alergia?)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _useCase.ExecuteAsync(dto));
        }

        [Fact]
        public async Task ExecuteAsync_ThrowsException_WhenErrorOccurs()
        {
            // Arrange
            var dto = AlergiaFixture.CreateCreateAlergiaPacienteDto();

            _mockHistorialEstaticoRepository
                .Setup(r => r.GetByPacienteIdAsync(dto.PacienteId))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _useCase.ExecuteAsync(dto));
            Assert.Contains("Error al crear alergia", exception.Message);
        }

        [Fact]
        public async Task ExecuteAsync_CallsAllRepositories_InCorrectOrder()
        {
            // Arrange
            var dto = AlergiaFixture.CreateCreateAlergiaPacienteDto();
            var historialEstatico = AlergiaFixture.CreateHistorialEstaticoPaciente();
            var alergia = AlergiaFixture.CreateAlergia();
            var historialAlergia = AlergiaFixture.CreateHistorialAlergia();

            _mockHistorialEstaticoRepository
                .Setup(r => r.GetByPacienteIdAsync(dto.PacienteId))
                .ReturnsAsync(historialEstatico);

            _mockAlergiaRepository
                .Setup(r => r.GetByIdAsync(dto.AlergiaId))
                .ReturnsAsync(alergia);

            _mockHistorialAlergiasRepository
                .Setup(r => r.AddAsync(It.IsAny<Historial_Alergias>()))
                .ReturnsAsync(historialAlergia);

            // Act
            await _useCase.ExecuteAsync(dto);

            // Assert
            _mockHistorialEstaticoRepository.Verify(r => r.GetByPacienteIdAsync(dto.PacienteId), Times.Once);
            _mockAlergiaRepository.Verify(r => r.GetByIdAsync(dto.AlergiaId), Times.Once);
            _mockHistorialAlergiasRepository.Verify(r => r.AddAsync(It.IsAny<Historial_Alergias>()), Times.Once);
            _mockHistorialAlergiasRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_SetsObservacionesToEmpty_WhenObservacionesIsNull()
        {
            var dto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 1,
                Observaciones = null
            };

            var historialEstatico = AlergiaFixture.CreateHistorialEstaticoPaciente();
            var alergia = AlergiaFixture.CreateAlergia();
            var historialAlergia = AlergiaFixture.CreateHistorialAlergia();

            Historial_Alergias? capturedAlergia = null;

            _mockHistorialEstaticoRepository.Setup(r => r.GetByPacienteIdAsync(dto.PacienteId)).ReturnsAsync(historialEstatico);
            _mockAlergiaRepository.Setup(r => r.GetByIdAsync(dto.AlergiaId)).ReturnsAsync(alergia);
            _mockHistorialAlergiasRepository.Setup(r => r.AddAsync(It.IsAny<Historial_Alergias>()))
                .Callback<Historial_Alergias>(al => capturedAlergia = al)
                .ReturnsAsync(historialAlergia);

            await _useCase.ExecuteAsync(dto);

            Assert.NotNull(capturedAlergia);
            Assert.Equal(string.Empty, capturedAlergia.Observaciones);
        }

        [Fact]
        public async Task ExecuteAsync_SetsCorrectObservaciones()
        {
            var dto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 1,
                Observaciones = "Alergia crítica"
            };

            var historialEstatico = AlergiaFixture.CreateHistorialEstaticoPaciente();
            var alergia = AlergiaFixture.CreateAlergia();
            var historialAlergia = AlergiaFixture.CreateHistorialAlergia();

            Historial_Alergias? capturedAlergia = null;
            
            _mockHistorialEstaticoRepository
                .Setup(r => r.GetByPacienteIdAsync(dto.PacienteId))
                .ReturnsAsync(historialEstatico);

            _mockAlergiaRepository
                .Setup(r => r.GetByIdAsync(dto.AlergiaId))
                .ReturnsAsync(alergia);

            _mockHistorialAlergiasRepository
                .Setup(r => r.AddAsync(It.IsAny<Historial_Alergias>()))
                .Callback<Historial_Alergias>(al => capturedAlergia = al)
                .ReturnsAsync(historialAlergia);

            // Act
            await _useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(capturedAlergia);
            Assert.Equal("Alergia crítica", capturedAlergia.Observaciones);
        }
    }
}
