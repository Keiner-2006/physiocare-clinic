using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pacientes
{
    public class PacientesUseCasesTests
    {
        private readonly Mock<ITiposDocumentoClinicoRepository> _mockTiposDocumentoRepo;
        private readonly Mock<IDocumentosClinicosRepository> _mockDocumentosRepo;
        private readonly Mock<IPacienteRepository> _mockPacienteRepo;
        private readonly Mock<IMapper> _mockMapper;

        public PacientesUseCasesTests()
        {
            _mockTiposDocumentoRepo = new Mock<ITiposDocumentoClinicoRepository>();
            _mockDocumentosRepo = new Mock<IDocumentosClinicosRepository>();
            _mockPacienteRepo = new Mock<IPacienteRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region GetAllTiposDocumentoClinicoUseCase

        [Fact]
        public async Task GetAllTiposDocumentoClinicoUseCase_DeberiaRetornarLista_WhenExistenTiposDocumentos()
        {
            // Arrange
            var tiposDocumento = new List<TiposDocumentoClinico>
            {
                new TiposDocumentoClinico { Id = 1, NombreDocumento = "Historia Clínica" },
                new TiposDocumentoClinico { Id = 2, NombreDocumento = "Orden Médica" },
                new TiposDocumentoClinico { Id = 3, NombreDocumento = "Resultados de Laboratorio" }
            };

            var dtos = new List<TipoDocumentoClinicoDto>
            {
                new TipoDocumentoClinicoDto { Id = 1, NombreDocumento = "Historia Clínica" },
                new TipoDocumentoClinicoDto { Id = 2, NombreDocumento = "Orden Médica" },
                new TipoDocumentoClinicoDto { Id = 3, NombreDocumento = "Resultados de Laboratorio" }
            };

            _mockTiposDocumentoRepo.Setup(x => x.GetAllAsync())
                .ReturnsAsync(tiposDocumento);
            _mockMapper.Setup(x => x.Map<IEnumerable<TipoDocumentoClinicoDto>>(tiposDocumento))
                .Returns(dtos);

            var useCase = new GetAllTiposDocumentoClinicoUseCase(
                _mockTiposDocumentoRepo.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockTiposDocumentoRepo.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllTiposDocumentoClinicoUseCase_DeberiaRetornarListaVacia_WhenNoExistenTiposDocumentos()
        {
            // Arrange
            var tiposDocumento = new List<TiposDocumentoClinico>();

            _mockTiposDocumentoRepo.Setup(x => x.GetAllAsync())
                .ReturnsAsync(tiposDocumento);
            _mockMapper.Setup(x => x.Map<IEnumerable<TipoDocumentoClinicoDto>>(tiposDocumento))
                .Returns(new List<TipoDocumentoClinicoDto>());

            var useCase = new GetAllTiposDocumentoClinicoUseCase(
                _mockTiposDocumentoRepo.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllTiposDocumentoClinicoUseCase_DeberiaLlamarMapper_WhenExistenDatos()
        {
            // Arrange
            var tiposDocumento = new List<TiposDocumentoClinico>
            {
                new TiposDocumentoClinico { Id = 1, NombreDocumento = "Radiografía" }
            };

            _mockTiposDocumentoRepo.Setup(x => x.GetAllAsync())
                .ReturnsAsync(tiposDocumento);

            var useCase = new GetAllTiposDocumentoClinicoUseCase(
                _mockTiposDocumentoRepo.Object,
                _mockMapper.Object);

            // Act
            await useCase.ExecuteAsync();

            // Assert
            _mockMapper.Verify(x => x.Map<IEnumerable<TipoDocumentoClinicoDto>>(tiposDocumento), Times.Once);
        }

        #endregion

        #region GetDocumentosByPacienteUseCase

        [Fact]
        public async Task GetDocumentosByPacienteUseCase_DeberiaRetornarDocumentos_WhenExistenDocumentos()
        {
            // Arrange
            int pacienteId = 1;
            var documentos = new List<DocumentosClinicosPaciente>
            {
                new DocumentosClinicosPaciente 
                { 
                    Id = 1, 
                    PacienteId = pacienteId, 
                    TipoDocumentoClinico = 1,
                    RutaDocumento = "/uploads/doc1.pdf",
                    FechaSubidaDocumento = System.DateTime.UtcNow
                },
                new DocumentosClinicosPaciente 
                { 
                    Id = 2, 
                    PacienteId = pacienteId, 
                    TipoDocumentoClinico = 2,
                    RutaDocumento = "/uploads/doc2.pdf",
                    FechaSubidaDocumento = System.DateTime.UtcNow
                }
            };

            var dtos = new List<DocumentoClinicoDto>
            {
                new DocumentoClinicoDto 
                { 
                    Id = 1, 
                    PacienteId = pacienteId, 
                    TipoDocumentoClinico = 1,
                    RutaDocumento = "/uploads/doc1.pdf"
                },
                new DocumentoClinicoDto 
                { 
                    Id = 2, 
                    PacienteId = pacienteId, 
                    TipoDocumentoClinico = 2,
                    RutaDocumento = "/uploads/doc2.pdf"
                }
            };

            _mockDocumentosRepo.Setup(x => x.GetByPacienteIdAsync(pacienteId))
                .ReturnsAsync(documentos);
            _mockMapper.Setup(x => x.Map<IEnumerable<DocumentoClinicoDto>>(documentos))
                .Returns(dtos);

            var useCase = new GetDocumentosByPacienteUseCase(
                _mockDocumentosRepo.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockDocumentosRepo.Verify(x => x.GetByPacienteIdAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetDocumentosByPacienteUseCase_DeberiaRetornarListaVacia_WhenNoExistenDocumentos()
        {
            // Arrange
            int pacienteId = 99;
            var documentos = new List<DocumentosClinicosPaciente>();

            _mockDocumentosRepo.Setup(x => x.GetByPacienteIdAsync(pacienteId))
                .ReturnsAsync(documentos);
            _mockMapper.Setup(x => x.Map<IEnumerable<DocumentoClinicoDto>>(documentos))
                .Returns(new List<DocumentoClinicoDto>());

            var useCase = new GetDocumentosByPacienteUseCase(
                _mockDocumentosRepo.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetDocumentosByPacienteUseCase_DeberiaLlamarRepositorioConPacienteId_WhenSeEjecuta()
        {
            // Arrange
            int pacienteId = 5;
            var documentos = new List<DocumentosClinicosPaciente>();

            _mockDocumentosRepo.Setup(x => x.GetByPacienteIdAsync(It.IsAny<int>()))
                .ReturnsAsync(documentos);

            var useCase = new GetDocumentosByPacienteUseCase(
                _mockDocumentosRepo.Object,
                _mockMapper.Object);

            // Act
            await useCase.ExecuteAsync(pacienteId);

            // Assert
            _mockDocumentosRepo.Verify(x => x.GetByPacienteIdAsync(pacienteId), Times.Once);
        }

        #endregion

        #region GetPacienteByIdUseCase

        [Fact]
        public async Task GetPacienteByIdUseCase_DeberiaRetornarPaciente_WhenExiste()
        {
            // Arrange
            int pacienteId = 1;
            var paciente = new Paciente
            {
                Id = pacienteId,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Segundo_Nombre = "Carlos",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "García",
                CorreoElectronico = "juan@example.com",
                Telefono = "3001234567",
                FechaNacimiento = new System.DateTime(1990, 5, 15),
                Direccion = "Calle 123 #45-67"
            };

            var pacienteDto = new PacienteDto
            {
                Id = pacienteId,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Segundo_Nombre = "Carlos",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "García",
                CorreoElectronico = "juan@example.com",
                Telefono = "3001234567"
            };

            _mockPacienteRepo.Setup(x => x.GetByIdWithDetailsAsync(pacienteId))
                .ReturnsAsync(paciente);
            _mockMapper.Setup(x => x.Map<PacienteDto>(paciente))
                .Returns(pacienteDto);

            var useCase = new GetPacienteByIdUseCase(
                _mockPacienteRepo.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(pacienteId, result.Id);
            Assert.Equal("12345678", result.Numero_Documento);
            _mockPacienteRepo.Verify(x => x.GetByIdWithDetailsAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetPacienteByIdUseCase_DeberiaRetornarNull_WhenNoExiste()
        {
            // Arrange
            int pacienteId = 999;
            Paciente paciente = null;

            _mockPacienteRepo.Setup(x => x.GetByIdWithDetailsAsync(pacienteId))
                .ReturnsAsync(paciente);
            _mockMapper.Setup(x => x.Map<PacienteDto>(It.IsAny<Paciente>()))
                .Returns((PacienteDto)null);

            var useCase = new GetPacienteByIdUseCase(
                _mockPacienteRepo.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(pacienteId);

            // Assert
            Assert.Null(result);
            _mockPacienteRepo.Verify(x => x.GetByIdWithDetailsAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetPacienteByIdUseCase_DeberiaUsarGetByIdWithDetails_WhenSeEjecuta()
        {
            // Arrange
            int pacienteId = 1;
            var paciente = new Paciente { Id = pacienteId };

            _mockPacienteRepo.Setup(x => x.GetByIdWithDetailsAsync(It.IsAny<int>()))
                .ReturnsAsync(paciente);

            var useCase = new GetPacienteByIdUseCase(
                _mockPacienteRepo.Object,
                _mockMapper.Object);

            // Act
            await useCase.ExecuteAsync(pacienteId);

            // Assert
            _mockPacienteRepo.Verify(x => x.GetByIdWithDetailsAsync(pacienteId), Times.Once);
        }

        #endregion
    }
}
