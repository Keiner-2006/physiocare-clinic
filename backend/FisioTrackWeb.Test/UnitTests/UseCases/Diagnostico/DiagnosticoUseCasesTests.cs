using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Diagnostico;
using FisioTrackWeb.Application.UseCases.Diagnostico;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using DomainDiagnostico = FisioTrackWeb.Domain.Entities.Diagnostico;
using DomainTipoDiagnostico = FisioTrackWeb.Domain.Entities.TipoDiagnostico;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Diagnostico
{
    public class DiagnosticoUseCasesTests
    {
        private readonly Mock<IDiagnosticoRepository> _mockDiagnosticoRepository;
        private readonly Mock<IPacienteRepository> _mockPacienteRepository;
        private readonly Mock<ICitaRepository> _mockCitaRepository;
        private readonly Mock<IMapper> _mockMapper;

        public DiagnosticoUseCasesTests()
        {
            _mockDiagnosticoRepository = new Mock<IDiagnosticoRepository>();
            _mockPacienteRepository = new Mock<IPacienteRepository>();
            _mockCitaRepository = new Mock<ICitaRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region CreateDiagnosticoUseCase

        [Fact]
        public async Task CreateDiagnosticoUseCase_DeberiaCrearDiagnostico_WhenPacienteYCitaExisten()
        {
            // Arrange
            var dto = new CreateDiagnosticoDto
            {
                PacienteId = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                DescripcionPresuntiva = "Dolor lumbar",
                CodigoCIE10 = "M54.5"
            };

            var paciente = new Paciente
            {
                Id = dto.PacienteId,
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez"
            };

            var cita = new Cita
            {
                Id = dto.CitaId,
                PacienteId = dto.PacienteId
            };

            var diagnostico = new DomainDiagnostico
            {
                Id = 1,
                PacienteId = dto.PacienteId,
                CitaId = dto.CitaId,
                DescripcionPresuntiva = dto.DescripcionPresuntiva,
                Tipo = DomainTipoDiagnostico.Presuntivo
            };

            _mockPacienteRepository.Setup(x => x.GetByIdAsync(dto.PacienteId))
                .ReturnsAsync(paciente);
            _mockCitaRepository.Setup(x => x.GetByIdAsync(dto.CitaId))
                .ReturnsAsync(cita);
            _mockDiagnosticoRepository.Setup(x => x.AddAsync(It.IsAny<DomainDiagnostico>()))
                .ReturnsAsync(diagnostico);
            _mockDiagnosticoRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var useCase = new CreateDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object,
                _mockCitaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.PacienteId, result.PacienteId);
            _mockPacienteRepository.Verify(x => x.GetByIdAsync(dto.PacienteId), Times.Once);
            _mockCitaRepository.Verify(x => x.GetByIdAsync(dto.CitaId), Times.Once);
            _mockDiagnosticoRepository.Verify(x => x.AddAsync(It.IsAny<DomainDiagnostico>()), Times.Once);
        }

        [Fact]
        public async Task CreateDiagnosticoUseCase_DeberiaLanzarExcepcion_WhenPacienteNoExiste()
        {
            // Arrange
            var dto = new CreateDiagnosticoDto
            {
                PacienteId = 99,
                CitaId = 1,
                DescripcionPresuntiva = "Dolor lumbar"
            };

            _mockPacienteRepository.Setup(x => x.GetByIdAsync(dto.PacienteId))
                .ReturnsAsync((Paciente?)null);

            var useCase = new CreateDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object,
                _mockCitaRepository.Object,
                _mockMapper.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => useCase.ExecuteAsync(dto));
            _mockDiagnosticoRepository.Verify(x => x.AddAsync(It.IsAny<DomainDiagnostico>()), Times.Never);
        }

        [Fact]
        public async Task CreateDiagnosticoUseCase_DeberiaLanzarExcepcion_WhenCitaNoExiste()
        {
            // Arrange
            var dto = new CreateDiagnosticoDto
            {
                PacienteId = 1,
                CitaId = 99,
                DescripcionPresuntiva = "Dolor lumbar"
            };

            var paciente = new Paciente { Id = 1 };

            _mockPacienteRepository.Setup(x => x.GetByIdAsync(dto.PacienteId))
                .ReturnsAsync(paciente);
            _mockCitaRepository.Setup(x => x.GetByIdAsync(dto.CitaId))
                .ReturnsAsync((Cita?)null);

            var useCase = new CreateDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object,
                _mockCitaRepository.Object,
                _mockMapper.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => useCase.ExecuteAsync(dto));
        }

        #endregion

        #region ConfirmarDiagnosticoUseCase

        [Fact]
        public async Task ConfirmarDiagnosticoUseCase_DeberiaConfirmarDiagnostico_WhenExiste()
        {
            // Arrange
            var dto = new ConfirmarDiagnosticoDto
            {
                DiagnosticoId = 1,
                DescripcionConfirmada = "Lumbalgia crónica",
                CodigoCIE10 = "M54.5"
            };

            var diagnostico = new DomainDiagnostico
            {
                Id = dto.DiagnosticoId,
                PacienteId = 1,
                Tipo = DomainTipoDiagnostico.Presuntivo,
                DescripcionPresuntiva = "Dolor lumbar"
            };

            var paciente = new Paciente
            {
                Id = 1,
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez"
            };

            _mockDiagnosticoRepository.Setup(x => x.GetByIdAsync(dto.DiagnosticoId))
                .ReturnsAsync(diagnostico);
            _mockDiagnosticoRepository.Setup(x => x.UpdateAsync(It.IsAny<DomainDiagnostico>()))
                .Returns(Task.CompletedTask);
            _mockDiagnosticoRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(diagnostico.PacienteId))
                .ReturnsAsync(paciente);

            var useCase = new ConfirmarDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(DomainTipoDiagnostico.Confirmado, diagnostico.Tipo);
            Assert.Equal(dto.DescripcionConfirmada, diagnostico.DescripcionConfirmada);
            _mockDiagnosticoRepository.Verify(x => x.UpdateAsync(It.IsAny<DomainDiagnostico>()), Times.Once);
        }

        [Fact]
        public async Task ConfirmarDiagnosticoUseCase_DeberiaLanzarExcepcion_WhenNoExiste()
        {
            // Arrange
            var dto = new ConfirmarDiagnosticoDto
            {
                DiagnosticoId = 99,
                DescripcionConfirmada = "Lumbalgia"
            };

            _mockDiagnosticoRepository.Setup(x => x.GetByIdAsync(dto.DiagnosticoId))
                .ReturnsAsync((DomainDiagnostico?)null);

            var useCase = new ConfirmarDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object,
                _mockMapper.Object);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => useCase.ExecuteAsync(dto));
        }

        #endregion

        #region ConfirmarDiagnosticoUseCase - paciente null

        [Fact]
        public async Task ConfirmarDiagnosticoUseCase_ReturnsNullPacienteNombre_WhenPacienteNotFound()
        {
            var dto = new ConfirmarDiagnosticoDto { DiagnosticoId = 1, DescripcionConfirmada = "Test" };
            var diagnostico = new DomainDiagnostico { Id = 1, PacienteId = 1, Tipo = DomainTipoDiagnostico.Presuntivo };

            _mockDiagnosticoRepository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(diagnostico);
            _mockDiagnosticoRepository.Setup(x => x.UpdateAsync(It.IsAny<DomainDiagnostico>())).Returns(Task.CompletedTask);
            _mockDiagnosticoRepository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((Paciente?)null);

            var useCase = new ConfirmarDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object, _mockPacienteRepository.Object, _mockMapper.Object);

            var result = await useCase.ExecuteAsync(dto);

            Assert.NotNull(result);
            Assert.Null(result.PacienteNombre);
        }

        [Fact]
        public async Task GetDiagnosticosByPacienteUseCase_ReturnsNullPacienteNombre_WhenPacienteNotFound()
        {
            int pacienteId = 1;
            var diagnosticos = new List<DomainDiagnostico>
            {
                new DomainDiagnostico { Id = 1, PacienteId = pacienteId, Tipo = DomainTipoDiagnostico.Presuntivo }
            };

            _mockDiagnosticoRepository.Setup(x => x.GetByPacienteIdAsync(pacienteId)).ReturnsAsync(diagnosticos);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(pacienteId)).ReturnsAsync((Paciente?)null);

            var useCase = new GetDiagnosticosByPacienteUseCase(
                _mockDiagnosticoRepository.Object, _mockPacienteRepository.Object);

            var result = await useCase.ExecuteAsync(pacienteId);

            Assert.NotNull(result);
            Assert.Null(result.First().PacienteNombre);
        }

        [Fact]
        public async Task GetDiagnosticosByPacienteUseCase_DeberiaRetornarDiagnosticos_WhenExisten()
        {
            // Arrange
            int pacienteId = 1;
            var diagnosticos = new List<DomainDiagnostico>
            {
                new DomainDiagnostico { Id = 1, PacienteId = pacienteId, Tipo = DomainTipoDiagnostico.Presuntivo },
                new DomainDiagnostico { Id = 2, PacienteId = pacienteId, Tipo = DomainTipoDiagnostico.Confirmado }
            };

            var paciente = new Paciente
            {
                Id = pacienteId,
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez"
            };

            _mockDiagnosticoRepository.Setup(x => x.GetByPacienteIdAsync(pacienteId))
                .ReturnsAsync(diagnosticos);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(pacienteId))
                .ReturnsAsync(paciente);

            var useCase = new GetDiagnosticosByPacienteUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetDiagnosticosByPacienteUseCase_DeberiaRetornarListaVacia_WhenNoExisten()
        {
            // Arrange
            int pacienteId = 1;
            var diagnosticos = new List<DomainDiagnostico>();

            var paciente = new Paciente
            {
                Id = pacienteId,
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez"
            };

            _mockDiagnosticoRepository.Setup(x => x.GetByPacienteIdAsync(pacienteId))
                .ReturnsAsync(diagnosticos);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(pacienteId))
                .ReturnsAsync(paciente);

            var useCase = new GetDiagnosticosByPacienteUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetUltimoDiagnosticoUseCase

        [Fact]
        public async Task GetUltimoDiagnosticoUseCase_ReturnsNullPacienteNombre_WhenPacienteNotFound()
        {
            int pacienteId = 1;
            var diagnostico = new DomainDiagnostico { Id = 1, PacienteId = pacienteId, Tipo = DomainTipoDiagnostico.Confirmado };

            _mockDiagnosticoRepository.Setup(x => x.GetUltimoDiagnosticoAsync(pacienteId)).ReturnsAsync(diagnostico);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(pacienteId)).ReturnsAsync((Paciente?)null);

            var useCase = new GetUltimoDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object, _mockPacienteRepository.Object);

            var result = await useCase.ExecuteAsync(pacienteId);

            Assert.NotNull(result);
            Assert.Null(result.PacienteNombre);
        }

        [Fact]
        public async Task GetUltimoDiagnosticoUseCase_DeberiaRetornarUltimoDiagnostico_WhenExiste()
        {
            // Arrange
            int pacienteId = 1;
            var diagnostico = new DomainDiagnostico
            {
                Id = 1,
                PacienteId = pacienteId,
                Tipo = DomainTipoDiagnostico.Confirmado,
                FechaRegistro = DateTime.UtcNow
            };

            var paciente = new Paciente
            {
                Id = pacienteId,
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez"
            };

            _mockDiagnosticoRepository.Setup(x => x.GetUltimoDiagnosticoAsync(pacienteId))
                .ReturnsAsync(diagnostico);
            _mockPacienteRepository.Setup(x => x.GetByIdAsync(pacienteId))
                .ReturnsAsync(paciente);

            var useCase = new GetUltimoDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(pacienteId, result.PacienteId);
        }

        [Fact]
        public async Task GetUltimoDiagnosticoUseCase_DeberiaRetornarNull_WhenNoExiste()
        {
            // Arrange
            int pacienteId = 1;

            _mockDiagnosticoRepository.Setup(x => x.GetUltimoDiagnosticoAsync(pacienteId))
                .ReturnsAsync((DomainDiagnostico?)null);

            var useCase = new GetUltimoDiagnosticoUseCase(
                _mockDiagnosticoRepository.Object,
                _mockPacienteRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.Null(result);
        }

        #endregion
    }
}
