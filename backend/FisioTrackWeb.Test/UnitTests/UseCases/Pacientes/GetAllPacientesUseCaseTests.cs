using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Ports;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pacientes
{
    /// <summary>
    /// Tests para GetAllPacientesUseCase
    /// Demuestra cómo testear un UseCase sin acceder a la infraestructura
    /// </summary>
    public class GetAllPacientesUseCaseTests
    {
        private readonly Mock<IPacienteRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetAllPacientesUseCase _useCase;

        public GetAllPacientesUseCaseTests()
        {
            _mockRepository = new Mock<IPacienteRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetAllPacientesUseCase(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithValidData_ReturnsAllPacientes()
        {
            // ARRANGE
            var pacientes = new List<Domain.Entities.Paciente>
            {
                new Domain.Entities.Paciente
                {
                    Id = 1,
                    Numero_Documento = "123456789",
                    Primer_Nombre = "Juan",
                    Primer_Apellido = "Pérez",
                    Telefono = "3001234567",
                    CorreoElectronico = "juan@example.com",
                    FechaNacimiento = new DateTime(1990, 1, 1)
                },
                new Domain.Entities.Paciente
                {
                    Id = 2,
                    Numero_Documento = "987654321",
                    Primer_Nombre = "María",
                    Primer_Apellido = "García",
                    Telefono = "3009876543",
                    CorreoElectronico = "maria@example.com",
                    FechaNacimiento = new DateTime(1992, 5, 15)
                }
            };

            var pacientesDto = new List<PacienteDto>
            {
                new PacienteDto { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez" },
                new PacienteDto { Id = 2, Primer_Nombre = "María", Primer_Apellido = "García" }
            };

            // Configurar el mock del repositorio
            _mockRepository
                .Setup(r => r.GetAllWithDetailsAsync())
                .ReturnsAsync(pacientes);

            // Configurar el mock del mapper
            _mockMapper
                .Setup(m => m.Map<IEnumerable<PacienteDto>>(It.IsAny<IEnumerable<Domain.Entities.Paciente>>()))
                .Returns(pacientesDto);

            // ACT
            var result = await _useCase.ExecuteAsync();

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("Juan", result.First().Primer_Nombre);
            Assert.Equal("María", result.Last().Primer_Nombre);

            // Verificar que los mocks fueron llamados correctamente
            _mockRepository.Verify(r => r.GetAllWithDetailsAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<PacienteDto>>(It.IsAny<IEnumerable<Domain.Entities.Paciente>>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithEmptyRepository_ReturnsEmptyList()
        {
            // ARRANGE
            var emptyPacientes = new List<Domain.Entities.Paciente>();
            var emptyDto = new List<PacienteDto>();

            _mockRepository
                .Setup(r => r.GetAllWithDetailsAsync())
                .ReturnsAsync(emptyPacientes);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<PacienteDto>>(It.IsAny<IEnumerable<Domain.Entities.Paciente>>()))
                .Returns(emptyDto);

            // ACT
            var result = await _useCase.ExecuteAsync();

            // ASSERT
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task ExecuteAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // ARRANGE
            _mockRepository
                .Setup(r => r.GetAllWithDetailsAsync())
                .ThrowsAsync(new InvalidOperationException("Database error"));

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync());
        }
    }
}
