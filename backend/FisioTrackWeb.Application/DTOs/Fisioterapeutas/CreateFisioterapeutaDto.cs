using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Application.DTOs.Fisioterapeutas
{
    public class CreateFisioterapeutaDto
    {
        public int TipoDocumentoId { get; set; }
        public string Numero_Documento { get; set; }
        public string Primer_Nombre { get; set; }
        public string? Segundo_Nombre { get; set; }
        public string Primer_Apellido { get; set; }
        public string? Segundo_Apellido { get; set; }
        public string Telefono { get; set; }
        public int EstadoCivilId { get; set; }
        public int? TipoDeSangreId { get; set; }
        public string CorreoElectronico { get; set; }
        public string? ContactoEmergencia { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Direccion { get; set; }
        public int GeneroId { get; set; }
        
        // Lista de IDs de especialidades para asociar al crear
        public List<int> EspecialidadesIds { get; set; } = new List<int>();
    }
}
