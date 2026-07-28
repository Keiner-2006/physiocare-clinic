using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Application.UseCases.Alergias;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class AlergiasControllerTests
    {
        private readonly Mock<IGetAllAlergiasUseCase> _mockGetAllUseCase;
        private readonly Mock<ICreateAlergiaPacienteUseCase> _mockCreateUseCase;
        private readonly AlergiasController _controller;

        public AlergiasControllerTests()
        {
            _mockGetAllUseCase = new Mock<IGetAllAlergiasUseCase>();
            _mockCreateUseCase = new Mock<ICreateAlergiaPacienteUseCase>();

            _controller = new AlergiasController(
                _mockGetAllUseCase.Object,
                _mockCreateUseCase.Object
            );
        }

        #region GetAlergias Tests

        [Fact]
        public async Task GetAlergias_ReturnsOkResult_WithListOfAlergias()
        {
            // Arrange
            var alergias = new List<AlergiaDto>
            {
                new AlergiaDto { Id = 1, NombreAlergia = "Polen", Descripcion = "Alergia al polen" },
                new AlergiaDto { Id = 2, NombreAlergia = "Polvo", Descripcion = "Alergia al polvo" }
            };

            _mockGetAllUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(alergias);

            // Act
            var result = await _controller.GetAlergias();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedAlergias = okResult.Value.Should().BeAssignableTo<IEnumerable<AlergiaDto>>().Subject;
            returnedAlergias.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAlergias_ReturnsEmptyList_WhenNoAlergiasExist()
        {
            // Arrange
            var alergias = new List<AlergiaDto>();
            _mockGetAllUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(alergias);

            // Act
            var result = await _controller.GetAlergias();

            var okResult = result.Result.Should().BeOfType<OkObjectResult            // Assert
>().Subject;
            var returnedAlergias = okResult.Value.Should().BeAssignableTo<IEnumerable<AlergiaDto>>().Subject;
            returnedAlergias.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAlergias_CallsUseCase_Once()
        {
            // Arrange
            _mockGetAllUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(new List<AlergiaDto>());

            // Act
            await _controller.GetAlergias();

            // Assert
            _mockGetAllUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region AddAlergiaPaciente Tests

        [Fact]
        public async Task AddAlergiaPaciente_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 1,
                Observaciones = "Alergia severa"
            };

            var createdAlergia = new AlergiaDto
            {
                Id = 1,
                NombreAlergia = "Polen",
                Descripcion = "Alergia severa"
            };

            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(createdAlergia);

            // Act
            var result = await _controller.AddAlergiaPaciente(createDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var alergia = okResult.Value.Should().BeOfType<AlergiaDto>().Subject;
            alergia.Id.Should().Be(1);
            alergia.NombreAlergia.Should().Be("Polen");
        }

        [Fact]
        public async Task AddAlergiaPaciente_ReturnsBadRequest_WhenExceptionThrown()
        {
            // Arrange
            var createDto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 999,
                Observaciones = "Test"
            };

            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ThrowsAsync(new Exception("La alergia no existe"));

            // Act
            var result = await _controller.AddAlergiaPaciente(createDto);

            // Assert
            var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequestResult.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task AddAlergiaPaciente_ReturnsBadRequest_WhenModelStateInvalid()
        {
            // Arrange
            var createDto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 1
            };

            _controller.ModelState.AddModelError("Error", "Model is invalid");

            // Act
            var result = await _controller.AddAlergiaPaciente(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task AddAlergiaPaciente_CallsUseCase_Once()
        {
            // Arrange
            var createDto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 1,
                Observaciones = "Test"
            };

            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(new AlergiaDto { Id = 1 });

            // Act
            await _controller.AddAlergiaPaciente(createDto);

            // Assert
            _mockCreateUseCase.Verify(x => x.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task AddAlergiaPaciente_ReturnsBadRequest_WhenExceptionWithInnerException()
        {
            // Arrange
            var createDto = new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 1,
                Observaciones = "Test"
            };

            var innerEx = new InvalidOperationException("FK violation");
            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ThrowsAsync(new Exception("Error al crear alergia", innerEx));

            // Act
            var result = await _controller.AddAlergiaPaciente(createDto);

            // Assert
            var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequestResult.Value.Should().NotBeNull();
        }

        #endregion
    }
}
