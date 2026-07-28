using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Application.UseCases.Pagos;
using FisioTrackWeb.Domain.Common;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    /// <summary>
    /// Tests para PagosController
    /// </summary>
    public class PagosControllerTests
    {
        private readonly Mock<IRegistrarPagoUseCase> _mockRegistrarPagoUseCase;
        private readonly Mock<ITransaccionPagoRepository> _mockPagoRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly FisioTrackWeb.Api.Controllers.PagosController _controller;

        public PagosControllerTests()
        {
            _mockRegistrarPagoUseCase = new Mock<IRegistrarPagoUseCase>();
            _mockPagoRepository = new Mock<ITransaccionPagoRepository>();
            _mockMapper = new Mock<IMapper>();
            _controller = new FisioTrackWeb.Api.Controllers.PagosController(
                _mockRegistrarPagoUseCase.Object,
                _mockPagoRepository.Object,
                _mockMapper.Object
            );
            
            // Setup default user claims
            var claims = new List<Claim>
            {
                new Claim("UsuarioId", "1")
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        [Fact]
        public async Task PostPago_WithValidDto_ReturnsOk()
        {
            // ARRANGE
            var createDto = new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 1,
                Monto = 50000,
                MetodoPago = 1 // Enum index
            };

            var createdPago = new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = createDto.PlanTratamientoId,
                Monto = createDto.Monto,
                MetodoPago = "Efectivo",
                FechaPago = DateTime.UtcNow
            };

            _mockRegistrarPagoUseCase
                .Setup(u => u.ExecuteAsync(It.IsAny<CreateTransaccionPagoDto>(), It.IsAny<int>()))
                .ReturnsAsync(createdPago);

            // ACT
            var result = await _controller.PostPago(createDto);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedPago = Assert.IsType<TransaccionPagoDto>(okResult.Value);
            Assert.Equal(createDto.Monto, returnedPago.Monto);

            _mockRegistrarPagoUseCase.Verify(
                u => u.ExecuteAsync(It.IsAny<CreateTransaccionPagoDto>(), It.IsAny<int>()), 
                Times.Once);
        }

        [Fact]
        public async Task PostPago_WithException_ReturnsBadRequest()
        {
            // ARRANGE
            var createDto = new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 1,
                Monto = 50000,
                MetodoPago = 1
            };

            _mockRegistrarPagoUseCase
                .Setup(u => u.ExecuteAsync(It.IsAny<CreateTransaccionPagoDto>(), It.IsAny<int>()))
                .ThrowsAsync(new Exception("Plan de tratamiento no encontrado"));

            // ACT
            var result = await _controller.PostPago(createDto);

            // ASSERT
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(400, badRequestResult.StatusCode);

            _mockRegistrarPagoUseCase.Verify(
                u => u.ExecuteAsync(It.IsAny<CreateTransaccionPagoDto>(), It.IsAny<int>()), 
                Times.Once);
        }

        [Fact]
        public async Task PostPago_WithoutClaim_UsesDefaultUserId()
        {
            // Arrange - controller without claims
            var controller = new FisioTrackWeb.Api.Controllers.PagosController(
                _mockRegistrarPagoUseCase.Object,
                _mockPagoRepository.Object,
                _mockMapper.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
            };

            var createDto = new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 1,
                Monto = 50000,
                MetodoPago = 1
            };

            var createdPago = new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = 1,
                Monto = 50000,
                MetodoPago = "Efectivo",
                FechaPago = DateTime.UtcNow
            };

            _mockRegistrarPagoUseCase
                .Setup(u => u.ExecuteAsync(It.IsAny<CreateTransaccionPagoDto>(), 0))
                .ReturnsAsync(createdPago);

            // Act
            var result = await controller.PostPago(createDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockRegistrarPagoUseCase.Verify(u => u.ExecuteAsync(It.IsAny<CreateTransaccionPagoDto>(), 0), Times.Once);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithListOfDtos()
        {
            // Arrange
            var entities = new List<TransaccionPago>
            {
                new TransaccionPago
                {
                    Id = 1,
                    PlanTratamientoId = 1,
                    Monto = 50000,
                    FechaPago = new DateTime(2025, 1, 15),
                    MetodoPago = MetodoPago.Efectivo
                },
                new TransaccionPago
                {
                    Id = 2,
                    PlanTratamientoId = 2,
                    Monto = 75000,
                    FechaPago = new DateTime(2025, 2, 20),
                    MetodoPago = MetodoPago.Transferencia
                }
            };

            var dtos = new List<TransaccionPagoDto>
            {
                new TransaccionPagoDto
                {
                    Id = 1,
                    PlanTratamientoId = 1,
                    Monto = 50000,
                    FechaPago = new DateTime(2025, 1, 15),
                    MetodoPago = "Efectivo"
                },
                new TransaccionPagoDto
                {
                    Id = 2,
                    PlanTratamientoId = 2,
                    Monto = 75000,
                    FechaPago = new DateTime(2025, 2, 20),
                    MetodoPago = "Transferencia"
                }
            };

            _mockPagoRepository
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(entities);

            _mockMapper
                .Setup(x => x.Map<IEnumerable<TransaccionPagoDto>>(entities))
                .Returns(dtos);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDtos = okResult.Value.Should().BeAssignableTo<IEnumerable<TransaccionPagoDto>>().Subject;
            returnedDtos.Should().HaveCount(2);
            _mockPagoRepository.Verify(x => x.GetAllAsync(), Times.Once);
            _mockMapper.Verify(x => x.Map<IEnumerable<TransaccionPagoDto>>(entities), Times.Once);
        }

        [Fact]
        public async Task GetById_WithValidId_ReturnsOkWithDto()
        {
            // Arrange
            int id = 1;
            var entity = new TransaccionPago
            {
                Id = id,
                PlanTratamientoId = 1,
                Monto = 50000,
                FechaPago = new DateTime(2025, 1, 15),
                MetodoPago = MetodoPago.Efectivo
            };

            var dto = new TransaccionPagoDto
            {
                Id = id,
                PlanTratamientoId = 1,
                Monto = 50000,
                FechaPago = new DateTime(2025, 1, 15),
                MetodoPago = "Efectivo"
            };

            _mockPagoRepository
                .Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync(entity);

            _mockMapper
                .Setup(x => x.Map<TransaccionPagoDto>(entity))
                .Returns(dto);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDto = okResult.Value.Should().BeOfType<TransaccionPagoDto>().Subject;
            returnedDto.Id.Should().Be(id);
            returnedDto.Monto.Should().Be(50000);
            _mockPagoRepository.Verify(x => x.GetByIdAsync(id), Times.Once);
            _mockMapper.Verify(x => x.Map<TransaccionPagoDto>(entity), Times.Once);
        }

        [Fact]
        public async Task GetById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int id = 99;

            _mockPagoRepository
                .Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync((TransaccionPago?)null);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
            _mockPagoRepository.Verify(x => x.GetByIdAsync(id), Times.Once);
            _mockMapper.Verify(x => x.Map<TransaccionPagoDto>(It.IsAny<TransaccionPago>()), Times.Never);
        }

        [Fact]
        public async Task GetHistorial_WithPlanId_ReturnsFilteredList()
        {
            // Arrange
            int planId = 1;
            var entities = new List<TransaccionPago>
            {
                new TransaccionPago
                {
                    Id = 1,
                    PlanTratamientoId = planId,
                    Monto = 50000,
                    FechaPago = new DateTime(2025, 1, 15),
                    MetodoPago = MetodoPago.Efectivo
                },
                new TransaccionPago
                {
                    Id = 2,
                    PlanTratamientoId = planId,
                    Monto = 75000,
                    FechaPago = new DateTime(2025, 2, 20),
                    MetodoPago = MetodoPago.Transferencia
                }
            };

            var dtos = new List<TransaccionPagoDto>
            {
                new TransaccionPagoDto
                {
                    Id = 1,
                    PlanTratamientoId = planId,
                    Monto = 50000,
                    FechaPago = new DateTime(2025, 1, 15),
                    MetodoPago = "Efectivo"
                },
                new TransaccionPagoDto
                {
                    Id = 2,
                    PlanTratamientoId = planId,
                    Monto = 75000,
                    FechaPago = new DateTime(2025, 2, 20),
                    MetodoPago = "Transferencia"
                }
            };

            _mockPagoRepository
                .Setup(x => x.GetByPlanTratamientoIdAsync(planId))
                .ReturnsAsync(entities);

            _mockMapper
                .Setup(x => x.Map<IEnumerable<TransaccionPagoDto>>(entities))
                .Returns(dtos);

            // Act
            var result = await _controller.GetHistorial(planId);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDtos = okResult.Value.Should().BeAssignableTo<IEnumerable<TransaccionPagoDto>>().Subject;
            returnedDtos.Should().HaveCount(2);
            returnedDtos.All(d => d.PlanTratamientoId == planId).Should().BeTrue();
            _mockPagoRepository.Verify(x => x.GetByPlanTratamientoIdAsync(planId), Times.Once);
            _mockMapper.Verify(x => x.Map<IEnumerable<TransaccionPagoDto>>(entities), Times.Once);
        }

        [Fact]
        public async Task GetHistorial_WithoutPlanId_ReturnsAll()
        {
            // Arrange
            var entities = new List<TransaccionPago>
            {
                new TransaccionPago
                {
                    Id = 1,
                    PlanTratamientoId = 1,
                    Monto = 50000,
                    FechaPago = new DateTime(2025, 1, 15),
                    MetodoPago = MetodoPago.Efectivo
                },
                new TransaccionPago
                {
                    Id = 2,
                    PlanTratamientoId = 2,
                    Monto = 75000,
                    FechaPago = new DateTime(2025, 2, 20),
                    MetodoPago = MetodoPago.Transferencia
                }
            };

            var dtos = new List<TransaccionPagoDto>
            {
                new TransaccionPagoDto
                {
                    Id = 1,
                    PlanTratamientoId = 1,
                    Monto = 50000,
                    FechaPago = new DateTime(2025, 1, 15),
                    MetodoPago = "Efectivo"
                },
                new TransaccionPagoDto
                {
                    Id = 2,
                    PlanTratamientoId = 2,
                    Monto = 75000,
                    FechaPago = new DateTime(2025, 2, 20),
                    MetodoPago = "Transferencia"
                }
            };

            _mockPagoRepository
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(entities);

            _mockMapper
                .Setup(x => x.Map<IEnumerable<TransaccionPagoDto>>(entities))
                .Returns(dtos);

            // Act
            var result = await _controller.GetHistorial(null);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDtos = okResult.Value.Should().BeAssignableTo<IEnumerable<TransaccionPagoDto>>().Subject;
            returnedDtos.Should().HaveCount(2);
            _mockPagoRepository.Verify(x => x.GetAllAsync(), Times.Once);
            _mockMapper.Verify(x => x.Map<IEnumerable<TransaccionPagoDto>>(entities), Times.Once);
        }
    }
}
