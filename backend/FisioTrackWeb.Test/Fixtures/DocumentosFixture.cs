using FisioTrackWeb.Application.DTOs.Pacientes;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class DocumentosFixture
    {
        public static DocumentoClinicoDto CreateDocumentoClinicoDto()
        {
            return new DocumentoClinicoDto
            {
                Id = 1,
                PacienteId = 1,
                TipoDocumentoClinico = 1,
                NombreArchivo = "radiografia_torax.pdf",
                RutaDocumento = "/uploads/documentos/radiografia_torax.pdf",
                Descripcion = "Radiografía de tórax",
                FechaSubidaDocumento = DateTime.Now,
                SubidoPorUsuarioId = 1
            };
        }

        public static CreateDocumentoDto CreateCreateDocumentoDto()
        {
            return new CreateDocumentoDto
            {
                PacienteId = 1,
                TipoDocumentoClinicoId = 1,
                NombreArchivo = "radiografia_torax.pdf",
                Descripcion = "Radiografía de tórax"
            };
        }

        public static IEnumerable<DocumentoClinicoDto> CreateMultipleDocumentoClinicoDto()
        {
            return new List<DocumentoClinicoDto>
            {
                new DocumentoClinicoDto { Id = 1, PacienteId = 1, NombreArchivo = "doc1.pdf" },
                new DocumentoClinicoDto { Id = 2, PacienteId = 1, NombreArchivo = "doc2.pdf" }
            };
        }
    }
}
