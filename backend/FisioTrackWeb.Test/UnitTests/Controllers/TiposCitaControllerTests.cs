using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.TiposCita;
using FisioTrackWeb.Application.UseCases.TiposCita;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class TiposCitaControllerTests
    {
        private readonly Mock<IGetAllTiposCitaUseCase> _mockGetAllTiposCitaUseCase;
        private readonly Mock<IGetTipoCitaByIdUseCase> _mockGetTipoCitaByIdUseCase;
        private readonly Mock<ICreateTipoCitaUseCase> _mockCreateTipoCitaUseCase;
        private readonly Mock<IUpdateTipoCitaUseCase> _mockUpdateTipoCitaUseCase;
        private readonly Mock<IDeleteTipoCitaUseCase> _mockDeleteTipoCitaUseCase;
        private readonly TiposCitaController _controller;

        public TiposCitaControllerTests()
        {
            _mockGetAllTiposCitaUseCase = new Mock<IGetAllTiposCitaUseCase>();
            _mockGetTipoCitaByIdUseCase = new Mock<IGetTipoCitaByIdUseCase>();
            _mockCreateTipoCitaUseCase = new Mock<ICreateTipoCitaUseCase>();
            _mockUpdateTipoCitaUseCase = new Mock<IUpdateTipoCitaUseCase>();
            _mockDeleteTipoCitaUseCase = new Mock<IDeleteTipoCitaUseCase>();
            
            _controller = new TiposCitaController(
                _mockGetAllTiposCitaUseCase.Object,
                _mockGetTipoCitaByIdUseCase.Object,
                _mockCreateTipoCitaUseCase.Object,
                _mockUpdateTipoCitaUseCase.Object,
                _mockDeleteTipoCitaUseCase.Object);
        }

        #region GetTiposCita (GetAll)

        [Fact]
        public async Task GetTiposCita_DeberiaRetornarTipos_WhenExistenTipos()
        {
            // Arrange
            var tipos = new List<TipoCitaDto>
            {
                new TipoCitaDto
                {
                    Id = 1,
                    Nombre = "Consulta Inicial",
                    Descripcion = "Primera consulta del paciente",
                    DuracionMinutos = 60,
                    ColorHex = "#FF0000",
                    RequiereDiagnostico = true,
                    EsActivo = true
                },
                new TipoCitaDto
                {
                    Id = 2,
                    Nombre = "Seguimiento",
                    Descripcion = "Consulta",
                    DuracionMinutos = 30,
                    ColorHex = "#00FF00",
                    RequiereDiagnostico = false,
                    EsActivo = true
                }
            };

            _mockGetAllTiposCitaUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(tipos);

            // Act
            var result = await _controller.GetTiposCita();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<TipoCitaDto>>().Subject;
            returnedTipos.Should().HaveCount(2);
            _mockGetAllTiposCitaUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTiposCita_DeberiaRetornarListaVacia_WhenNoExistenTipos()
        {
            // Arrange
            var tipos = new List<TipoCitaDto>();

            _mockGetAllTiposCitaUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(tipos);

            // Act
            var result = await _controller.GetTiposCita();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<TipoCitaDto>>().Subject;
            returnedTipos.Should().BeEmpty();
            _mockGetAllTiposCitaUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region GetTipoCita (GetById)

        [Fact]
        public async Task GetTipoCita_DeberiaRetornarTipo_WhenExiste()
        {
            // Arrange
            int id = 1;
            var tipo = new TipoCitaDto
            {
                Id = id,
                Nombre = "Consulta Inicial",
                Descripcion = "Primera consulta",
                DuracionMinutos = 60,
                ColorHex = "#FF0000",
                RequiereDiagnostico = true,
                EsActivo = true
            };

            _mockGetTipoCitaByIdUseCase
                .Setup(x => x.ExecuteAsync(id))
                .ReturnsAsync(tipo);

            // Act
            var result = await _controller.GetTipoCita(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipo = okResult.Value.Should().BeOfType<TipoCitaDto>().Subject;
            returnedTipo.Id.Should().Be(id);
            returnedTipo.Nombre.Should().Be("Consulta Inicial");
            _mockGetTipoCitaByIdUseCase.Verify(x => x.ExecuteAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetTipoCita_DeberiaRetornarNotFound_WhenNoExiste()
        {
            // Arrange
            int id = 99;

            _mockGetTipoCitaByIdUseCase
                .Setup(x => x.ExecuteAsync(id))
                .ReturnsAsync((TipoCitaDto?)null);

            // Act
            var result = await _controller.GetTipoCita(id);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
            _mockGetTipoCitaByIdUseCase.Verify(x => x.ExecuteAsync(id), Times.Once);
        }

        #endregion

        #region PostTipoCita (Create)

        [Fact]
        public async Task PostTipoCita_DeberiaRetornarCreated_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateTipoCitaDto
            {
                Nombre = "Nueva Consulta",
                Descripcion = "Descripción de nueva consulta",
                DuracionMinutos = 45,
                ColorHex = "#0000FF",
                RequiereDiagnostico = true,
                EsActivo = true
            };

            var tipoCreado = new TipoCitaDto
            {
                Id = 10,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                DuracionMinutos = dto.DuracionMinutos,
                ColorHex = dto.ColorHex,
                RequiereDiagnostico = dto.RequiereDiagnostico,
                EsActivo = dto.EsActivo
            };

            _mockCreateTipoCitaUseCase
                .Setup(x => x.ExecuteAsync(dto))
                .ReturnsAsync(tipoCreado);

            // Act
            var result = await _controller.PostTipoCita(dto);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result.Result!;
            createdResult.ActionName.Should().Be(nameof(TiposCitaController.GetTipoCita));
            createdResult.RouteValues!["id"].Should().Be(tipoCreado.Id);
            
            var returnedTipo = createdResult.Value.Should().BeOfType<TipoCitaDto>().Subject;
            returnedTipo.Id.Should().Be(tipoCreado.Id);
            returnedTipo.Nombre.Should().Be(tipoCreado.Nombre);
            
            _mockCreateTipoCitaUseCase.Verify(x => x.ExecuteAsync(dto), Times.Once);
        }

        #endregion

        #region PutTipoCita (Update)

        [Fact]
        public async Task PutTipoCita_DeberiaRetornarOk_WhenActualizacionExitosa()
        {
            // Arrange
            int id = 1;
            var dto = new CreateTipoCitaDto
            {
                Nombre = "Consulta Actualizada",
                Descripcion = "Nueva descripción",
                DuracionMinutos = 50,
                ColorHex = "#FFFF00",
                RequiereDiagnostico = false,
                EsActivo = true
            };

            var tipoActualizado = new TipoCitaDto
            {
                Id = id,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                DuracionMinutos = dto.DuracionMinutos,
                ColorHex = dto.ColorHex,
                RequiereDiagnostico = dto.RequiereDiagnostico,
                EsActivo = dto.EsActivo
            };

            _mockUpdateTipoCitaUseCase
                .Setup(x => x.ExecuteAsync(id, dto))
                .ReturnsAsync(tipoActualizado);

            // Act
            var result = await _controller.PutTipoCita(id, dto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipo = okResult.Value.Should().BeOfType<TipoCitaDto>().Subject;
            returnedTipo.Id.Should().Be(id);
            returnedTipo.Nombre.Should().Be(dto.Nombre);
            
            _mockUpdateTipoCitaUseCase.Verify(x => x.ExecuteAsync(id, dto), Times.Once);
        }

        [Fact]
        public async Task PutTipoCita_DeberiaRetornarNotFound_WhenTipoNoExiste()
        {
            // Arrange
            int id = 99;
            var dto = new CreateTipoCitaDto
            {
                Nombre = "Consulta Inexistente",
                Descripcion = "Descripción",
                DuracionMinutos = 60,
                ColorHex = "#000000",
                RequiereDiagnostico = true,
                EsActivo = true
            };

            _mockUpdateTipoCitaUseCase
                .Setup(x => x.ExecuteAsync(id, dto))
                .ReturnsAsync((TipoCitaDto?)null);

            // Act
            var result = await _controller.PutTipoCita(id, dto);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
            _mockUpdateTipoCitaUseCase.Verify(x => x.ExecuteAsync(id, dto), Times.Once);
        }

        #endregion

        #region DeleteTipoCita

        [Fact]
        public async Task DeleteTipoCita_DeberiaRetornarNoContent_WhenEliminacionExitosa()
        {
            // Arrange
            int id = 1;

            _mockDeleteTipoCitaUseCase
                .Setup(x => x.ExecuteAsync(id))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteTipoCita(id);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockDeleteTipoCitaUseCase.Verify(x => x.ExecuteAsync(id), Times.Once);
        }

        [Fact]
        public async Task DeleteTipoCita_DeberiaRetornarNotFound_WhenTipoNoExiste()
        {
            // Arrange
            int id = 99;

            _mockDeleteTipoCitaUseCase
                .Setup(x => x.ExecuteAsync(id))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteTipoCita(id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockDeleteTipoCitaUseCase.Verify(x => x.ExecuteAsync(id), Times.Once);
        }

        #endregion
    }
}
