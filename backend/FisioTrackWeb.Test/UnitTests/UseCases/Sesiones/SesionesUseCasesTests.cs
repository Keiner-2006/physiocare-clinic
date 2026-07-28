using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Application.Ports.IServices;
using FisioTrackWeb.Application.UseCases.Sesiones;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Enums;
using FisioTrackWeb.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Sesiones
{
    public class SesionesUseCasesTests
    {
        private readonly Mock<ISesionRepository> _mockSesionRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IValidacionAgendaService> _mockValidacionService;
        private readonly Mock<IAuditoriaService> _mockAuditoriaService;

        public SesionesUseCasesTests()
        {
            _mockSesionRepository = new Mock<ISesionRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockValidacionService = new Mock<IValidacionAgendaService>();
            _mockAuditoriaService = new Mock<IAuditoriaService>();
        }

        #region CreateSesionUseCase

        [Fact]
        public async Task CreateSesionUseCase_DeberiaCrearSesion_WhenDisponibilidadEsValida()
        {
            // Arrange
            var dto = new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now.AddDays(1),
                NotasSesion = "Primera sesión"
            };

            var sesion = new Sesion
            {
                Id = 1,
                CitaId = dto.CitaId,
                PlanTratamientoId = dto.PlanTratamientoId,
                TerapeutaId = dto.FisioterapeutaId,
                FechaHora = dto.Fecha,
                Realizada = false,
                Estado = EstadoSesion.Programada
            };

            var sesionDto = new SesionDto
            {
                Id = 1,
                CitaId = dto.CitaId,
                PlanTratamientoId = dto.PlanTratamientoId,
                FisioterapeutaId = dto.FisioterapeutaId,
                FechaHora = dto.Fecha,
                Realizada = false,
                Estado = "Programada"
            };

            _mockValidacionService.Setup(x => x.ValidarDisponibilidad(
                    dto.FisioterapeutaId,
                    dto.SalaId,
                    dto.Fecha,
                    60))
                .ReturnsAsync(ResultadoValidacion.Ok());

            _mockMapper.Setup(x => x.Map<Sesion>(dto))
                .Returns(sesion);
            _mockSesionRepository.Setup(x => x.AddAsync(sesion))
                .ReturnsAsync(sesion);
            _mockMapper.Setup(x => x.Map<SesionDto>(sesion))
                .Returns(sesionDto);

            var useCase = new CreateSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockValidacionService.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.PlanTratamientoId, result.PlanTratamientoId);
            _mockValidacionService.Verify(x => x.ValidarDisponibilidad(
                dto.FisioterapeutaId, dto.SalaId, dto.Fecha, 60), Times.Once);
            _mockSesionRepository.Verify(x => x.AddAsync(It.IsAny<Sesion>()), Times.Once);
        }

        [Fact]
        public async Task CreateSesionUseCase_DeberiaLanzarExcepcion_WhenDisponibilidadEsInvalida()
        {
            // Arrange
            var dto = new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now.AddDays(1)
            };

            _mockValidacionService.Setup(x => x.ValidarDisponibilidad(
                    dto.FisioterapeutaId,
                    dto.SalaId,
                    dto.Fecha,
                    60))
                .ReturnsAsync(ResultadoValidacion.Error("El fisioterapeuta no está disponible"));

            var useCase = new CreateSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockValidacionService.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.ExecuteAsync(dto));
        }

        [Fact]
        public async Task CreateSesionUseCase_NoDeberiaCrear_WhenValidacionFalla()
        {
            // Arrange
            var dto = new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now.AddDays(1)
            };

            _mockValidacionService.Setup(x => x.ValidarDisponibilidad(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<int>()))
                .ReturnsAsync(ResultadoValidacion.Error("Sala no disponible"));

            var useCase = new CreateSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockValidacionService.Object);

            // Act
            try
            {
                await useCase.ExecuteAsync(dto);
            }
            catch (InvalidOperationException)
            {
                // Se esperaba la excepción
            }

            // Assert
            _mockSesionRepository.Verify(x => x.AddAsync(It.IsAny<Sesion>()), Times.Never);
        }

        [Fact]
        public async Task CreateSesionUseCase_DeberiaMarcarRealizadaFalse_WhenSeCrea()
        {
            // Arrange
            var dto = new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now.AddDays(1)
            };

            Sesion sesionCreada = null;

            _mockValidacionService.Setup(x => x.ValidarDisponibilidad(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<int>()))
                .ReturnsAsync(ResultadoValidacion.Ok());

            _mockMapper.Setup(x => x.Map<Sesion>(dto))
                .Returns(new Sesion());
            _mockSesionRepository.Setup(x => x.AddAsync(It.IsAny<Sesion>()))
                .Callback<Sesion>(s => sesionCreada = s)
                .ReturnsAsync((Sesion s) => s);

            var useCase = new CreateSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockValidacionService.Object);

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(sesionCreada);
            Assert.False(sesionCreada.Realizada);
            Assert.Equal(EstadoSesion.Programada, sesionCreada.Estado);
        }

        #endregion

        #region GetSesionesByPlanUseCase

        [Fact]
        public async Task GetSesionesByPlanUseCase_DeberiaRetornarSesiones_WhenExisten()
        {
            // Arrange
            int planId = 1;
            var sesiones = new List<Sesion>
            {
                new Sesion 
                { 
                    Id = 1, 
                    PlanTratamientoId = planId, 
                    FechaHora = DateTime.Now,
                    Realizada = false,
                    Estado = EstadoSesion.Programada
                },
                new Sesion 
                { 
                    Id = 2, 
                    PlanTratamientoId = planId, 
                    FechaHora = DateTime.Now.AddDays(1),
                    Realizada = true,
                    Estado = EstadoSesion.Completada
                }
            };

            var dtos = new List<SesionDto>
            {
                new SesionDto { Id = 1, PlanTratamientoId = planId, Realizada = false, Estado = "Programada" },
                new SesionDto { Id = 2, PlanTratamientoId = planId, Realizada = true, Estado = "Completada" }
            };

            _mockSesionRepository.Setup(x => x.GetByPlanTratamientoIdAsync(planId))
                .ReturnsAsync(sesiones);
            _mockMapper.Setup(x => x.Map<IEnumerable<SesionDto>>(sesiones))
                .Returns(dtos);

            var useCase = new GetSesionesByPlanUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(planId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockSesionRepository.Verify(x => x.GetByPlanTratamientoIdAsync(planId), Times.Once);
        }

        [Fact]
        public async Task GetSesionesByPlanUseCase_DeberiaRetornarListaVacia_WhenNoExisten()
        {
            // Arrange
            int planId = 999;
            var sesiones = new List<Sesion>();

            _mockSesionRepository.Setup(x => x.GetByPlanTratamientoIdAsync(planId))
                .ReturnsAsync(sesiones);
            _mockMapper.Setup(x => x.Map<IEnumerable<SesionDto>>(sesiones))
                .Returns(new List<SesionDto>());

            var useCase = new GetSesionesByPlanUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(planId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region FinalizarSesionUseCase

        [Fact]
        public async Task FinalizarSesionUseCase_DeberiaFinalizarSesion_WhenExisteYRealizada()
        {
            // Arrange
            int sesionId = 1;
            var dto = new FinalizarSesionDto
            {
                SesionId = sesionId,
                NotasSesion = "Sesión completada exitosamente",
                ProgresoRealizado = "Mejora significativa",
                Recomendaciones = "Continuar ejercicios en casa",
                EvolucionPaciente = "El paciente muestra buena evolución",
                Realizada = true,
                CodigoProcedimiento = "93010",
                CodigoDiagnostico = "M54.5"
            };

            var sesionExistente = new Sesion
            {
                Id = sesionId,
                CitaId = 1,
                PlanTratamientoId = 1,
                FechaHora = DateTime.Now,
                Realizada = false,
                Estado = EstadoSesion.Programada
            };

            var sesionDto = new SesionDto
            {
                Id = sesionId,
                NotasSesion = dto.NotasSesion,
                ProgresoRealizado = dto.ProgresoRealizado,
                Realizada = true,
                Estado = "Completada"
            };

            _mockSesionRepository.Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(sesionExistente);
            _mockSesionRepository.Setup(x => x.UpdateAsync(sesionExistente))
                .Returns(Task.CompletedTask);
            _mockSesionRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<SesionDto>(sesionExistente))
                .Returns(sesionDto);

            var useCase = new FinalizarSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object);

            // Act
            var result = await useCase.ExecuteAsync(sesionId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(sesionExistente.Realizada);
            Assert.Equal(EstadoSesion.Completada, sesionExistente.Estado);
            _mockSesionRepository.Verify(x => x.UpdateAsync(sesionExistente), Times.Once);
            _mockSesionRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task FinalizarSesionUseCase_DeberiaMarcarNoAsistida_WhenRealizadaEsFalse()
        {
            // Arrange
            int sesionId = 1;
            int usuarioId = 5;
            var dto = new FinalizarSesionDto
            {
                SesionId = sesionId,
                Realizada = false
            };

            var sesionExistente = new Sesion
            {
                Id = sesionId,
                CitaId = 1,
                PlanTratamientoId = 1,
                FechaHora = DateTime.Now,
                Realizada = false,
                Estado = EstadoSesion.Programada
            };

            var sesionDto = new SesionDto
            {
                Id = sesionId,
                Realizada = false,
                Estado = "NoAsistio"
            };

            _mockSesionRepository.Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(sesionExistente);
            _mockSesionRepository.Setup(x => x.UpdateAsync(sesionExistente))
                .Returns(Task.CompletedTask);
            _mockSesionRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);
            _mockAuditoriaService.Setup(x => x.RegistrarAccion(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), 
                    It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<SesionDto>(sesionExistente))
                .Returns(sesionDto);

            var useCase = new FinalizarSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object);

            // Act
            var result = await useCase.ExecuteAsync(sesionId, dto, usuarioId);

            // Assert
            Assert.NotNull(result);
            Assert.False(sesionExistente.Realizada);
            Assert.Equal(EstadoSesion.NoAsistio, sesionExistente.Estado);
        }

        [Fact]
        public async Task FinalizarSesionUseCase_DeberiaLanzarExcepcion_WhenNoExiste()
        {
            // Arrange
            int sesionId = 999;
            var dto = new FinalizarSesionDto
            {
                SesionId = sesionId,
                Realizada = true
            };

            Sesion sesionExistente = null;

            _mockSesionRepository.Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(sesionExistente);

            var useCase = new FinalizarSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                useCase.ExecuteAsync(sesionId, dto));
        }

        [Fact]
        public async Task FinalizarSesionUseCase_NoDeberiaRegistrarAuditoria_WhenSesionEsRealizada()
        {
            // Arrange
            int sesionId = 1;
            int usuarioId = 5;
            var dto = new FinalizarSesionDto
            {
                SesionId = sesionId,
                Realizada = true,
                NotasSesion = "Sesión completada"
            };

            var sesionExistente = new Sesion
            {
                Id = sesionId,
                Realizada = false,
                Estado = EstadoSesion.Programada
            };

            var sesionDto = new SesionDto { Id = sesionId, Realizada = true };

            _mockSesionRepository.Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(sesionExistente);
            _mockSesionRepository.Setup(x => x.UpdateAsync(sesionExistente))
                .Returns(Task.CompletedTask);
            _mockSesionRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<SesionDto>(sesionExistente))
                .Returns(sesionDto);

            var useCase = new FinalizarSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object);

            // Act
            await useCase.ExecuteAsync(sesionId, dto, usuarioId);

            // Assert - No debe registrar auditoría cuando la sesión se completa (solo cuando se cancela)
            _mockAuditoriaService.Verify(x => x.RegistrarAccion(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), 
                It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task FinalizarSesionUseCase_DeberiaRegistrarAuditoria_WhenSesionNoAsistida()
        {
            // Arrange
            int sesionId = 1;
            int usuarioId = 5;
            var dto = new FinalizarSesionDto
            {
                SesionId = sesionId,
                Realizada = false
            };

            var sesionExistente = new Sesion
            {
                Id = sesionId,
                Realizada = false,
                Estado = EstadoSesion.Programada
            };

            var sesionDto = new SesionDto { Id = sesionId, Realizada = false };

            _mockSesionRepository.Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(sesionExistente);
            _mockSesionRepository.Setup(x => x.UpdateAsync(sesionExistente))
                .Returns(Task.CompletedTask);
            _mockSesionRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);
            _mockAuditoriaService.Setup(x => x.RegistrarAccion(
                    "CancelarSesion", "Sesion", sesionId, usuarioId, 
                    It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<SesionDto>(sesionExistente))
                .Returns(sesionDto);

            var useCase = new FinalizarSesionUseCase(
                _mockSesionRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object);

            // Act
            await useCase.ExecuteAsync(sesionId, dto, usuarioId);

            // Assert - Debe registrar auditoría cuando la sesión no fue asistida
            _mockAuditoriaService.Verify(x => x.RegistrarAccion(
                "CancelarSesion", "Sesion", sesionId, usuarioId, 
                It.IsAny<string>()), Times.Once);
        }

        #endregion
    }
}
