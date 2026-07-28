using FisioTrackWeb.Application.DTOs.Diagnostico;
using FisioTrackWeb.Application.UseCases.Diagnostico;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    /// <summary>
    /// Tests para DiagnosticoController
    /// </summary>
    public class DiagnosticoControllerTests
    {
        private readonly Mock<ICreateDiagnosticoUseCase> _mockCreateDiagnosticoUseCase;
        private readonly Mock<IConfirmarDiagnosticoUseCase> _mockConfirmarDiagnosticoUseCase;
        private readonly Mock<IGetDiagnosticosByPacienteUseCase> _mockGetDiagnosticosByPacienteUseCase;
        private readonly Mock<IGetUltimoDiagnosticoUseCase> _mockGetUltimoDiagnosticoUseCase;
        private readonly Mock<IDiagnosticoRepository> _mockDiagnosticoRepository;
        private readonly FisioTrackWeb.Api.Controllers.DiagnosticoController _controller;

        public DiagnosticoControllerTests()
        {
            _mockCreateDiagnosticoUseCase = new Mock<ICreateDiagnosticoUseCase>();
            _mockConfirmarDiagnosticoUseCase = new Mock<IConfirmarDiagnosticoUseCase>();
            _mockGetDiagnosticosByPacienteUseCase = new Mock<IGetDiagnosticosByPacienteUseCase>();
            _mockGetUltimoDiagnosticoUseCase = new Mock<IGetUltimoDiagnosticoUseCase>();
            _mockDiagnosticoRepository = new Mock<IDiagnosticoRepository>();

            _controller = new FisioTrackWeb.Api.Controllers.DiagnosticoController(
                _mockCreateDiagnosticoUseCase.Object,
                _mockConfirmarDiagnosticoUseCase.Object,
                _mockGetDiagnosticosByPacienteUseCase.Object,
                _mockGetUltimoDiagnosticoUseCase.Object,
                _mockDiagnosticoRepository.Object
            );
        }

        [Fact]
        public async Task GetDiagnosticosByPaciente_WithValidPatientId_ReturnsOkWithDiagnosticos()
        {
            // ARRANGE
            var pacienteId = 1;
            var diagnosticos = new List<DiagnosticoDto>
            {
                new DiagnosticoDto
                {
                    Id = 1,
                    PacienteId = pacienteId,
                    PacienteNombre = "Juan Pérez",
                    Tipo = TipoDiagnostico.Presuntivo,
                    DescripcionPresuntiva = "Dolor lumbar",
                    CodigoCIE10 = "M54.5"
                }
            };

            _mockGetDiagnosticosByPacienteUseCase
                .Setup(u => u.ExecuteAsync(pacienteId))
                .ReturnsAsync(diagnosticos);

            // ACT
            var result = await _controller.GetDiagnosticosByPaciente(pacienteId);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedDiagnosticos = Assert.IsAssignableFrom<IEnumerable<DiagnosticoDto>>(okResult.Value);
            Assert.Single(returnedDiagnosticos);
            Assert.Equal("Dolor lumbar", returnedDiagnosticos.First().DescripcionPresuntiva);

            _mockGetDiagnosticosByPacienteUseCase.Verify(u => u.ExecuteAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetUltimoDiagnostico_WithValidPatientId_ReturnsOkWithDiagnostico()
        {
            // ARRANGE
            var pacienteId = 1;
            var diagnostico = new DiagnosticoDto
            {
                Id = 1,
                PacienteId = pacienteId,
                PacienteNombre = "Juan Pérez",
                Tipo = TipoDiagnostico.Confirmado,
                DescripcionPresuntiva = "Dolor lumbar",
                DescripcionConfirmada = "Lumbalgia crónica",
                CodigoCIE10 = "M54.5"
            };

            _mockGetUltimoDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(pacienteId))
                .ReturnsAsync(diagnostico);

            // ACT
            var result = await _controller.GetUltimoDiagnostico(pacienteId);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedDiagnostico = Assert.IsType<DiagnosticoDto>(okResult.Value);
            Assert.Equal(pacienteId, returnedDiagnostico.PacienteId);
            Assert.Equal("Lumbalgia crónica", returnedDiagnostico.DescripcionConfirmada);

            _mockGetUltimoDiagnosticoUseCase.Verify(u => u.ExecuteAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetUltimoDiagnostico_WithNoDiagnostico_ReturnsNotFound()
        {
            // ARRANGE
            var pacienteId = 999;

            _mockGetUltimoDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(pacienteId))
                .ReturnsAsync((DiagnosticoDto)null);

            // ACT
            var result = await _controller.GetUltimoDiagnostico(pacienteId);

            // ASSERT
            Assert.IsType<NotFoundObjectResult>(result.Result);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Equal(404, notFoundResult.StatusCode);

            _mockGetUltimoDiagnosticoUseCase.Verify(u => u.ExecuteAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task CreateDiagnostico_WithValidDto_ReturnsCreatedAtAction()
        {
            // ARRANGE
            var createDto = new CreateDiagnosticoDto
            {
                PacienteId = 1,
                CitaId = 1,
                DescripcionPresuntiva = "Dolor lumbar",
                CodigoCIE10 = "M54.5"
            };

            var createdDiagnostico = new DiagnosticoDto
            {
                Id = 1,
                PacienteId = createDto.PacienteId,
                PacienteNombre = "Juan Pérez",
                CitaId = createDto.CitaId,
                Tipo = TipoDiagnostico.Presuntivo,
                DescripcionPresuntiva = createDto.DescripcionPresuntiva,
                CodigoCIE10 = createDto.CodigoCIE10,
                FechaRegistro = DateTime.UtcNow
            };

            _mockCreateDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(createDto))
                .ReturnsAsync(createdDiagnostico);

            // ACT
            var result = await _controller.CreateDiagnostico(createDto);

            // ASSERT
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(_controller.GetUltimoDiagnostico), createdResult.ActionName);
            Assert.Equal(createdDiagnostico.PacienteId, ((DiagnosticoDto)createdResult.Value).PacienteId);

            _mockCreateDiagnosticoUseCase.Verify(u => u.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task CreateDiagnostico_WithException_ReturnsBadRequest()
        {
            // ARRANGE
            var createDto = new CreateDiagnosticoDto
            {
                PacienteId = 1,
                CitaId = 1,
                DescripcionPresuntiva = "Dolor lumbar"
            };

            _mockCreateDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(createDto))
                .ThrowsAsync(new Exception("Paciente no encontrado"));

            // ACT
            var result = await _controller.CreateDiagnostico(createDto);

            // ASSERT
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(400, badRequestResult.StatusCode);

            _mockCreateDiagnosticoUseCase.Verify(u => u.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task ConfirmarDiagnostico_WithValidDto_ReturnsOk()
        {
            // ARRANGE
            var confirmarDto = new ConfirmarDiagnosticoDto
            {
                DiagnosticoId = 1,
                DescripcionConfirmada = "Lumbalgia crónica",
                CodigoCIE10 = "M54.5",
                Evidencia = "Resonancia magnética"
            };

            var confirmedDiagnostico = new DiagnosticoDto
            {
                Id = confirmarDto.DiagnosticoId,
                PacienteId = 1,
                PacienteNombre = "Juan Pérez",
                Tipo = TipoDiagnostico.Confirmado,
                DescripcionConfirmada = confirmarDto.DescripcionConfirmada,
                CodigoCIE10 = confirmarDto.CodigoCIE10,
                Evidencia = confirmarDto.Evidencia,
                FechaConfirmacion = DateTime.UtcNow
            };

            _mockConfirmarDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(confirmarDto))
                .ReturnsAsync(confirmedDiagnostico);

            // ACT
            var result = await _controller.ConfirmarDiagnostico(confirmarDto);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            
            var returnedDiagnostico = Assert.IsType<DiagnosticoDto>(okResult.Value);
            Assert.Equal(TipoDiagnostico.Confirmado, returnedDiagnostico.Tipo);
            Assert.Equal("Lumbalgia crónica", returnedDiagnostico.DescripcionConfirmada);

            _mockConfirmarDiagnosticoUseCase.Verify(u => u.ExecuteAsync(confirmarDto), Times.Once);
        }

        [Fact]
        public async Task ConfirmarDiagnostico_WithException_ReturnsBadRequest()
        {
            // ARRANGE
            var confirmarDto = new ConfirmarDiagnosticoDto
            {
                DiagnosticoId = 999,
                DescripcionConfirmada = "Lumbalgia crónica"
            };

            _mockConfirmarDiagnosticoUseCase
                .Setup(u => u.ExecuteAsync(confirmarDto))
                .ThrowsAsync(new Exception("Diagnóstico no encontrado"));

            // ACT
            var result = await _controller.ConfirmarDiagnostico(confirmarDto);

            // ASSERT
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(400, badRequestResult.StatusCode);

            _mockConfirmarDiagnosticoUseCase.Verify(u => u.ExecuteAsync(confirmarDto), Times.Once);
        }

        [Fact]
        public async Task GetById_WithExistingId_ReturnsOkWithDiagnosticoDto()
        {
            // ARRANGE
            var id = 1;
            var entity = new Diagnostico
            {
                Id = id,
                PacienteId = 1,
                Tipo = TipoDiagnostico.Presuntivo,
                DescripcionPresuntiva = "Dolor lumbar",
                CodigoCIE10 = "M54.5",
                EstaActivo = true,
                FechaRegistro = DateTime.UtcNow
            };

            _mockDiagnosticoRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(entity);

            // ACT
            var result = await _controller.GetById(id);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var dto = Assert.IsType<DiagnosticoDto>(okResult.Value);
            Assert.Equal(entity.Id, dto.Id);
            Assert.Equal(entity.PacienteId, dto.PacienteId);
            Assert.Equal(entity.DescripcionPresuntiva, dto.DescripcionPresuntiva);

            _mockDiagnosticoRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetById_WithNonExistingId_ReturnsNotFound()
        {
            // ARRANGE
            var id = 999;

            _mockDiagnosticoRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Diagnostico)null);

            // ACT
            var result = await _controller.GetById(id);

            // ASSERT
            Assert.IsType<NotFoundResult>(result.Result);

            _mockDiagnosticoRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task Update_WithMismatchedId_ReturnsBadRequest()
        {
            // ARRANGE
            var id = 1;
            var dto = new DiagnosticoDto { Id = 2 };

            // ACT
            var result = await _controller.Update(id, dto);

            // ASSERT
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_WithNonExistingId_ReturnsNotFound()
        {
            // ARRANGE
            var id = 999;
            var dto = new DiagnosticoDto { Id = 999 };

            _mockDiagnosticoRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Diagnostico)null);

            // ACT
            var result = await _controller.Update(id, dto);

            // ASSERT
            Assert.IsType<NotFoundResult>(result);

            _mockDiagnosticoRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task Update_WithValidData_ReturnsNoContent()
        {
            // ARRANGE
            var id = 1;
            var dto = new DiagnosticoDto
            {
                Id = 1,
                DescripcionPresuntiva = "Dolor lumbar actualizado",
                DescripcionConfirmada = "Lumbalgia crónica",
                CodigoCIE10 = "M54.5",
                Observaciones = "Paciente en tratamiento"
            };

            var existing = new Diagnostico
            {
                Id = 1,
                PacienteId = 1,
                Tipo = TipoDiagnostico.Presuntivo,
                DescripcionPresuntiva = "Dolor lumbar",
                FechaRegistro = DateTime.UtcNow
            };

            _mockDiagnosticoRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(existing);

            _mockDiagnosticoRepository
                .Setup(r => r.UpdateAsync(It.IsAny<Diagnostico>()))
                .Returns(Task.CompletedTask);

            // ACT
            var result = await _controller.Update(id, dto);

            // ASSERT
            Assert.IsType<NoContentResult>(result);

            _mockDiagnosticoRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockDiagnosticoRepository.Verify(r => r.UpdateAsync(It.Is<Diagnostico>(e =>
                e.Id == id &&
                e.DescripcionPresuntiva == dto.DescripcionPresuntiva &&
                e.DescripcionConfirmada == dto.DescripcionConfirmada &&
                e.CodigoCIE10 == dto.CodigoCIE10 &&
                e.Observaciones == dto.Observaciones
            )), Times.Once);
        }
    }
}
