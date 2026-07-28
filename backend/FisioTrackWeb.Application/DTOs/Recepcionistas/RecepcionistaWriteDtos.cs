using System;

namespace FisioTrackWeb.Application.DTOs.Recepcionistas
{
    public class CreateRecepcionistaDto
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
        public int RolId { get; set; } = 4; // Por defecto es 4 (Asumiendo 4 es Recepcionista)
    }

    public class UpdateRecepcionistaDto : CreateRecepcionistaDto
    {
        public int Id { get; set; }
    }
}
