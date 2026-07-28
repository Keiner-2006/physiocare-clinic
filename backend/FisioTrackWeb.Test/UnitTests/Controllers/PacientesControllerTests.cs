using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class PacientesControllerTests
    {
        private readonly Mock<IGetAllPacientesUseCase> _mockGetAllPacientesUseCase;
        private readonly Mock<IGetPacienteByIdUseCase> _mockGetPacienteByIdUseCase;
        private readonly Mock<ICreatePacienteUseCase> _mockCreatePacienteUseCase;
        private readonly Mock<IUpdatePacienteUseCase> _mockUpdatePacienteUseCase;
        private readonly Mock<IGetCitasByPacienteUseCase> _mockGetCitasByPacienteUseCase;
        private readonly Mock<IPlanTratamientoRepository> _mockPlanRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetPlanesByPacienteUseCase _getPlanesByPacienteUseCase;
        private readonly Mock<IGetDocumentosByPacienteUseCase> _mockGetDocumentosByPacienteUseCase;
        private readonly Mock<IPacienteRepository> _mockPacienteRepository;
        private readonly Mock<IMarcarPacienteDiagnosticadoUseCase> _mockMarcarDiagnosticadoUseCase;
        private readonly FisioTrackWeb.Api.Controllers.PacientesController _controller;

        public PacientesControllerTests()
        {
            _mockGetAllPacientesUseCase = new Mock<IGetAllPacientesUseCase>();
            _mockGetPacienteByIdUseCase = new Mock<IGetPacienteByIdUseCase>();
            _mockCreatePacienteUseCase = new Mock<ICreatePacienteUseCase>();
            _mockUpdatePacienteUseCase = new Mock<IUpdatePacienteUseCase>();
            _mockGetCitasByPacienteUseCase = new Mock<IGetCitasByPacienteUseCase>();
            _mockPlanRepo = new Mock<IPlanTratamientoRepository>();
            _mockMapper = new Mock<IMapper>();
            _getPlanesByPacienteUseCase = new GetPlanesByPacienteUseCase(_mockPlanRepo.Object, _mockMapper.Object);
            _mockGetDocumentosByPacienteUseCase = new Mock<IGetDocumentosByPacienteUseCase>();
            _mockPacienteRepository = new Mock<IPacienteRepository>();
            _mockMarcarDiagnosticadoUseCase = new Mock<IMarcarPacienteDiagnosticadoUseCase>();

            _controller = new FisioTrackWeb.Api.Controllers.PacientesController(
                _mockGetAllPacientesUseCase.Object,
                _mockGetPacienteByIdUseCase.Object,
                _mockCreatePacienteUseCase.Object,
                _mockUpdatePacienteUseCase.Object,
                _mockGetCitasByPacienteUseCase.Object,
                _getPlanesByPacienteUseCase,
                _mockGetDocumentosByPacienteUseCase.Object,
                _mockPacienteRepository.Object,
                _mockMarcarDiagnosticadoUseCase.Object
            );
        }

        [Fact]
        public async Task GetPacientes_WithValidData_ReturnsOkWithPacientes()
        {
            var pacientes = new List<PacienteDto>
            {
                new PacienteDto { Id = 1, Numero_Documento = "123456789", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "3001234567", CorreoElectronico = "juan@example.com", FechaNacimiento = new DateTime(1990, 1, 1) }
            };

            _mockGetAllPacientesUseCase.Setup(u => u.ExecuteAsync()).ReturnsAsync(pacientes);

            var result = await _controller.GetPacientes();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            var returnedPacientes = Assert.IsAssignableFrom<IEnumerable<PacienteDto>>(okResult.Value);
            Assert.Single(returnedPacientes);
            _mockGetAllPacientesUseCase.Verify(u => u.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetPaciente_WithValidId_ReturnsOkWithPaciente()
        {
            var pacienteId = 1;
            var paciente = new PacienteDto { Id = pacienteId, Numero_Documento = "123456789", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "3001234567", CorreoElectronico = "juan@example.com", FechaNacimiento = new DateTime(1990, 1, 1) };

            _mockGetPacienteByIdUseCase.Setup(u => u.ExecuteAsync(pacienteId)).ReturnsAsync(paciente);

            var result = await _controller.GetPaciente(pacienteId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(pacienteId, ((PacienteDto)okResult.Value).Id);
            _mockGetPacienteByIdUseCase.Verify(u => u.ExecuteAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetPaciente_WithInvalidId_ReturnsNotFound()
        {
            _mockGetPacienteByIdUseCase.Setup(u => u.ExecuteAsync(999)).ReturnsAsync((PacienteDto)null);

            var result = await _controller.GetPaciente(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task PostPaciente_WithValidDto_ReturnsCreatedAtAction()
        {
            var createDto = new CreatePacienteDto { Numero_Documento = "123456789", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "3001234567", CorreoElectronico = "juan@example.com", FechaNacimiento = new DateTime(1990, 1, 1) };
            var createdPaciente = new PacienteDto { Id = 1, Numero_Documento = "123456789", Primer_Nombre = "Juan", Primer_Apellido = "Pérez" };

            _mockCreatePacienteUseCase.Setup(u => u.ExecuteAsync(createDto)).ReturnsAsync(createdPaciente);

            var result = await _controller.PostPaciente(createDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(_controller.GetPaciente), createdResult.ActionName);
            _mockCreatePacienteUseCase.Verify(u => u.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task PutPaciente_WithMismatchedIds_ReturnsBadRequest()
        {
            var result = await _controller.PutPaciente(1, new UpdatePacienteDto { Id = 2 });

            Assert.IsType<BadRequestResult>(result);
            _mockUpdatePacienteUseCase.Verify(u => u.ExecuteAsync(It.IsAny<UpdatePacienteDto>()), Times.Never);
        }

        [Fact]
        public async Task PutPaciente_WithValidData_ReturnsNoContent()
        {
            var pacienteId = 1;
            var updateDto = new UpdatePacienteDto { Id = pacienteId, Numero_Documento = "123456789", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "3001234567", CorreoElectronico = "juan@example.com", FechaNacimiento = new DateTime(1990, 1, 1) };

            _mockUpdatePacienteUseCase.Setup(u => u.ExecuteAsync(updateDto)).ReturnsAsync(new PacienteDto { Id = pacienteId });

            var result = await _controller.PutPaciente(pacienteId, updateDto);

            Assert.IsType<NoContentResult>(result);
            _mockUpdatePacienteUseCase.Verify(u => u.ExecuteAsync(updateDto), Times.Once);
        }

        [Fact]
        public async Task PutPaciente_WithNonExistentId_ReturnsNotFound()
        {
            _mockUpdatePacienteUseCase.Setup(u => u.ExecuteAsync(It.IsAny<UpdatePacienteDto>())).ThrowsAsync(new KeyNotFoundException());

            var result = await _controller.PutPaciente(999, new UpdatePacienteDto { Id = 999 });

            Assert.IsType<NotFoundResult>(result);
        }

        #region GetCitasByPaciente

        [Fact]
        public async Task GetCitasByPaciente_ReturnsOkWithCitas()
        {
            var citas = new List<CitaDto> { new CitaDto { Id = 1, PacienteId = 1 } };

            _mockGetCitasByPacienteUseCase.Setup(u => u.ExecuteAsync(1)).ReturnsAsync(citas);

            var result = await _controller.GetCitasByPaciente(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockGetCitasByPacienteUseCase.Verify(u => u.ExecuteAsync(1), Times.Once);
        }

        #endregion

        #region GetPlanesByPaciente

        [Fact]
        public async Task GetPlanesByPaciente_ReturnsOkWithPlanes()
        {
            var planes = new List<PlanTratamiento> { new PlanTratamiento { Id = 1, PacienteId = 1 } };
            var planesDto = new List<PlanTratamientoDto> { new PlanTratamientoDto { Id = 1, PacienteId = 1 } };

            _mockPlanRepo.Setup(r => r.GetByPacienteIdAsync(1)).ReturnsAsync(planes);
            _mockMapper.Setup(m => m.Map<IEnumerable<PlanTratamientoDto>>(planes)).Returns(planesDto);

            var result = await _controller.GetPlanesByPaciente(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockPlanRepo.Verify(r => r.GetByPacienteIdAsync(1), Times.Once);
        }

        #endregion

        #region GetDocumentosByPaciente

        [Fact]
        public async Task GetDocumentosByPaciente_ReturnsOkWithDocumentos()
        {
            var docs = new List<DocumentoClinicoDto> { new DocumentoClinicoDto { Id = 1, PacienteId = 1 } };

            _mockGetDocumentosByPacienteUseCase.Setup(u => u.ExecuteAsync(1)).ReturnsAsync(docs);

            var result = await _controller.GetDocumentosByPaciente(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            _mockGetDocumentosByPacienteUseCase.Verify(u => u.ExecuteAsync(1), Times.Once);
        }

        #endregion

        #region MarcarDiagnosticado

        [Fact]
        public async Task MarcarDiagnosticado_WithValidId_ReturnsNoContent()
        {
            _mockMarcarDiagnosticadoUseCase.Setup(u => u.ExecuteAsync(1)).Returns(Task.CompletedTask);

            var result = await _controller.MarcarDiagnosticado(1);

            Assert.IsType<NoContentResult>(result);
            _mockMarcarDiagnosticadoUseCase.Verify(u => u.ExecuteAsync(1), Times.Once);
        }

        [Fact]
        public async Task MarcarDiagnosticado_WithInvalidId_ReturnsNotFound()
        {
            _mockMarcarDiagnosticadoUseCase.Setup(u => u.ExecuteAsync(999)).ThrowsAsync(new KeyNotFoundException());

            var result = await _controller.MarcarDiagnosticado(999);

            Assert.IsType<NotFoundResult>(result);
        }

        #endregion

        #region GetSinDiagnostico

        [Fact]
        public async Task GetSinDiagnostico_ReturnsOkWithPacientes()
        {
            var pacientes = new List<Paciente> { new Paciente { Id = 1, Numero_Documento = "123", Primer_Nombre = "Test", Diagnosticado = false } };
            _mockPacienteRepository.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Paciente, bool>>>())).ReturnsAsync(pacientes);

            var result = await _controller.GetSinDiagnostico();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);
            _mockPacienteRepository.Verify(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Paciente, bool>>>()), Times.Once);
        }

        [Fact]
        public async Task GetSinDiagnostico_WhenEmpty_ReturnsOkWithEmptyList()
        {
            var pacientes = new List<Paciente>();
            _mockPacienteRepository.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Paciente, bool>>>())).ReturnsAsync(pacientes);

            var result = await _controller.GetSinDiagnostico();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsAssignableFrom<IEnumerable<PacienteDto>>(okResult.Value);
            Assert.Empty(returned);
        }

        #endregion

        #region PuedeAgendarSesion

        [Fact]
        public async Task PuedeAgendarSesion_WithDiagnosticadoPaciente_ReturnsTrue()
        {
            var paciente = new Paciente { Id = 1, Diagnosticado = true };
            _mockPacienteRepository.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(paciente);

            var result = await _controller.PuedeAgendarSesion(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var value = okResult.Value;
            var puedeAgendar = value.GetType().GetProperty("puedeAgendar")?.GetValue(value);
            Assert.True((bool)puedeAgendar);
        }

        [Fact]
        public async Task PuedeAgendarSesion_WithNonDiagnosticadoPaciente_ReturnsFalse()
        {
            var paciente = new Paciente { Id = 1, Diagnosticado = false };
            _mockPacienteRepository.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(paciente);

            var result = await _controller.PuedeAgendarSesion(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var value = okResult.Value;
            var puedeAgendar = value.GetType().GetProperty("puedeAgendar")?.GetValue(value);
            Assert.False((bool)puedeAgendar);
        }

        [Fact]
        public async Task PuedeAgendarSesion_WithInvalidId_ReturnsNotFound()
        {
            _mockPacienteRepository.Setup(r => r.GetByIdWithDetailsAsync(999)).ReturnsAsync((Paciente)null);

            var result = await _controller.PuedeAgendarSesion(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion
    }
}
