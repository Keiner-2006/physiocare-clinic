using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FisioTrackWeb.Model
{
    public class DocumentoUploadDto
    {
        [Required]
        public int PacienteId { get; set; }

        [Required]
        public int SubidoPorUsuarioId { get; set; }

        [Required]
        public int TipoDocumentoClinico { get; set; }
        public string Descripcion { get; set; }

        public DateTime FechaSubidaDocumento { get; set; }

        [Required]
        public IFormFile Archivo { get; set; }
    }
}
