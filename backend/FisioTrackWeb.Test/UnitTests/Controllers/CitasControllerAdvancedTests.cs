using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    /// <summary>
    /// Tests avanzados para CitasController
    /// Demuestra cómo testear un controlador con múltiples endpoints
    /// </summary>
    public class CitasControllerAdvancedTests
    {
        private readonly Mock<IGetAllCitasUseCase> _mockGetAllCitasUseCase;
        private readonly Mock<IGetCitaByIdUseCase> _mockGetCitaByIdUseCase;
        private readonly Mock<ICreateCitaUseCase> _mockCreateCitaUseCase;
        private readonly Mock<IUpdateCitaStatusUseCase> _mockUpdateCitaStatusUseCase;
        private readonly Mock<IUpdateDiagnosticoUseCase> _mockUpdateDiagnosticoUseCase;
        private readonly Mock<FisioTrackWeb.Infrastructure.Services.ICitaRecursosService> _mockCitaRecursosService;
        private readonly Mock<ICitaRepository> _mockCitaRepository;
        private readonly FisioTrackWeb.Api.Controllers.CitasController _controller;

        public CitasControllerAdvancedTests()
        {
            _mockGetAllCitasUseCase = new Mock<IGetAllCitasUseCase>();
            _mockGetCitaByIdUseCase = new Mock<IGetCitaByIdUseCase>();
            _mockCreateCitaUseCase = new Mock<ICreateCitaUseCase>();
            _mockUpdateCitaStatusUseCase = new Mock<IUpdateCitaStatusUseCase>();
            _mockUpdateDiagnosticoUseCase = new Mock<IUpdateDiagnosticoUseCase>();
            _mockCitaRecursosService = new Mock<FisioTrackWeb.Infrastructure.Services.ICitaRecursosService>();
            _mockCitaRepository = new Mock<ICitaRepository>();

            _controller = new FisioTrackWeb.Api.Controllers.CitasController(
                _mockGetAllCitasUseCase.Object,
                _mockCreateCitaUseCase.Object,
                _mockGetCitaByIdUseCase.Object,
                _mockUpdateCitaStatusUseCase.Object,
                _mockUpdateDiagnosticoUseCase.Object,
                _mockCitaRecursosService.Object,
                _mockCitaRepository.Object
            );
        }

        [Fact]
        public async Task GetCitas_WithValidData_ReturnsOkWithCitas()
        {
            // ARRANGE
            var citas = CitaFixture.CreateMultipleCitasDto(3);

            _mockGetAllCitasUseCase
                .Setup(u => u.ExecuteAsync())
                .ReturnsAsync(citas);

            // ACT
            var result = await _controller.GetCitas();

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedCitas = Assert.IsAssignableFrom<IEnumerable<CitaDto>>(okResult.Value);
            Assert.Equal(3, returnedCitas.Count());

            _mockGetAllCitasUseCase.Verify(u => u.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetCita_WithValidId_ReturnsOkWithCita()
        {
            // ARRANGE
            var citaId = 1;
            var cita = CitaFixture.CreateValidCitaDto(citaId);

            _mockGetCitaByIdUseCase
                .Setup(u => u.ExecuteAsync(citaId))
                .ReturnsAsync(cita);

            // ACT
            var result = await _controller.GetCita(citaId);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedCita = Assert.IsType<CitaDto>(okResult.Value);
            Assert.Equal(citaId, returnedCita.Id);

            _mockGetCitaByIdUseCase.Verify(u => u.ExecuteAsync(citaId), Times.Once);
        }

        [Fact]
        public async Task GetCita_WithInvalidId_ReturnsNotFound()
        {
            // ARRANGE
            var citaId = 999;

            _mockGetCitaByIdUseCase
                .Setup(u => u.ExecuteAsync(citaId))
                .ReturnsAsync((CitaDto)null);

            // ACT
            var result = await _controller.GetCita(citaId);

            // ASSERT
            Assert.IsType<NotFoundResult>(result.Result);

            _mockGetCitaByIdUseCase.Verify(u => u.ExecuteAsync(citaId), Times.Once);
        }

        [Fact]
        public async Task PostCita_WithValidDto_ReturnsCreatedAtAction()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 1,
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            var createdCita = CitaFixture.CreateValidCitaDto();

            _mockCreateCitaUseCase
                .Setup(u => u.ExecuteAsync(createDto))
                .ReturnsAsync(createdCita);

            // ACT
            var result = await _controller.PostCita(createDto);

            // ASSERT
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(_controller.GetCita), createdResult.ActionName);
            Assert.Equal(createdCita.Id, ((CitaDto)createdResult.Value).Id);

            _mockCreateCitaUseCase.Verify(u => u.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task PostCita_WithInvalidData_ReturnsBadRequest()
        {
            // ARRANGE
            var createDto = new CreateCitaDto
            {
                PacienteId = 0, // Inválido
                FisioterapeutaId = 1,
                TipoCitaId = 1,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1
            };

            _mockCreateCitaUseCase
                .Setup(u => u.ExecuteAsync(createDto))
                .ThrowsAsync(new InvalidOperationException("El paciente no existe."));

            // ACT
            var result = await _controller.PostCita(createDto);

            // ASSERT
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateStatus_WithValidData_ReturnsOk()
        {
            // ARRANGE
            var citaId = 1;
            var updateDto = new UpdateCitaStatusDto
            {
                EstadoCitaId = 2,
                MotivoCancelacion = null
            };

            var updatedCita = CitaFixture.CreateValidCitaDto(citaId);
            updatedCita.EstadoCitaId = 2;

            _mockUpdateCitaStatusUseCase
                .Setup(u => u.ExecuteAsync(citaId, updateDto))
                .ReturnsAsync(updatedCita);

            // ACT
            var result = await _controller.UpdateStatus(citaId, updateDto);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            _mockUpdateCitaStatusUseCase.Verify(u => u.ExecuteAsync(citaId, updateDto), Times.Once);
        }

        [Fact]
        public async Task UpdateStatus_WithNonExistentId_ReturnsNotFound()
        {
            // ARRANGE
            var citaId = 999;
            var updateDto = new UpdateCitaStatusDto
            {
                EstadoCitaId = 2,
                MotivoCancelacion = null
            };

            _mockUpdateCitaStatusUseCase
                .Setup(u => u.ExecuteAsync(citaId, updateDto))
                .ReturnsAsync((CitaDto)null);

            // ACT
            var result = await _controller.UpdateStatus(citaId, updateDto);

            // ASSERT
            Assert.IsType<NotFoundResult>(result.Result);

            _mockUpdateCitaStatusUseCase.Verify(u => u.ExecuteAsync(citaId, updateDto), Times.Once);
        }

        #region UpdateDiagnostico

        [Fact]
        public async Task UpdateDiagnostico_WithValidData_ReturnsOk()
        {
            // ARRANGE
            var citaId = 1;
            var dto = new UpdateDiagnosticoDto
            {
                EstadoDiagnostico = "Diagnosticado",
                FechaHoraDiagnostico = DateTime.Now
            };
            var updatedCita = CitaFixture.CreateValidCitaDto(citaId);
            updatedCita.EstadoDiagnostico = "Diagnosticado";

            _mockUpdateDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(citaId, dto))
                .ReturnsAsync(updatedCita);

            // ACT
            var result = await _controller.UpdateDiagnostico(citaId, dto);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockUpdateDiagnosticoUseCase.Verify(u => u.ExecuteAsync(citaId, dto), Times.Once);
        }

        [Fact]
        public async Task UpdateDiagnostico_WithNonExistentId_ReturnsNotFound()
        {
            // ARRANGE
            var citaId = 999;
            var dto = new UpdateDiagnosticoDto { EstadoDiagnostico = "Diagnosticado" };

            _mockUpdateDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(citaId, dto))
                .ReturnsAsync((CitaDto)null);

            // ACT
            var result = await _controller.UpdateDiagnostico(citaId, dto);

            // ASSERT
            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion

        #region RecursosPlanificados CRUD

        [Fact]
        public async Task GetRecursosPlanificados_ReturnsOk()
        {
            // ARRANGE
            var recursos = new List<RecursoPlanificadoDto>
            {
                new RecursoPlanificadoDto { Id = 1, RecursoTerapiaId = 1, CantidadPlanificada = 2, Usado = false }
            };

            _mockCitaRecursosService
                .Setup(s => s.GetRecursosByCitaAsync(1))
                .ReturnsAsync(recursos);

            // ACT
            var result = await _controller.GetRecursosPlanificados(1);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockCitaRecursosService.Verify(s => s.GetRecursosByCitaAsync(1), Times.Once);
        }

        [Fact]
        public async Task GetRecursosPlanificados_WhenException_ReturnsNotFound()
        {
            _mockCitaRecursosService
                .Setup(s => s.GetRecursosByCitaAsync(1))
                .ThrowsAsync(new Exception("Cita no encontrada"));

            var result = await _controller.GetRecursosPlanificados(1);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task AddRecursoPlanificado_ReturnsOk()
        {
            var dto = new CreateRecursoPlanificadoDto { RecursoTerapiaId = 1, CantidadPlanificada = 2 };
            var recursoDto = new RecursoPlanificadoDto { Id = 1, RecursoTerapiaId = 1, CantidadPlanificada = 2 };

            _mockCitaRecursosService
                .Setup(s => s.AddRecursoToCitaAsync(1, dto))
                .ReturnsAsync(recursoDto);

            var result = await _controller.AddRecursoPlanificado(1, dto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockCitaRecursosService.Verify(s => s.AddRecursoToCitaAsync(1, dto), Times.Once);
        }

        [Fact]
        public async Task AddRecursoPlanificado_WhenException_ReturnsBadRequest()
        {
            var dto = new CreateRecursoPlanificadoDto { RecursoTerapiaId = 999, CantidadPlanificada = 2 };

            _mockCitaRecursosService
                .Setup(s => s.AddRecursoToCitaAsync(1, dto))
                .ThrowsAsync(new Exception("Recurso no encontrado"));

            var result = await _controller.AddRecursoPlanificado(1, dto);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateRecursoPlanificado_ReturnsOk()
        {
            var dto = new UpdateRecursoPlanificadoDto { CantidadPlanificada = 3, Usado = true };
            var recursoDto = new RecursoPlanificadoDto { Id = 1, CantidadPlanificada = 3, Usado = true };

            _mockCitaRecursosService
                .Setup(s => s.UpdateRecursoPlanificadoAsync(1, dto))
                .ReturnsAsync(recursoDto);

            var result = await _controller.UpdateRecursoPlanificado(1, 1, dto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockCitaRecursosService.Verify(s => s.UpdateRecursoPlanificadoAsync(1, dto), Times.Once);
        }

        [Fact]
        public async Task UpdateRecursoPlanificado_WhenException_ReturnsNotFound()
        {
            var dto = new UpdateRecursoPlanificadoDto { CantidadPlanificada = 3, Usado = true };

            _mockCitaRecursosService
                .Setup(s => s.UpdateRecursoPlanificadoAsync(1, dto))
                .ThrowsAsync(new Exception("Recurso no encontrado"));

            var result = await _controller.UpdateRecursoPlanificado(1, 1, dto);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task DeleteRecursoPlanificado_ReturnsNoContent()
        {
            _mockCitaRecursosService
                .Setup(s => s.DeleteRecursoPlanificadoAsync(1))
                .Returns(Task.CompletedTask);

            var result = await _controller.DeleteRecursoPlanificado(1, 1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteRecursoPlanificado_WhenException_ReturnsNotFound()
        {
            _mockCitaRecursosService
                .Setup(s => s.DeleteRecursoPlanificadoAsync(1))
                .ThrowsAsync(new Exception("Recurso no encontrado"));

            var result = await _controller.DeleteRecursoPlanificado(1, 1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            var cita = new FisioTrackWeb.Domain.Entities.Cita { Id = 1 };

            _mockCitaRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(cita);

            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
            _mockCitaRepository.Verify(r => r.DeleteAsync(cita), Times.Once);
        }

        [Fact]
        public async Task Delete_WithInvalidId_ReturnsNotFound()
        {
            _mockCitaRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((FisioTrackWeb.Domain.Entities.Cita)null);

            var result = await _controller.Delete(999);

            Assert.IsType<NotFoundResult>(result);
            _mockCitaRepository.Verify(r => r.DeleteAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Cita>()), Times.Never);
        }

        #endregion
    }
}
