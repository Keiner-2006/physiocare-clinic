using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class DocumentosControllerTests
    {
        private readonly Mock<IGetDocumentosByPacienteUseCase> _mockGetDocumentosUseCase;
        private readonly Mock<ICreateDocumentoUseCase> _mockCreateDocumentoUseCase;
        private readonly Mock<IDocumentosClinicosRepository> _mockDocumentosClinicosRepository;
        private readonly DocumentosController _controller;

        public DocumentosControllerTests()
        {
            _mockGetDocumentosUseCase = new Mock<IGetDocumentosByPacienteUseCase>();
            _mockCreateDocumentoUseCase = new Mock<ICreateDocumentoUseCase>();
            _mockDocumentosClinicosRepository = new Mock<IDocumentosClinicosRepository>();
            _controller = new DocumentosController(
                _mockGetDocumentosUseCase.Object,
                _mockCreateDocumentoUseCase.Object,
                _mockDocumentosClinicosRepository.Object);
        }

        #region GetByPaciente

        [Fact]
        public async Task GetByPaciente_DeberiaRetornarDocumentos_WhenExistenDocumentos()
        {
            // Arrange
            int pacienteId = 1;
            var documentos = new List<DocumentoClinicoDto>
            {
                new DocumentoClinicoDto
                {
                    Id = 1,
                    PacienteId = pacienteId,
                    TipoDocumentoClinico = 1,
                    NombreArchivo = "documento1.pdf",
                    RutaDocumento = "/uploads/doc1.pdf",
                    Descripcion = "Radiografía",
                    FechaSubidaDocumento = new DateTime(2025, 1, 15),
                    SubidoPorUsuarioId = 1
                },
                new DocumentoClinicoDto
                {
                    Id = 2,
                    PacienteId = pacienteId,
                    TipoDocumentoClinico = 2,
                    NombreArchivo = "documento2.pdf",
                    RutaDocumento = "/uploads/doc2.pdf",
                    Descripcion = "Análisis de sangre",
                    FechaSubidaDocumento = new DateTime(2025, 1, 20),
                    SubidoPorUsuarioId = 1
                }
            };

            _mockGetDocumentosUseCase
                .Setup(x => x.ExecuteAsync(pacienteId))
                .ReturnsAsync(documentos);

            // Act
            var result = await _controller.GetByPaciente(pacienteId);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDocs = okResult.Value.Should().BeAssignableTo<IEnumerable<DocumentoClinicoDto>>().Subject;
            returnedDocs.Should().HaveCount(2);
            _mockGetDocumentosUseCase.Verify(x => x.ExecuteAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetByPaciente_DeberiaRetornarListaVacia_WhenNoExistenDocumentos()
        {
            // Arrange
            int pacienteId = 99;
            var documentos = new List<DocumentoClinicoDto>();

            _mockGetDocumentosUseCase
                .Setup(x => x.ExecuteAsync(pacienteId))
                .ReturnsAsync(documentos);

            // Act
            var result = await _controller.GetByPaciente(pacienteId);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDocs = okResult.Value.Should().BeAssignableTo<IEnumerable<DocumentoClinicoDto>>().Subject;
            returnedDocs.Should().BeEmpty();
            _mockGetDocumentosUseCase.Verify(x => x.ExecuteAsync(pacienteId), Times.Once);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_DeberiaRetornarCreated_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateDocumentoDto
            {
                PacienteId = 1,
                TipoDocumentoClinicoId = 2,
                SubidoPorUsuarioId = 1,
                Descripcion = "Nueva resonancia magnética",
                ArchivoUrl = "https://cloudinary.com/doc/123",
                NombreArchivo = "resonancia.pdf",
                TipoArchivo = "application/pdf",
                TamanoArchivo = 2048576
            };

            var documentoCreado = new DocumentoClinicoDto
            {
                Id = 10,
                PacienteId = dto.PacienteId,
                TipoDocumentoClinico = dto.TipoDocumentoClinicoId,
                NombreArchivo = dto.NombreArchivo,
                RutaDocumento = dto.ArchivoUrl,
                Descripcion = dto.Descripcion,
                FechaSubidaDocumento = DateTime.UtcNow,
                SubidoPorUsuarioId = dto.SubidoPorUsuarioId
            };

            _mockCreateDocumentoUseCase
                .Setup(x => x.ExecuteAsync(dto))
                .ReturnsAsync(documentoCreado);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result.Result!;
            createdResult.ActionName.Should().Be(nameof(DocumentosController.GetByPaciente));
            createdResult.RouteValues!["id"].Should().Be(documentoCreado.PacienteId);
            
            var returnedDoc = createdResult.Value.Should().BeOfType<DocumentoClinicoDto>().Subject;
            returnedDoc.Id.Should().Be(documentoCreado.Id);
            returnedDoc.NombreArchivo.Should().Be(documentoCreado.NombreArchivo);
            
            _mockCreateDocumentoUseCase.Verify(x => x.ExecuteAsync(dto), Times.Once);
        }

        [Fact]
        public async Task Create_DeberiaRetornarBadRequest_WhenModelStateInvalido()
        {
            // Arrange
            var dto = new CreateDocumentoDto
            {
                PacienteId = 1,
                TipoDocumentoClinicoId = 2,
                SubidoPorUsuarioId = 1,
                Descripcion = "Documento de prueba",
                ArchivoUrl = "https://cloudinary.com/doc/123",
                NombreArchivo = "test.pdf",
                TipoArchivo = "application/pdf"
            };

            _controller.ModelState.AddModelError("test", "Error de prueba");

            // Act
            var result = await _controller.Create(dto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            _mockCreateDocumentoUseCase.Verify(x => x.ExecuteAsync(It.IsAny<CreateDocumentoDto>()), Times.Never);
        }

        [Fact]
        public async Task Create_DeberiaLlamarExecuteAsync_ConParametrosCorrectos()
        {
            // Arrange
            var dto = new CreateDocumentoDto
            {
                PacienteId = 5,
                TipoDocumentoClinicoId = 3,
                SubidoPorUsuarioId = 10,
                Descripcion = "Tomografía computarizada",
                ArchivoUrl = "https://cloudinary.com/doc/tomografia",
                NombreArchivo = "tc_pecho.pdf",
                TipoArchivo = "application/pdf",
                TamanoArchivo = 5242880
            };

            var documentoCreado = new DocumentoClinicoDto
            {
                Id = 25,
                PacienteId = dto.PacienteId,
                TipoDocumentoClinico = dto.TipoDocumentoClinicoId,
                NombreArchivo = dto.NombreArchivo,
                RutaDocumento = dto.ArchivoUrl,
                Descripcion = dto.Descripcion,
                FechaSubidaDocumento = DateTime.UtcNow,
                SubidoPorUsuarioId = dto.SubidoPorUsuarioId
            };

            _mockCreateDocumentoUseCase
                .Setup(x => x.ExecuteAsync(It.IsAny<CreateDocumentoDto>()))
                .ReturnsAsync(documentoCreado);

            // Act
            await _controller.Create(dto);

            // Assert
            _mockCreateDocumentoUseCase.Verify(
                x => x.ExecuteAsync(It.Is<CreateDocumentoDto>(d => 
                    d.PacienteId == dto.PacienteId &&
                    d.TipoDocumentoClinicoId == dto.TipoDocumentoClinicoId &&
                    d.SubidoPorUsuarioId == dto.SubidoPorUsuarioId)),
                Times.Once);
        }

        #endregion

        #region GetByPacienteYTipo

        [Fact]
        public async Task GetByPacienteYTipo_DeberiaRetornarDocumentosFiltrados_WhenExistenDocumentos()
        {
            int pacienteId = 1;
            int tipoDocumentoId = 2;
            var documentos = new List<DocumentosClinicosPaciente>
            {
                new DocumentosClinicosPaciente { Id = 1, PacienteId = pacienteId, TipoDocumentoClinico = 1, NombreArchivo = "doc1.pdf", RutaDocumento = "/uploads/doc1.pdf", Descripcion = "Radiografía", FechaSubidaDocumento = new DateTime(2025, 1, 15), SubidoPorUsuarioId = 1 },
                new DocumentosClinicosPaciente { Id = 2, PacienteId = pacienteId, TipoDocumentoClinico = 2, NombreArchivo = "doc2.pdf", RutaDocumento = "/uploads/doc2.pdf", Descripcion = "Análisis", FechaSubidaDocumento = new DateTime(2025, 1, 20), SubidoPorUsuarioId = 1 },
                new DocumentosClinicosPaciente { Id = 3, PacienteId = pacienteId, TipoDocumentoClinico = 2, NombreArchivo = "doc3.pdf", RutaDocumento = "/uploads/doc3.pdf", Descripcion = "Resonancia", FechaSubidaDocumento = new DateTime(2025, 2, 10), SubidoPorUsuarioId = 1 }
            };

            _mockDocumentosClinicosRepository
                .Setup(x => x.GetByPacienteIdAsync(pacienteId))
                .ReturnsAsync(documentos);

            var result = await _controller.GetByPacienteYTipo(pacienteId, tipoDocumentoId);

            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDocs = okResult.Value.Should().BeAssignableTo<IEnumerable<DocumentoClinicoDto>>().Subject;
            returnedDocs.Should().HaveCount(2);
            returnedDocs.All(d => d.TipoDocumentoClinico == tipoDocumentoId).Should().BeTrue();
            _mockDocumentosClinicosRepository.Verify(x => x.GetByPacienteIdAsync(pacienteId), Times.Once);
        }

        [Fact]
        public async Task GetByPacienteYTipo_DeberiaRetornarListaVacia_WhenNoCoinciden()
        {
            int pacienteId = 1;
            int tipoDocumentoId = 99;
            var documentos = new List<DocumentosClinicosPaciente>
            {
                new DocumentosClinicosPaciente { Id = 1, PacienteId = pacienteId, TipoDocumentoClinico = 1, NombreArchivo = "doc1.pdf", RutaDocumento = "/uploads/doc1.pdf", Descripcion = "Radiografía", FechaSubidaDocumento = new DateTime(2025, 1, 15), SubidoPorUsuarioId = 1 }
            };

            _mockDocumentosClinicosRepository
                .Setup(x => x.GetByPacienteIdAsync(pacienteId))
                .ReturnsAsync(documentos);

            var result = await _controller.GetByPacienteYTipo(pacienteId, tipoDocumentoId);

            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedDocs = okResult.Value.Should().BeAssignableTo<IEnumerable<DocumentoClinicoDto>>().Subject;
            returnedDocs.Should().BeEmpty();
            _mockDocumentosClinicosRepository.Verify(x => x.GetByPacienteIdAsync(pacienteId), Times.Once);
        }

        #endregion
    }
}
