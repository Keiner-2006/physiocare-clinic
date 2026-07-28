using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pacientes
{
    /// <summary>
    /// Tests for UpdatePacienteUseCase
    /// </summary>
    public class UpdatePacienteUseCaseTests
    {
        private readonly Mock<IPacienteRepository> _mockPacienteRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UpdatePacienteUseCase _useCase;

        public UpdatePacienteUseCaseTests()
        {
            _mockPacienteRepository = new Mock<IPacienteRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new UpdatePacienteUseCase(
                _mockPacienteRepository.Object,
                _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_DeberiaActualizarPaciente_WhenPacienteExiste()
        {
            // Arrange
            int pacienteId = 1;
            var dto = new UpdatePacienteDto
            {
                Id = pacienteId,
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Segundo_Nombre = "Carlos",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "García",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                CorreoElectronico = "juan@example.com",
                ContactoEmergencia = "Maria Perez - 3009876543",
                FechaNacimiento = new System.DateTime(1990, 5, 15),
                Direccion = "Calle 123 # 45-67",
                GeneroId = 1,
                Eps = "Sura",
                TieneSeguro = true,
                NombreSeguro = "Sura Salud",
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = false
            };

            var existingPaciente = new Paciente
            {
                Id = pacienteId,
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan Original",
                Primer_Apellido = "Pérez",
                Telefono = "3001111111",
                EstadoCivilId = 1,
                CorreoElectronico = "juan.original@example.com",
                FechaNacimiento = new System.DateTime(1990, 5, 15),
                GeneroId = 1
            };

            var updatedPacienteDto = new PacienteDto
            {
                Id = pacienteId,
                Numero_Documento = dto.Numero_Documento,
                Primer_Nombre = dto.Primer_Nombre,
                Segundo_Nombre = dto.Segundo_Nombre,
                Primer_Apellido = dto.Primer_Apellido,
                Segundo_Apellido = dto.Segundo_Apellido,
                Telefono = dto.Telefono,
                CorreoElectronico = dto.CorreoElectronico
            };

            _mockPacienteRepository
                .Setup(x => x.GetByIdAsync(pacienteId))
                .ReturnsAsync(existingPaciente);

            _mockMapper
                .Setup(x => x.Map(dto, existingPaciente))
                .Returns(existingPaciente);

            _mockPacienteRepository
                .Setup(x => x.UpdateAsync(existingPaciente))
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(x => x.Map<PacienteDto>(existingPaciente))
                .Returns(updatedPacienteDto);

            // Act
            var result = await _useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(pacienteId, result.Id);
            _mockPacienteRepository.Verify(x => x.GetByIdAsync(pacienteId), Moq.Times.Once);
            _mockPacienteRepository.Verify(x => x.UpdateAsync(existingPaciente), Moq.Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_DeberiaLanzarExcepcion_WhenPacienteNoExiste()
        {
            // Arrange
            int pacienteId = 999;
            var dto = new UpdatePacienteDto
            {
                Id = pacienteId,
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new System.DateTime(1990, 5, 15),
                GeneroId = 1,
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = false
            };

            _mockPacienteRepository
                .Setup(x => x.GetByIdAsync(pacienteId))
                .ReturnsAsync((Paciente?)null);

            // Act & Assert
            await Assert.ThrowsAsync<System.Collections.Generic.KeyNotFoundException>(
                async () => await _useCase.ExecuteAsync(dto));
        }
    }
}
