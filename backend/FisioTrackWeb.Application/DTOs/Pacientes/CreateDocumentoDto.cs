using System;

namespace FisioTrackWeb.Application.DTOs.Pacientes
{
    /// <summary>
    /// DTO para crear un nuevo documento clínico
    /// El frontend ya sube a Cloudinary y envía la URL
    /// </summary>
    public class CreateDocumentoDto
    {
        public int PacienteId { get; set; }
        public int TipoDocumentoClinicoId { get; set; }
        public int SubidoPorUsuarioId { get; set; }
        public string Descripcion { get; set; }
        
        // URL de Cloudinary directamente
        public string ArchivoUrl { get; set; }
        
        public string NombreArchivo { get; set; }
        public string TipoArchivo { get; set; }  // Ej: application/pdf
        public long? TamanoArchivo { get; set; } // En bytes
    }
}
