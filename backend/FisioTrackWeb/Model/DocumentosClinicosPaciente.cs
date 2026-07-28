using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class DocumentosClinicosPaciente
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        [ForeignKey("PacienteId")]
        public Paciente? Paciente { get; set; }

        public int TipoDocumentoClinico { get; set; }
        [ForeignKey("TipoDocumentoClinico")]
        public TiposDocumentoClinico? TiposDocumentoClinico { get; set; }
        public string NombreArchivo { get; set; }
        public string RutaDocumento { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSubidaDocumento { get; set; }

        public int SubidoPorUsuarioId { get; set; }
        [ForeignKey("SubidoPorUsuarioId")]
        public Usuario SubidoPorUsuario { get; set; }
    }
}
