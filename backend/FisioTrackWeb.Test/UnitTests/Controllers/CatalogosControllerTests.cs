using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Catalogos;
using FisioTrackWeb.Application.UseCases.Pacientes;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class CatalogosControllerTests
    {
        private readonly Mock<IGetCatalogosUseCase> _mockGetCatalogosUseCase;
        private readonly Mock<IGetAllTiposDocumentoClinicoUseCase> _mockGetTiposDocClinicoUseCase;
        private readonly CatalogosController _controller;

        public CatalogosControllerTests()
        {
            _mockGetCatalogosUseCase = new Mock<IGetCatalogosUseCase>();
            _mockGetTiposDocClinicoUseCase = new Mock<IGetAllTiposDocumentoClinicoUseCase>();

            _controller = new CatalogosController(
                _mockGetCatalogosUseCase.Object,
                _mockGetTiposDocClinicoUseCase.Object
            );
        }

        #region GetGeneros Tests

        [Fact]
        public async Task GetGeneros_ReturnsOk_WithListOfGeneros()
        {
            // Arrange
            var generos = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Masculino" },
                new CatalogoDto { Id = 2, Nombre = "Femenino" },
                new CatalogoDto { Id = 3, Nombre = "Otro" }
            };

            _mockGetCatalogosUseCase
                .Setup(x => x.GetGenerosAsync())
                .ReturnsAsync(generos);

            // Act
            var result = await _controller.GetGeneros();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedGeneros = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedGeneros.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetGeneros_ReturnsEmptyList_WhenNoGenerosExist()
        {
            // Arrange
            var generos = new List<CatalogoDto>();
            _mockGetCatalogosUseCase
                .Setup(x => x.GetGenerosAsync())
                .ReturnsAsync(generos);

            // Act
            var result = await _controller.GetGeneros();

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedGeneros = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedGeneros.Should().BeEmpty();
        }

        #endregion

        #region GetEstadosCiviles Tests

        [Fact]
        public async Task GetEstadosCiviles_ReturnsOk_WithListOfEstadosCiviles()
        {
            // Arrange
            var estados = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Soltero" },
                new CatalogoDto { Id = 2, Nombre = "Casado" },
                new CatalogoDto { Id = 3, Nombre = "Divorciado" },
                new CatalogoDto { Id = 4, Nombre = "Viudo" }
            };

            _mockGetCatalogosUseCase
                .Setup(x => x.GetEstadosCivilesAsync())
                .ReturnsAsync(estados);

            // Act
            var result = await _controller.GetEstadosCiviles();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEstados = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedEstados.Should().HaveCount(4);
        }

        #endregion

        #region GetTiposSangre Tests

        [Fact]
        public async Task GetTiposSangre_ReturnsOk_WithListOfTiposSangre()
        {
            // Arrange
            var tiposSangre = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "A+" },
                new CatalogoDto { Id = 2, Nombre = "A-" },
                new CatalogoDto { Id = 3, Nombre = "B+" },
                new CatalogoDto { Id = 4, Nombre = "B-" },
                new CatalogoDto { Id = 5, Nombre = "O+" },
                new CatalogoDto { Id = 6, Nombre = "O-" },
                new CatalogoDto { Id = 7, Nombre = "AB+" },
                new CatalogoDto { Id = 8, Nombre = "AB-" }
            };

            _mockGetCatalogosUseCase
                .Setup(x => x.GetTiposSangreAsync())
                .ReturnsAsync(tiposSangre);

            // Act
            var result = await _controller.GetTiposSangre();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedTipos.Should().HaveCount(8);
        }

        #endregion

        #region GetTiposDocumentoPersona Tests

        [Fact]
        public async Task GetTiposDocumentoPersona_ReturnsOk_WithListOfTiposDocumento()
        {
            // Arrange
            var tiposDoc = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Cédula de Ciudadanía" },
                new CatalogoDto { Id = 2, Nombre = "Cédula de Extranjería" },
                new CatalogoDto { Id = 3, Nombre = "Pasaporte" },
                new CatalogoDto { Id = 4, Nombre = "Tarjeta de Identidad" }
            };

            _mockGetCatalogosUseCase
                .Setup(x => x.GetTiposDocumentoAsync())
                .ReturnsAsync(tiposDoc);

            // Act
            var result = await _controller.GetTiposDocumentoPersona();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedTipos.Should().HaveCount(4);
        }

        #endregion

        #region GetEstadosCitas Tests

        [Fact]
        public async Task GetEstadosCitas_ReturnsOk_WithListOfEstadosCitas()
        {
            // Arrange
            var estadosCitas = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Pendiente" },
                new CatalogoDto { Id = 2, Nombre = "Confirmada" },
                new CatalogoDto { Id = 3, Nombre = "Cancelada" },
                new CatalogoDto { Id = 4, Nombre = "Completada" }
            };

            _mockGetCatalogosUseCase
                .Setup(x => x.GetEstadosCitasAsync())
                .ReturnsAsync(estadosCitas);

            // Act
            var result = await _controller.GetEstadosCitas();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEstados = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedEstados.Should().HaveCount(4);
        }

        #endregion

        #region GetEstadosPlan Tests

        [Fact]
        public async Task GetEstadosPlan_ReturnsOk_WithListOfEstadosPlan()
        {
            // Arrange
            var estadosPlan = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Activo" },
                new CatalogoDto { Id = 2, Nombre = "Completado" },
                new CatalogoDto { Id = 3, Nombre = "Cancelado" },
                new CatalogoDto { Id = 4, Nombre = "En Evaluación" }
            };

            _mockGetCatalogosUseCase
                .Setup(x => x.GetEstadosPlanAsync())
                .ReturnsAsync(estadosPlan);

            // Act
            var result = await _controller.GetEstadosPlan();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEstados = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedEstados.Should().HaveCount(4);
        }

        #endregion

        #region GetTiposDocumentoClinico Tests

        [Fact]
        public async Task GetTiposDocumentoClinico_ReturnsOk_WithListOfTiposDocumentoClinico()
        {
            // Arrange
            var tiposDocClinico = new List<TipoDocumentoClinicoDto>
            {
                new TipoDocumentoClinicoDto { Id = 1, NombreDocumento = "Historia Clínica" },
                new TipoDocumentoClinicoDto { Id = 2, NombreDocumento = "Orden Médica" },
                new TipoDocumentoClinicoDto { Id = 3, NombreDocumento = "Resultado de Laboratorio" },
                new TipoDocumentoClinicoDto { Id = 4, NombreDocumento = "Imagen Diagnóstica" }
            };

            _mockGetTiposDocClinicoUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(tiposDocClinico);

            // Act
            var result = await _controller.GetTiposDocumentoClinico();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<TipoDocumentoClinicoDto>>().Subject;
            returnedTipos.Should().HaveCount(4);
        }

        [Fact]
        public async Task GetTiposDocumentoClinico_ReturnsEmptyList_WhenNoTiposExist()
        {
            // Arrange
            var tiposDocClinico = new List<TipoDocumentoClinicoDto>();
            _mockGetTiposDocClinicoUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(tiposDocClinico);

            // Act
            var result = await _controller.GetTiposDocumentoClinico();

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<TipoDocumentoClinicoDto>>().Subject;
            returnedTipos.Should().BeEmpty();
        }

        [Fact]
        public async Task GetTiposDocumentoClinico_CallsUseCase_Once()
        {
            // Arrange
            _mockGetTiposDocClinicoUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(new List<TipoDocumentoClinicoDto>());

            // Act
            await _controller.GetTiposDocumentoClinico();

            // Assert
            _mockGetTiposDocClinicoUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region GetEps Tests

        [Fact]
        public void GetEps_ReturnsOk_WithListOfEps()
        {
            var result = _controller.GetEps();

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEps = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedEps.Should().NotBeEmpty();
        }

        #endregion

        #region GetCie10 Tests

        [Fact]
        public void GetCie10_ReturnsOk_WithListOfCie10()
        {
            var result = _controller.GetCie10();

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedCie10 = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedCie10.Should().HaveCount(15);
        }

        #endregion

        #region GetProcedimientos Tests

        [Fact]
        public void GetProcedimientos_ReturnsOk_WithListOfProcedimientos()
        {
            var result = _controller.GetProcedimientos();

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedProcs = okResult.Value.Should().BeAssignableTo<IEnumerable<CatalogoDto>>().Subject;
            returnedProcs.Should().HaveCount(12);
        }

        #endregion
    }
}
