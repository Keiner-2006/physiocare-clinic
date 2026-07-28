using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.ListaEsperaDiagnostico;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    /// <summary>
    /// Tests para ListaEsperaDiagnosticoController
    /// </summary>
    public class ListaEsperaDiagnosticoControllerTests
    {
        private readonly Mock<IGetAllListaEsperaDiagnosticoUseCase> _mockGetAllUseCase;
        private readonly Mock<IGetListaEsperaByIdUseCase> _mockGetByIdUseCase;
        private readonly Mock<IGetListaEsperaByEstadoUseCase> _mockGetByEstadoUseCase;
        private readonly Mock<ICreateListaEsperaDiagnosticoUseCase> _mockCreateUseCase;
        private readonly Mock<IAsignarFisioterapeutaListaEsperaUseCase> _mockAsignarUseCase;
        private readonly Mock<IDeleteListaEsperaDiagnosticoUseCase> _mockDeleteUseCase;
        private readonly FisioTrackWeb.Api.Controllers.ListaEsperaDiagnosticoController _controller;

        public ListaEsperaDiagnosticoControllerTests()
        {
            _mockGetAllUseCase = new Mock<IGetAllListaEsperaDiagnosticoUseCase>();
            _mockGetByIdUseCase = new Mock<IGetListaEsperaByIdUseCase>();
            _mockGetByEstadoUseCase = new Mock<IGetListaEsperaByEstadoUseCase>();
            _mockCreateUseCase = new Mock<ICreateListaEsperaDiagnosticoUseCase>();
            _mockAsignarUseCase = new Mock<IAsignarFisioterapeutaListaEsperaUseCase>();
            _mockDeleteUseCase = new Mock<IDeleteListaEsperaDiagnosticoUseCase>();

            _controller = new FisioTrackWeb.Api.Controllers.ListaEsperaDiagnosticoController(
                _mockGetAllUseCase.Object,
                _mockGetByIdUseCase.Object,
                _mockGetByEstadoUseCase.Object,
                _mockCreateUseCase.Object,
                _mockAsignarUseCase.Object,
                _mockDeleteUseCase.Object
            );
        }

        [Fact]
        public async Task GetListaEspera_ReturnsOkWithLista()
        {
            // ARRANGE
            var lista = new List<ListaEsperaDiagnosticoDto>
            {
                new ListaEsperaDiagnosticoDto
                {
                    Id = 1,
                    PacienteId = 1,
                    Paciente = new PacienteDto { Id = 1, Primer_Nombre = "Juan" },
                    Estado = "Pendiente",
                    FechaRegistro = DateTime.UtcNow
                }
            };

            _mockGetAllUseCase
                .Setup(u => u.ExecuteAsync())
                .ReturnsAsync(lista);

            // ACT
            var result = await _controller.GetListaEspera();

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedLista = Assert.IsAssignableFrom<IEnumerable<ListaEsperaDiagnosticoDto>>(okResult.Value);
            Assert.Single(returnedLista);

            _mockGetAllUseCase.Verify(u => u.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetListaEsperaById_WithValidId_ReturnsOk()
        {
            // ARRANGE
            var id = 1L;
            var item = new ListaEsperaDiagnosticoDto
            {
                Id = id,
                PacienteId = 1,
                Paciente = new PacienteDto { Id = 1, Primer_Nombre = "Juan" },
                Estado = "Pendiente"
            };

            _mockGetByIdUseCase
                .Setup(u => u.ExecuteAsync(id))
                .ReturnsAsync(item);

            // ACT
            var result = await _controller.GetListaEsperaById(id);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedItem = Assert.IsType<ListaEsperaDiagnosticoDto>(okResult.Value);
            Assert.Equal(id, returnedItem.Id);

            _mockGetByIdUseCase.Verify(u => u.ExecuteAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetListaEsperaById_WithInvalidId_ReturnsNotFound()
        {
            // ARRANGE
            var id = 999L;

            _mockGetByIdUseCase
                .Setup(u => u.ExecuteAsync(id))
                .ReturnsAsync((ListaEsperaDiagnosticoDto)null);

            // ACT
            var result = await _controller.GetListaEsperaById(id);

            // ASSERT
            Assert.IsType<NotFoundResult>(result.Result);

            _mockGetByIdUseCase.Verify(u => u.ExecuteAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetListaEsperaByEstado_WithValidEstado_ReturnsOk()
        {
            // ARRANGE
            var estado = "Pendiente";
            var lista = new List<ListaEsperaDiagnosticoDto>
            {
                new ListaEsperaDiagnosticoDto
                {
                    Id = 1,
                    PacienteId = 1,
                    Estado = estado
                }
            };

            _mockGetByEstadoUseCase
                .Setup(u => u.ExecuteAsync(estado))
                .ReturnsAsync(lista);

            // ACT
            var result = await _controller.GetListaEsperaByEstado(estado);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            _mockGetByEstadoUseCase.Verify(u => u.ExecuteAsync(estado), Times.Once);
        }

        [Fact]
        public async Task PostListaEspera_WithValidDto_ReturnsCreatedAtAction()
        {
            // ARRANGE
            var createDto = new CreateListaEsperaDiagnosticoDto
            {
                PacienteId = 1,
                Notas = "Dolor lumbar"
            };

            var created = new ListaEsperaDiagnosticoDto
            {
                Id = 1,
                PacienteId = createDto.PacienteId,
                Estado = "Pendiente",
                FechaRegistro = DateTime.UtcNow
            };

            _mockCreateUseCase
                .Setup(u => u.ExecuteAsync(createDto))
                .ReturnsAsync(created);

            // ACT
            var result = await _controller.PostListaEspera(createDto);

            // ASSERT
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(_controller.GetListaEsperaById), createdResult.ActionName);
            Assert.Equal(created.Id, ((ListaEsperaDiagnosticoDto)createdResult.Value).Id);

            _mockCreateUseCase.Verify(u => u.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task AsignarFisioterapeuta_WithValidData_ReturnsOk()
        {
            // ARRANGE
            var id = 1L;
            var dto = new AsignarFisioterapeutaDto { FisioterapeutaId = 1 };
            var updated = new ListaEsperaDiagnosticoDto
            {
                Id = (int)id,
                PacienteId = 1,
                FisioterapeutaAsignadoId = dto.FisioterapeutaId,
                Estado = "Asignado"
            };

            _mockAsignarUseCase
                .Setup(u => u.ExecuteAsync(id, dto))
                .ReturnsAsync(updated);

            // ACT
            var result = await _controller.AsignarFisioterapeuta(id, dto);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            _mockAsignarUseCase.Verify(u => u.ExecuteAsync(id, dto), Times.Once);
        }

        [Fact]
        public async Task AsignarFisioterapeuta_WithInvalidId_ReturnsNotFound()
        {
            // ARRANGE
            var id = 999L;
            var dto = new AsignarFisioterapeutaDto { FisioterapeutaId = 1 };

            _mockAsignarUseCase
                .Setup(u => u.ExecuteAsync(id, dto))
                .ReturnsAsync((ListaEsperaDiagnosticoDto)null);

            // ACT
            var result = await _controller.AsignarFisioterapeuta(id, dto);

            // ASSERT
            Assert.IsType<NotFoundResult>(result.Result);

            _mockAsignarUseCase.Verify(u => u.ExecuteAsync(id, dto), Times.Once);
        }

        [Fact]
        public async Task DeleteListaEspera_WithValidId_ReturnsNoContent()
        {
            // ARRANGE
            var id = 1L;

            _mockDeleteUseCase
                .Setup(u => u.ExecuteAsync(id))
                .ReturnsAsync(true);

            // ACT
            var result = await _controller.DeleteListaEspera(id);

            // ASSERT
            Assert.IsType<NoContentResult>(result);

            _mockDeleteUseCase.Verify(u => u.ExecuteAsync(id), Times.Once);
        }

        [Fact]
        public async Task DeleteListaEspera_WithInvalidId_ReturnsNotFound()
        {
            // ARRANGE
            var id = 999L;

            _mockDeleteUseCase
                .Setup(u => u.ExecuteAsync(id))
                .ReturnsAsync(false);

            // ACT
            var result = await _controller.DeleteListaEspera(id);

            // ASSERT
            Assert.IsType<NotFoundResult>(result);

            _mockDeleteUseCase.Verify(u => u.ExecuteAsync(id), Times.Once);
        }
    }
}
