using System;

namespace FisioTrackWeb.Application.DTOs.Pacientes
{
    public class DocumentoClinicoDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int TipoDocumentoClinico { get; set; }
        public string NombreArchivo { get; set; }
        public string RutaDocumento { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSubidaDocumento { get; set; }
        public int SubidoPorUsuarioId { get; set; }
    }
}
