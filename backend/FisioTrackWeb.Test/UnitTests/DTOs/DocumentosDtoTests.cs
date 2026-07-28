using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class DocumentosDtoTests
    {
        [Fact]
        public void DocumentoClinicoDto_WithValidData_CreatesSuccessfully()
        {
            var dto = DocumentosFixture.CreateDocumentoClinicoDto();
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal(1, dto.TipoDocumentoClinico);
            Assert.Equal("radiografia_torax.pdf", dto.NombreArchivo);
            Assert.Equal("/uploads/documentos/radiografia_torax.pdf", dto.RutaDocumento);
            Assert.Equal("Radiografía de tórax", dto.Descripcion);
            Assert.True(dto.FechaSubidaDocumento <= DateTime.Now);
            Assert.Equal(1, dto.SubidoPorUsuarioId);
        }

        [Fact]
        public void CreateDocumentoDto_WithValidData_CreatesSuccessfully()
        {
            var dto = DocumentosFixture.CreateCreateDocumentoDto();
            Assert.NotNull(dto);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal(1, dto.TipoDocumentoClinicoId);
            Assert.Equal("radiografia_torax.pdf", dto.NombreArchivo);
            Assert.Equal("Radiografía de tórax", dto.Descripcion);
        }

        [Fact]
        public void MultipleDocumentos_CreatedSuccessfully()
        {
            var dtos = DocumentosFixture.CreateMultipleDocumentoClinicoDto();
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void DocumentoClinicoDto_FechaSubida_CannotBeInFuture()
        {
            var dto = DocumentosFixture.CreateDocumentoClinicoDto();
            Assert.True(dto.FechaSubidaDocumento <= DateTime.Now);
        }
    }
}
