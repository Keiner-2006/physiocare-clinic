using Xunit;
using Moq;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pacientes
{
    public class DocumentosUseCasesTests
    {
        private readonly Mock<IDocumentosClinicosRepository> _mockRepository;

        public DocumentosUseCasesTests()
        {
            _mockRepository = new Mock<IDocumentosClinicosRepository>();
        }

        #region CreateDocumentoUseCase

        [Fact]
        public async Task CreateDocumentoUseCase_DeberiaCrearDocumento_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateDocumentoDto
            {
                PacienteId = 1,
                TipoDocumentoClinicoId = 1,
                SubidoPorUsuarioId = 1,
                Descripcion = "Radiografía de tórax",
                NombreArchivo = "rx_torax.pdf",
                ArchivoUrl = "https://cloudinary.com/rx_torax.pdf"
            };

            var documento = new DocumentosClinicosPaciente
            {
                Id = 1,
                PacienteId = dto.PacienteId,
                TipoDocumentoClinico = dto.TipoDocumentoClinicoId,
                SubidoPorUsuarioId = dto.SubidoPorUsuarioId,
                Descripcion = dto.Descripcion,
                NombreArchivo = dto.NombreArchivo,
                RutaDocumento = dto.ArchivoUrl,
                FechaSubidaDocumento = DateTime.UtcNow
            };

            _mockRepository.Setup(x => x.AddAsync(It.IsAny<DocumentosClinicosPaciente>()))
                .ReturnsAsync(documento);
            _mockRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var useCase = new CreateDocumentoUseCase(_mockRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.PacienteId, result.PacienteId);
            Assert.Equal(dto.NombreArchivo, result.NombreArchivo);
            _mockRepository.Verify(x => x.AddAsync(It.IsAny<DocumentosClinicosPaciente>()), Times.Once);
            _mockRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateDocumentoUseCase_DeberiaGuardarEnBD_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateDocumentoDto
            {
                PacienteId = 1,
                TipoDocumentoClinicoId = 1,
                SubidoPorUsuarioId = 1,
                Descripcion = "Examen de laboratorio",
                NombreArchivo = "laboratorio.pdf",
                ArchivoUrl = "https://cloudinary.com/laboratorio.pdf"
            };

            var documento = new DocumentosClinicosPaciente
            {
                Id = 1,
                PacienteId = dto.PacienteId
            };

            _mockRepository.Setup(x => x.AddAsync(It.IsAny<DocumentosClinicosPaciente>()))
                .ReturnsAsync(documento);

            var useCase = new CreateDocumentoUseCase(_mockRepository.Object);

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            _mockRepository.Verify(x => x.AddAsync(It.IsAny<DocumentosClinicosPaciente>()), Times.Once);
            _mockRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateDocumentoUseCase_DeberiaSetearFechaSubida_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateDocumentoDto
            {
                PacienteId = 1,
                TipoDocumentoClinicoId = 1,
                SubidoPorUsuarioId = 1,
                Descripcion = "Tomografía",
                NombreArchivo = "tac.pdf",
                ArchivoUrl = "https://cloudinary.com/tac.pdf"
            };

            DocumentosClinicosPaciente? documentoCapturado = null;

            _mockRepository.Setup(x => x.AddAsync(It.IsAny<DocumentosClinicosPaciente>()))
                .Callback<DocumentosClinicosPaciente>(doc => documentoCapturado = doc)
                .ReturnsAsync((DocumentosClinicosPaciente d) => d);
            _mockRepository.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var useCase = new CreateDocumentoUseCase(_mockRepository.Object);

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(documentoCapturado);
            Assert.True(documentoCapturado.FechaSubidaDocumento <= DateTime.UtcNow);
        }

        #endregion
    }
}
