using System;

namespace FisioTrackWeb.Domain.Entities
{
    public class DocumentosClinicosPaciente
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        public int TipoDocumentoClinico { get; set; }
        
        public string NombreArchivo { get; set; }
        public string RutaDocumento { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSubidaDocumento { get; set; }

        public int SubidoPorUsuarioId { get; set; }
        public Usuario SubidoPorUsuario { get; set; }
    }
}
