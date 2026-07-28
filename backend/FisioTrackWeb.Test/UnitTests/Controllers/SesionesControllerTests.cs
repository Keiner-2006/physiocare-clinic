using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Application.UseCases.Sesiones;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class SesionesControllerTests
    {
        private readonly Mock<ICreateSesionUseCase> _mockCreateSesionUseCase;
        private readonly Mock<IGetSesionesByPlanUseCase> _mockGetSesionesByPlanUseCase;
        private readonly Mock<IUpdateSesionUseCase> _mockUpdateSesionUseCase;
        private readonly Mock<IFinalizarSesionUseCase> _mockFinalizarSesionUseCase;
        private readonly Mock<ISesionRecursosService> _mockSesionRecursosService;
        private readonly Mock<ISesionRepository> _mockSesionRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly SesionesController _controller;

        public SesionesControllerTests()
        {
            _mockCreateSesionUseCase = new Mock<ICreateSesionUseCase>();
            _mockGetSesionesByPlanUseCase = new Mock<IGetSesionesByPlanUseCase>();
            _mockUpdateSesionUseCase = new Mock<IUpdateSesionUseCase>();
            _mockFinalizarSesionUseCase = new Mock<IFinalizarSesionUseCase>();
            _mockSesionRecursosService = new Mock<ISesionRecursosService>();
            _mockSesionRepository = new Mock<ISesionRepository>();
            _mockMapper = new Mock<IMapper>();

            _controller = new SesionesController(
                _mockCreateSesionUseCase.Object,
                _mockGetSesionesByPlanUseCase.Object,
                _mockUpdateSesionUseCase.Object,
                _mockFinalizarSesionUseCase.Object,
                _mockSesionRecursosService.Object,
                _mockSesionRepository.Object,
                _mockMapper.Object
            );
        }

        #region PostSesion Tests

        [Fact]
        public async Task PostSesion_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now,
                NotasSesion = "Primera sesión"
            };

            var sesionDto = new SesionDto
            {
                Id = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                NotasSesion = "Primera sesión",
                FechaHora = DateTime.Now
            };

            _mockCreateSesionUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(sesionDto);

            // Act
            var result = await _controller.PostSesion(createDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesion = okResult.Value.Should().BeOfType<SesionDto>().Subject;
            returnedSesion.Id.Should().Be(1);
            returnedSesion.NotasSesion.Should().Be("Primera sesión");
        }

        [Fact]
        public async Task PostSesion_CallsUseCase_Once()
        {
            // Arrange
            var createDto = new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now
            };

            _mockCreateSesionUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(new SesionDto { Id = 1 });

            // Act
            await _controller.PostSesion(createDto);

            // Assert
            _mockCreateSesionUseCase.Verify(x => x.ExecuteAsync(createDto), Times.Once);
        }

        #endregion

        #region GetByPlan Tests

        [Fact]
        public async Task GetByPlan_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var sesiones = new List<SesionDto>
            {
                new SesionDto { Id = 1, CitaId = 1, PlanTratamientoId = 1 },
                new SesionDto { Id = 2, CitaId = 2, PlanTratamientoId = 1 }
            };

            _mockGetSesionesByPlanUseCase
                .Setup(x => x.ExecuteAsync(1))
                .ReturnsAsync(sesiones);

            // Act
            var result = await _controller.GetByPlan(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesiones = okResult.Value.Should().BeAssignableTo<IEnumerable<SesionDto>>().Subject;
            returnedSesiones.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetByPlan_ReturnsEmptyList_WhenNoSesionesExist()
        {
            // Arrange
            var sesiones = new List<SesionDto>();
            _mockGetSesionesByPlanUseCase
                .Setup(x => x.ExecuteAsync(1))
                .ReturnsAsync(sesiones);

            // Act
            var result = await _controller.GetByPlan(1);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesiones = okResult.Value.Should().BeAssignableTo<IEnumerable<SesionDto>>().Subject;
            returnedSesiones.Should().BeEmpty();
        }

        [Fact]
        public async Task GetByPlan_CallsUseCase_Once()
        {
            // Arrange
            _mockGetSesionesByPlanUseCase
                .Setup(x => x.ExecuteAsync(1))
                .ReturnsAsync(new List<SesionDto>());

            // Act
            await _controller.GetByPlan(1);

            // Assert
            _mockGetSesionesByPlanUseCase.Verify(x => x.ExecuteAsync(1), Times.Once);
        }

        #endregion

        #region UpdateSesion Tests

        [Fact]
        public async Task UpdateSesion_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var updateDto = new UpdateSesionDto
            {
                Id = 1,
                NotasSesion = "Sesión actualizada",
                ProgresoRealizado = "Buen progreso"
            };

            var sesionDto = new SesionDto
            {
                Id = 1,
                NotasSesion = "Sesión actualizada",
                ProgresoRealizado = "Buen progreso"
            };

            _mockUpdateSesionUseCase
                .Setup(x => x.ExecuteAsync(updateDto))
                .ReturnsAsync(sesionDto);

            // Act
            var result = await _controller.UpdateSesion(1, updateDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesion = okResult.Value.Should().BeOfType<SesionDto>().Subject;
            returnedSesion.NotasSesion.Should().Be("Sesión actualizada");
        }

        [Fact]
        public async Task UpdateSesion_ReturnsNotFound_WhenExceptionThrown()
        {
            // Arrange
            var updateDto = new UpdateSesionDto { Id = 1 };

            _mockUpdateSesionUseCase
                .Setup(x => x.ExecuteAsync(updateDto))
                .ThrowsAsync(new InvalidOperationException("Sesión no encontrada"));

            // Act
            var result = await _controller.UpdateSesion(1, updateDto);

            // Assert
            var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
            notFoundResult.Value.Should().NotBeNull();
        }

        #endregion

        #region FinalizarSesion Tests

        [Fact]
        public async Task FinalizarSesion_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var finalizarDto = new FinalizarSesionDto
            {
                SesionId = 1,
                NotasSesion = "Sesión completada",
                ProgresoRealizado = "Excelente",
                Realizada = true
            };

            var sesionDto = new SesionDto
            {
                Id = 1,
                NotasSesion = "Sesión completada",
                ProgresoRealizado = "Excelente",
                Realizada = true,
                Estado = "Completada"
            };

            SetupUserClaims(1);

            _mockFinalizarSesionUseCase
                .Setup(x => x.ExecuteAsync(1, finalizarDto, 1))
                .ReturnsAsync(sesionDto);

            // Act
            var result = await _controller.FinalizarSesion(1, finalizarDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesion = okResult.Value.Should().BeOfType<SesionDto>().Subject;
            returnedSesion.Realizada.Should().BeTrue();
        }

        [Fact]
        public async Task FinalizarSesion_ReturnsNotFound_WhenExceptionThrown()
        {
            // Arrange
            var finalizarDto = new FinalizarSesionDto { SesionId = 1 };

            SetupUserClaims(1);

            _mockFinalizarSesionUseCase
                .Setup(x => x.ExecuteAsync(1, finalizarDto, 1))
                .ThrowsAsync(new InvalidOperationException("Sesión no encontrada"));

            // Act
            var result = await _controller.FinalizarSesion(1, finalizarDto);

            // Assert
            var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        }

        [Fact]
        public async Task FinalizarSesion_WithoutClaim_UsesDefaultUserId()
        {
            // Arrange
            var controller = new SesionesController(
                _mockCreateSesionUseCase.Object,
                _mockGetSesionesByPlanUseCase.Object,
                _mockUpdateSesionUseCase.Object,
                _mockFinalizarSesionUseCase.Object,
                _mockSesionRecursosService.Object,
                _mockSesionRepository.Object,
                _mockMapper.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
            };

            var finalizarDto = new FinalizarSesionDto { SesionId = 1, Realizada = true };

            _mockFinalizarSesionUseCase
                .Setup(x => x.ExecuteAsync(1, finalizarDto, 0))
                .ReturnsAsync(new SesionDto { Id = 1 });

            // Act
            var result = await controller.FinalizarSesion(1, finalizarDto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockFinalizarSesionUseCase.Verify(x => x.ExecuteAsync(1, finalizarDto, 0), Times.Once);
        }

        [Fact]
        public async Task FinalizarSesion_CallsUseCase_Once()
        {
            // Arrange
            var finalizarDto = new FinalizarSesionDto
            {
                SesionId = 1,
                Realizada = true
            };

            SetupUserClaims(1);

            _mockFinalizarSesionUseCase
                .Setup(x => x.ExecuteAsync(1, finalizarDto, 1))
                .ReturnsAsync(new SesionDto { Id = 1 });

            // Act
            await _controller.FinalizarSesion(1, finalizarDto);

            // Assert
            _mockFinalizarSesionUseCase.Verify(x => x.ExecuteAsync(1, finalizarDto, 1), Times.Once);
        }

        #endregion

        #region GetRecursosUtilizados Tests

        [Fact]
        public async Task GetRecursosUtilizados_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var recursos = new List<RecursoUtilizadoDto>
            {
                new RecursoUtilizadoDto { Id = 1, RecursoTerapiaId = 1, NombreRecurso = "Bola de terapia", CantidadUtilizada = 2 },
                new RecursoUtilizadoDto { Id = 2, RecursoTerapiaId = 2, NombreRecurso = "Bandas elásticas", CantidadUtilizada = 1 }
            };

            _mockSesionRecursosService
                .Setup(x => x.GetRecursosBySesionAsync(1))
                .ReturnsAsync(recursos);

            // Act
            var result = await _controller.GetRecursosUtilizados(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecursos = okResult.Value.Should().BeAssignableTo<IEnumerable<RecursoUtilizadoDto>>().Subject;
            returnedRecursos.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetRecursosUtilizados_ReturnsNotFound_WhenExceptionThrown()
        {
            // Arrange
            _mockSesionRecursosService
                .Setup(x => x.GetRecursosBySesionAsync(1))
                .ThrowsAsync(new Exception("Sesión no encontrada"));

            // Act
            var result = await _controller.GetRecursosUtilizados(1);

            // Assert
            var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        }

        #endregion

        #region AddRecursoUtilizado Tests

        [Fact]
        public async Task AddRecursoUtilizado_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateRecursoUtilizadoDto
            {
                RecursoTerapiaId = 1,
                CantidadUtilizada = 2
            };

            var recursoDto = new RecursoUtilizadoDto
            {
                Id = 1,
                RecursoTerapiaId = 1,
                NombreRecurso = "Bola de terapia",
                CantidadUtilizada = 2
            };

            _mockSesionRecursosService
                .Setup(x => x.AddRecursoToSesionAsync(1, createDto))
                .ReturnsAsync(recursoDto);

            // Act
            var result = await _controller.AddRecursoUtilizado(1, createDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecurso = okResult.Value.Should().BeOfType<RecursoUtilizadoDto>().Subject;
            returnedRecurso.CantidadUtilizada.Should().Be(2);
        }

        [Fact]
        public async Task AddRecursoUtilizado_ReturnsBadRequest_WhenExceptionThrown()
        {
            // Arrange
            var createDto = new CreateRecursoUtilizadoDto
            {
                RecursoTerapiaId = 999,
                CantidadUtilizada = 2
            };

            _mockSesionRecursosService
                .Setup(x => x.AddRecursoToSesionAsync(1, createDto))
                .ThrowsAsync(new Exception("Recurso no encontrado"));

            // Act
            var result = await _controller.AddRecursoUtilizado(1, createDto);

            // Assert
            var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        }

        #endregion

        #region GetSesionCompleta Tests

        [Fact]
        public async Task GetSesionCompleta_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var sesionCompleta = new SesionConRecursosDto
            {
                Id = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                NotasSesion = "Sesión completa",
                RecursosUtilizados = new List<RecursoUtilizadoDto>
                {
                    new RecursoUtilizadoDto { Id = 1, RecursoTerapiaId = 1, NombreRecurso = "Bola", CantidadUtilizada = 1 }
                }
            };

            _mockSesionRecursosService
                .Setup(x => x.GetSesionWithRecursosAsync(1))
                .ReturnsAsync(sesionCompleta);

            // Act
            var result = await _controller.GetSesionCompleta(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesion = okResult.Value.Should().BeOfType<SesionConRecursosDto>().Subject;
            returnedSesion.Id.Should().Be(1);
            returnedSesion.RecursosUtilizados.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetSesionCompleta_ReturnsNotFound_WhenExceptionThrown()
        {
            // Arrange
            _mockSesionRecursosService
                .Setup(x => x.GetSesionWithRecursosAsync(1))
                .ThrowsAsync(new Exception("Sesión no encontrada"));

            // Act
            var result = await _controller.GetSesionCompleta(1);

            // Assert
            var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        }

        #endregion

        #region DeleteRecursoUtilizado Tests

        [Fact]
        public async Task DeleteRecursoUtilizado_ReturnsNoContent_WhenSuccessful()
        {
            // Arrange
            _mockSesionRecursosService
                .Setup(x => x.DeleteRecursoUtilizadoAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteRecursoUtilizado(1, 1);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task DeleteRecursoUtilizado_ReturnsNotFound_WhenExceptionThrown()
        {
            // Arrange
            _mockSesionRecursosService
                .Setup(x => x.DeleteRecursoUtilizadoAsync(1))
                .ThrowsAsync(new Exception("Recurso no encontrado"));

            // Act
            var result = await _controller.DeleteRecursoUtilizado(1, 1);

            // Assert
            var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        }

        #endregion

        #region Helper Methods

        private void SetupUserClaims(int usuarioId)
        {
            var claims = new List<Claim>
            {
                new Claim("UsuarioId", usuarioId.ToString())
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        #endregion

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ReturnsOk_WithListOfSesiones()
        {
            // Arrange
            var sesiones = new List<Sesion>
            {
                new Sesion { Id = 1, CitaId = 1 },
                new Sesion { Id = 2, CitaId = 2 }
            };
            var sesionesDto = new List<SesionDto>
            {
                new SesionDto { Id = 1, CitaId = 1 },
                new SesionDto { Id = 2, CitaId = 2 }
            };

            _mockSesionRepository
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(sesiones);
            _mockMapper
                .Setup(x => x.Map<IEnumerable<SesionDto>>(sesiones))
                .Returns(sesionesDto);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesiones = okResult.Value.Should().BeAssignableTo<IEnumerable<SesionDto>>().Subject;
            returnedSesiones.Should().HaveCount(2);
            _mockSesionRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoSesionesExist()
        {
            // Arrange
            var sesiones = new List<Sesion>();
            var sesionesDto = new List<SesionDto>();

            _mockSesionRepository
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(sesiones);
            _mockMapper
                .Setup(x => x.Map<IEnumerable<SesionDto>>(sesiones))
                .Returns(sesionesDto);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesiones = okResult.Value.Should().BeAssignableTo<IEnumerable<SesionDto>>().Subject;
            returnedSesiones.Should().BeEmpty();
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_ReturnsOk_WhenSesionExists()
        {
            // Arrange
            int sesionId = 1;
            var entity = new Sesion { Id = sesionId };
            var dto = new SesionDto { Id = sesionId };

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(entity);
            _mockMapper
                .Setup(x => x.Map<SesionDto>(entity))
                .Returns(dto);

            // Act
            var result = await _controller.GetById(sesionId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedSesion = okResult.Value.Should().BeOfType<SesionDto>().Subject;
            returnedSesion.Id.Should().Be(sesionId);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenSesionDoesNotExist()
        {
            // Arrange
            int sesionId = 999;

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync((Sesion?)null);

            // Act
            var result = await _controller.GetById(sesionId);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenSesionExists()
        {
            // Arrange
            int sesionId = 1;
            var entity = new Sesion { Id = sesionId };

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync(entity);
            _mockSesionRepository
                .Setup(x => x.DeleteAsync(entity))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(sesionId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockSesionRepository.Verify(x => x.GetByIdAsync(sesionId), Times.Once);
            _mockSesionRepository.Verify(x => x.DeleteAsync(entity), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenSesionDoesNotExist()
        {
            // Arrange
            int sesionId = 999;

            _mockSesionRepository
                .Setup(x => x.GetByIdAsync(sesionId))
                .ReturnsAsync((Sesion?)null);

            // Act
            var result = await _controller.Delete(sesionId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockSesionRepository.Verify(x => x.GetByIdAsync(sesionId), Times.Once);
            _mockSesionRepository.Verify(x => x.DeleteAsync(It.IsAny<Sesion>()), Times.Never);
        }

        #endregion
    }
}
