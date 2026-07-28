using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using System.Security.Claims;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class PlanesTratamientoControllerTests
    {
        private readonly Mock<ICreatePlanTratamientoUseCase> _mockCreatePlanTratamientoUseCase;
        private readonly Mock<IUpdatePlanTratamientoUseCase> _mockUpdatePlanTratamientoUseCase;
        private readonly Mock<IGetPlanesByPacienteUseCase> _mockGetPlanesByPacienteUseCase;
        private readonly Mock<IGetPlanesParaReevaluacionUseCase> _mockGetPlanesParaReevaluacionUseCase;
        private readonly Mock<IGetPlanesByFisioterapeutaUseCase> _mockGetPlanesByFisioterapeutaUseCase;
        private readonly Mock<IPlanTratamientoRepository> _mockPlanRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly PlanesTratamientoController _controller;

        public PlanesTratamientoControllerTests()
        {
            _mockCreatePlanTratamientoUseCase = new Mock<ICreatePlanTratamientoUseCase>();
            _mockUpdatePlanTratamientoUseCase = new Mock<IUpdatePlanTratamientoUseCase>();
            _mockGetPlanesByPacienteUseCase = new Mock<IGetPlanesByPacienteUseCase>();
            _mockGetPlanesParaReevaluacionUseCase = new Mock<IGetPlanesParaReevaluacionUseCase>();
            _mockGetPlanesByFisioterapeutaUseCase = new Mock<IGetPlanesByFisioterapeutaUseCase>();
            _mockPlanRepository = new Mock<IPlanTratamientoRepository>();
            _mockMapper = new Mock<IMapper>();
            
            _controller = new PlanesTratamientoController(
                _mockCreatePlanTratamientoUseCase.Object,
                _mockUpdatePlanTratamientoUseCase.Object,
                _mockGetPlanesByPacienteUseCase.Object,
                _mockGetPlanesParaReevaluacionUseCase.Object,
                _mockGetPlanesByFisioterapeutaUseCase.Object,
                _mockPlanRepository.Object,
                _mockMapper.Object);

            // Setup user claims for authorized endpoints
            var claims = new List<Claim> { new Claim("UsuarioId", "1") };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            _controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = principal }
            };
        }

        #region GetAll

        [Fact]
        public async Task GetAll_DeberiaRetornarPlanes_WhenExistenPlanes()
        {
            // Arrange
            var planes = new List<FisioTrackWeb.Domain.Entities.PlanTratamiento>
            {
                new FisioTrackWeb.Domain.Entities.PlanTratamiento { Id = 1, PacienteId = 1 }
            };
            var planesDto = new List<PlanTratamientoDto>
            {
                new PlanTratamientoDto { Id = 1, PacienteId = 1 }
            };

            _mockPlanRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(planes);
            _mockMapper.Setup(x => x.Map<IEnumerable<PlanTratamientoDto>>(planes)).Returns(planesDto);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockPlanRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAll_DeberiaRetornarListaVacia_WhenNoExistenPlanes()
        {
            // Arrange
            var planes = new List<FisioTrackWeb.Domain.Entities.PlanTratamiento>();
            var planesDto = new List<PlanTratamientoDto>();

            _mockPlanRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(planes);
            _mockMapper.Setup(x => x.Map<IEnumerable<PlanTratamientoDto>>(planes)).Returns(planesDto);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockPlanRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetByPaciente

        [Fact]
        public async Task GetByPaciente_DeberiaRetornarPlanes_WhenExisten()
        {
            // Arrange
            int pacienteId = 1;
            var planes = new List<PlanTratamientoDto>
            {
                new PlanTratamientoDto { Id = 1, PacienteId = pacienteId }
            };

            _mockGetPlanesByPacienteUseCase
                .Setup(x => x.ExecuteAsync(pacienteId))
                .ReturnsAsync(planes);

            // Act
            var result = await _controller.GetByPaciente(pacienteId);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockGetPlanesByPacienteUseCase.Verify(x => x.ExecuteAsync(pacienteId), Times.Once);
        }

        #endregion

        #region GetPlanesParaReevaluacion

        [Fact]
        public async Task GetPlanesParaReevaluacion_DeberiaRetornarPlanes()
        {
            // Arrange
            var planes = new List<PlanTratamientoDto>
            {
                new PlanTratamientoDto { Id = 1, RequiereReevaluacion = true }
            };

            _mockGetPlanesParaReevaluacionUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(planes);

            // Act
            var result = await _controller.GetPlanesParaReevaluacion();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockGetPlanesParaReevaluacionUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region GetByFisioterapeuta

        [Fact]
        public async Task GetByFisioterapeuta_DeberiaRetornarPlanes()
        {
            // Arrange
            int fisioterapeutaId = 1;
            var planes = new List<PlanTratamientoDto>
            {
                new PlanTratamientoDto { Id = 1, FisioterapeutaResponsableId = fisioterapeutaId }
            };

            _mockGetPlanesByFisioterapeutaUseCase
                .Setup(x => x.ExecuteAsync(fisioterapeutaId))
                .ReturnsAsync(planes);

            // Act
            var result = await _controller.GetByFisioterapeuta(fisioterapeutaId);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockGetPlanesByFisioterapeutaUseCase.Verify(x => x.ExecuteAsync(fisioterapeutaId), Times.Once);
        }

        #endregion

        #region PostPlan

        [Fact]
        public async Task PostPlan_DeberiaRetornarOk_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreatePlanTratamientoDto
            {
                PacienteId = 1,
                TiposTerapiaId = 1,
                SesionesProgramadas = 10,
                FrecuenciaSemanal = 2,
                FechaInicio = DateTime.Now,
                FechaProyeccionFin = DateTime.Now.AddMonths(2)
            };

            var planCreado = new PlanTratamientoDto
            {
                Id = 10,
                PacienteId = dto.PacienteId,
                SesionesProgramadas = dto.SesionesProgramadas
            };

            _mockCreatePlanTratamientoUseCase
                .Setup(x => x.ExecuteAsync(dto, 1))
                .ReturnsAsync(planCreado);

            // Act
            var result = await _controller.PostPlan(dto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockCreatePlanTratamientoUseCase.Verify(x => x.ExecuteAsync(dto, 1), Times.Once);
        }

        #endregion

        #region PostPlan - Claim missing

        [Fact]
        public async Task PostPlan_WithoutClaim_UsesDefaultUserId()
        {
            // Arrange
            var controller = new PlanesTratamientoController(
                _mockCreatePlanTratamientoUseCase.Object,
                _mockUpdatePlanTratamientoUseCase.Object,
                _mockGetPlanesByPacienteUseCase.Object,
                _mockGetPlanesParaReevaluacionUseCase.Object,
                _mockGetPlanesByFisioterapeutaUseCase.Object,
                _mockPlanRepository.Object,
                _mockMapper.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = new ClaimsPrincipal() }
            };

            var dto = new CreatePlanTratamientoDto
            {
                PacienteId = 1,
                TiposTerapiaId = 1,
                SesionesProgramadas = 10,
                FrecuenciaSemanal = 2,
                FechaInicio = DateTime.Now,
                FechaProyeccionFin = DateTime.Now.AddMonths(2)
            };

            var planCreado = new PlanTratamientoDto { Id = 10, PacienteId = 1 };

            _mockCreatePlanTratamientoUseCase
                .Setup(x => x.ExecuteAsync(dto, 0))
                .ReturnsAsync(planCreado);

            // Act
            var result = await controller.PostPlan(dto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockCreatePlanTratamientoUseCase.Verify(x => x.ExecuteAsync(dto, 0), Times.Once);
        }

        #endregion

        #region PutPlan

        [Fact]
        public async Task PutPlan_DeberiaRetornarOk_WhenActualizacionExitosa()
        {
            // Arrange
            int id = 1;
            var dto = new UpdatePlanTratamientoDto
            {
                Id = id,
                EsCasoComplejo = true
            };

            var planActualizado = new PlanTratamientoDto
            {
                Id = id,
                EsCasoComplejo = true
            };

            _mockUpdatePlanTratamientoUseCase
                .Setup(x => x.ExecuteAsync(dto, 1, false))
                .ReturnsAsync(planActualizado);

            // Act
            var result = await _controller.PutPlan(id, dto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockUpdatePlanTratamientoUseCase.Verify(x => x.ExecuteAsync(dto, 1, false), Times.Once);
        }

        [Fact]
        public async Task PutPlan_DeberiaRetornarBadRequest_WhenIdsNoCoinciden()
        {
            // Arrange
            int id = 1;
            var dto = new UpdatePlanTratamientoDto { Id = 2 };

            // Act
            var result = await _controller.PutPlan(id, dto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            _mockUpdatePlanTratamientoUseCase.Verify(x => x.ExecuteAsync(It.IsAny<UpdatePlanTratamientoDto>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public async Task PutPlan_DeberiaRetornarNotFound_WhenPlanNoExiste()
        {
            // Arrange
            int id = 99;
            var dto = new UpdatePlanTratamientoDto { Id = id };

            _mockUpdatePlanTratamientoUseCase
                .Setup(x => x.ExecuteAsync(dto, 1, false))
                .Throws(new Exception("Plan no encontrado"));

            // Act
            var result = await _controller.PutPlan(id, dto);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region CerrarPlan

        [Fact]
        public async Task CerrarPlan_DeberiaRetornarOk_WhenCierreExitoso()
        {
            // Arrange
            int id = 1;
            var dto = new UpdatePlanTratamientoDto
            {
                Id = id,
                FechaRealCierre = DateTime.Now
            };

            var planCerrado = new PlanTratamientoDto
            {
                Id = id,
                FechaRealCierre = dto.FechaRealCierre
            };

            _mockUpdatePlanTratamientoUseCase
                .Setup(x => x.ExecuteAsync(dto, 1, true))
                .ReturnsAsync(planCerrado);

            // Act
            var result = await _controller.CerrarPlan(id, dto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockUpdatePlanTratamientoUseCase.Verify(x => x.ExecuteAsync(dto, 1, true), Times.Once);
        }

        [Fact]
        public async Task CerrarPlan_DeberiaRetornarBadRequest_WhenFechaCierreNull()
        {
            // Arrange
            int id = 1;
            var dto = new UpdatePlanTratamientoDto
            {
                Id = id,
                FechaRealCierre = null
            };

            // Act
            var result = await _controller.CerrarPlan(id, dto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            _mockUpdatePlanTratamientoUseCase.Verify(x => x.ExecuteAsync(It.IsAny<UpdatePlanTratamientoDto>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public async Task CerrarPlan_DeberiaRetornarBadRequest_WhenIdsNoCoinciden()
        {
            // Arrange
            int id = 1;
            var dto = new UpdatePlanTratamientoDto { Id = 2 };

            // Act
            var result = await _controller.CerrarPlan(id, dto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_DeberiaRetornarOk_WhenPlanExiste()
        {
            // Arrange
            int planId = 1;
            var entity = new FisioTrackWeb.Domain.Entities.PlanTratamiento { Id = planId };
            var dto = new PlanTratamientoDto { Id = planId };

            _mockPlanRepository
                .Setup(x => x.GetByIdAsync(planId))
                .ReturnsAsync(entity);
            _mockMapper
                .Setup(x => x.Map<PlanTratamientoDto>(entity))
                .Returns(dto);

            // Act
            var result = await _controller.GetById(planId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedPlan = okResult.Value.Should().BeOfType<PlanTratamientoDto>().Subject;
            returnedPlan.Id.Should().Be(planId);
        }

        [Fact]
        public async Task GetById_DeberiaRetornarNotFound_WhenPlanNoExiste()
        {
            // Arrange
            int planId = 999;

            _mockPlanRepository
                .Setup(x => x.GetByIdAsync(planId))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.PlanTratamiento?)null);

            // Act
            var result = await _controller.GetById(planId);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_DeberiaRetornarNoContent_WhenPlanExiste()
        {
            // Arrange
            int planId = 1;
            var entity = new FisioTrackWeb.Domain.Entities.PlanTratamiento { Id = planId };

            _mockPlanRepository
                .Setup(x => x.GetByIdAsync(planId))
                .ReturnsAsync(entity);
            _mockPlanRepository
                .Setup(x => x.DeleteAsync(entity))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(planId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockPlanRepository.Verify(x => x.GetByIdAsync(planId), Times.Once);
            _mockPlanRepository.Verify(x => x.DeleteAsync(entity), Times.Once);
        }

        [Fact]
        public async Task Delete_DeberiaRetornarNotFound_WhenPlanNoExiste()
        {
            // Arrange
            int planId = 999;

            _mockPlanRepository
                .Setup(x => x.GetByIdAsync(planId))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.PlanTratamiento?)null);

            // Act
            var result = await _controller.Delete(planId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockPlanRepository.Verify(x => x.GetByIdAsync(planId), Times.Once);
            _mockPlanRepository.Verify(x => x.DeleteAsync(It.IsAny<FisioTrackWeb.Domain.Entities.PlanTratamiento>()), Times.Never);
        }

        #endregion
    }
}
