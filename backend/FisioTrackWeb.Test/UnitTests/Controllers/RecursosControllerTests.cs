using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Application.UseCases.Recursos;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class RecursosControllerTests
    {
        private readonly Mock<IGetAllRecursosUseCase> _mockGetAllRecursosUseCase;
        private readonly Mock<ICreateRecursoTerapiaUseCase> _mockCreateRecursoTerapiaUseCase;
        private readonly Mock<IUpdateRecursoTerapiaUseCase> _mockUpdateRecursoTerapiaUseCase;
        private readonly Mock<IRecursoTerapiaRepository> _mockRecursoRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly RecursosController _controller;

        public RecursosControllerTests()
        {
            _mockGetAllRecursosUseCase = new Mock<IGetAllRecursosUseCase>();
            _mockCreateRecursoTerapiaUseCase = new Mock<ICreateRecursoTerapiaUseCase>();
            _mockUpdateRecursoTerapiaUseCase = new Mock<IUpdateRecursoTerapiaUseCase>();
            _mockRecursoRepository = new Mock<IRecursoTerapiaRepository>();
            _mockMapper = new Mock<IMapper>();

            _controller = new RecursosController(
                _mockGetAllRecursosUseCase.Object,
                _mockCreateRecursoTerapiaUseCase.Object,
                _mockUpdateRecursoTerapiaUseCase.Object,
                _mockRecursoRepository.Object,
                _mockMapper.Object
            );
        }

        #region GetRecursos Tests

        [Fact]
        public async Task GetRecursos_ReturnsOkResult_WithListOfRecursos()
        {
            // Arrange
            var recursos = new List<RecursoTerapiaDto>
            {
                new RecursoTerapiaDto { Id = 1, NombreRecurso = "Camilla", Tipo = "CAMILLA", CantidadTotal = 5, CantidadDisponible = 3 },
                new RecursoTerapiaDto { Id = 2, NombreRecurso = "Bolas de ejercicios", Tipo = "CONSUMIBLE", CantidadTotal = 50, CantidadDisponible = 45 }
            };

            _mockGetAllRecursosUseCase
                .Setup(x => x.ExecuteAsync(It.IsAny<string>()))
                .ReturnsAsync(recursos);

            // Act
            var result = await _controller.GetRecursos();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecursos = okResult.Value.Should().BeAssignableTo<IEnumerable<RecursoTerapiaDto>>().Subject;
            returnedRecursos.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetRecursos_ReturnsEmptyList_WhenNoRecursosExist()
        {
            // Arrange
            var recursos = new List<RecursoTerapiaDto>();
            _mockGetAllRecursosUseCase
                .Setup(x => x.ExecuteAsync(It.IsAny<string>()))
                .ReturnsAsync(recursos);

            // Act
            var result = await _controller.GetRecursos();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecursos = okResult.Value.Should().BeAssignableTo<IEnumerable<RecursoTerapiaDto>>().Subject;
            returnedRecursos.Should().BeEmpty();
        }

        [Fact]
        public async Task GetRecursos_FiltersByTipo_WhenTipoParameterProvided()
        {
            // Arrange
            string tipoFilter = "EQUIPO";
            var recursos = new List<RecursoTerapiaDto>
            {
                new RecursoTerapiaDto { Id = 1, NombreRecurso = "TENS", Tipo = "EQUIPO" }
            };

            _mockGetAllRecursosUseCase
                .Setup(x => x.ExecuteAsync(tipoFilter))
                .ReturnsAsync(recursos);

            // Act
            var result = await _controller.GetRecursos(tipoFilter);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            _mockGetAllRecursosUseCase.Verify(x => x.ExecuteAsync(tipoFilter), Times.Once);
        }

        #endregion

        #region CreateRecurso Tests

        [Fact]
        public async Task CreateRecurso_ReturnsCreatedAtAction_WhenValidDto()
        {
            // Arrange
            var createDto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Nueva Camilla",
                Descripcion = "Camilla de terapia",
                CantidadTotal = 3,
                Tipo = "CAMILLA"
            };

            var createdRecurso = new RecursoTerapiaDto
            {
                Id = 1,
                NombreRecurso = "Nueva Camilla",
                Descripcion = "Camilla de terapia",
                CantidadTotal = 3,
                CantidadDisponible = 3,
                Tipo = "CAMILLA"
            };

            _mockCreateRecursoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(createdRecurso);

            // Act
            var result = await _controller.CreateRecurso(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(RecursosController.GetRecursos));
            var recurso = createdResult.Value.Should().BeOfType<RecursoTerapiaDto>().Subject;
            recurso.Id.Should().Be(1);
            recurso.NombreRecurso.Should().Be("Nueva Camilla");
        }

        [Fact]
        public async Task CreateRecurso_CallsUseCase_Once()
        {
            // Arrange
            var createDto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Test Resource",
                Tipo = "CONSUMIBLE",
                CantidadTotal = 10
            };

            _mockCreateRecursoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(new RecursoTerapiaDto { Id = 1 });

            // Act
            await _controller.CreateRecurso(createDto);

            // Assert
            _mockCreateRecursoTerapiaUseCase.Verify(x => x.ExecuteAsync(createDto), Times.Once);
        }

        #endregion

        #region UpdateRecurso Tests

        [Fact]
        public async Task UpdateRecurso_ReturnsOk_WhenResourceExists()
        {
            // Arrange
            int recursoId = 1;
            var updateDto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Camilla Actualizada",
                Descripcion = "Nueva descripción",
                CantidadTotal = 5,
                Tipo = "CAMILLA"
            };

            var updatedRecurso = new RecursoTerapiaDto
            {
                Id = recursoId,
                NombreRecurso = "Camilla Actualizada",
                Descripcion = "Nueva descripción",
                CantidadTotal = 5,
                Tipo = "CAMILLA"
            };

            _mockUpdateRecursoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(recursoId, updateDto))
                .ReturnsAsync(updatedRecurso);

            // Act
            var result = await _controller.UpdateRecurso(recursoId, updateDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var recurso = okResult.Value.Should().BeOfType<RecursoTerapiaDto>().Subject;
            recurso.NombreRecurso.Should().Be("Camilla Actualizada");
        }

        [Fact]
        public async Task UpdateRecurso_ReturnsNotFound_WhenResourceNotFound()
        {
            // Arrange
            int recursoId = 999;
            var updateDto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Test",
                Tipo = "CONSUMIBLE"
            };

            _mockUpdateRecursoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(recursoId, updateDto))
                .ThrowsAsync(new Exception($"Recurso with id {recursoId} not found"));

            // Act
            var result = await _controller.UpdateRecurso(recursoId, updateDto);

            // Assert
            var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
            notFoundResult.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateRecurso_CallsUseCase_WithCorrectParameters()
        {
            // Arrange
            int recursoId = 1;
            var updateDto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Updated Resource",
                Descripcion = "Updated description",
                Tipo = "EQUIPO",
                CantidadTotal = 10
            };

            _mockUpdateRecursoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(recursoId, updateDto))
                .ReturnsAsync(new RecursoTerapiaDto { Id = recursoId });

            // Act
            await _controller.UpdateRecurso(recursoId, updateDto);

            // Assert
            _mockUpdateRecursoTerapiaUseCase.Verify(
                x => x.ExecuteAsync(recursoId, updateDto),
                Times.Once
            );
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_ReturnsOkResult_WithRecursoDto_WhenRecursoExists()
        {
            // Arrange
            int recursoId = 1;
            var domainRecurso = new FisioTrackWeb.Domain.Entities.RecursoTerapia { Id = recursoId, Nombre = "Camilla" };
            var recursoDto = new RecursoTerapiaDto { Id = recursoId, NombreRecurso = "Camilla" };

            _mockRecursoRepository
                .Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(domainRecurso);

            _mockMapper
                .Setup(x => x.Map<RecursoTerapiaDto>(domainRecurso))
                .Returns(recursoDto);

            // Act
            var result = await _controller.GetById(recursoId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecurso = okResult.Value.Should().BeOfType<RecursoTerapiaDto>().Subject;
            returnedRecurso.Should().BeEquivalentTo(recursoDto);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenRecursoDoesNotExist()
        {
            // Arrange
            int recursoId = 999;

            _mockRecursoRepository
                .Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.RecursoTerapia)null);

            // Act
            var result = await _controller.GetById(recursoId);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenRecursoExists()
        {
            // Arrange
            int recursoId = 1;
            var domainRecurso = new FisioTrackWeb.Domain.Entities.RecursoTerapia { Id = recursoId };

            _mockRecursoRepository
                .Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(domainRecurso);

            _mockRecursoRepository
                .Setup(x => x.DeleteAsync(domainRecurso))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(recursoId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockRecursoRepository.Verify(x => x.DeleteAsync(domainRecurso), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenRecursoDoesNotExist()
        {
            // Arrange
            int recursoId = 999;

            _mockRecursoRepository
                .Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.RecursoTerapia)null);

            // Act
            var result = await _controller.Delete(recursoId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockRecursoRepository.Verify(x => x.DeleteAsync(It.IsAny<FisioTrackWeb.Domain.Entities.RecursoTerapia>()), Times.Never);
        }

        #endregion

        #region GetDisponibles Tests

        [Fact]
        public async Task GetDisponibles_ReturnsOkResult_WithAvailableRecursos()
        {
            // Arrange
            var domainRecursos = new List<FisioTrackWeb.Domain.Entities.RecursoTerapia>
            {
                new FisioTrackWeb.Domain.Entities.RecursoTerapia { Id = 1, Nombre = "Camilla", CantidadDisponible = 3 },
                new FisioTrackWeb.Domain.Entities.RecursoTerapia { Id = 2, Nombre = "Bolas", CantidadDisponible = 45 }
            };

            var recursosDto = new List<RecursoTerapiaDto>
            {
                new RecursoTerapiaDto { Id = 1, NombreRecurso = "Camilla", CantidadDisponible = 3 },
                new RecursoTerapiaDto { Id = 2, NombreRecurso = "Bolas", CantidadDisponible = 45 }
            };

            _mockRecursoRepository
                .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<FisioTrackWeb.Domain.Entities.RecursoTerapia, bool>>>()))
                .ReturnsAsync(domainRecursos);

            _mockMapper
                .Setup(x => x.Map<IEnumerable<RecursoTerapiaDto>>(domainRecursos))
                .Returns(recursosDto);

            // Act
            var result = await _controller.GetDisponibles();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecursos = okResult.Value.Should().BeAssignableTo<IEnumerable<RecursoTerapiaDto>>().Subject;
            returnedRecursos.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetDisponibles_ReturnsEmptyList_WhenNoAvailableRecursos()
        {
            // Arrange
            var domainRecursos = new List<FisioTrackWeb.Domain.Entities.RecursoTerapia>();

            _mockRecursoRepository
                .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<FisioTrackWeb.Domain.Entities.RecursoTerapia, bool>>>()))
                .ReturnsAsync(domainRecursos);

            _mockMapper
                .Setup(x => x.Map<IEnumerable<RecursoTerapiaDto>>(domainRecursos))
                .Returns(new List<RecursoTerapiaDto>());

            // Act
            var result = await _controller.GetDisponibles();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecursos = okResult.Value.Should().BeAssignableTo<IEnumerable<RecursoTerapiaDto>>().Subject;
            returnedRecursos.Should().BeEmpty();
        }

        #endregion
    }
}
