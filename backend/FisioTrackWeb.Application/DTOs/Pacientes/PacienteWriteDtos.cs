using System;

namespace FisioTrackWeb.Application.DTOs.Pacientes
{
    public class CreatePacienteDto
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
        public string? Eps { get; set; }
        public bool TieneSeguro { get; set; }
        public string? NombreSeguro { get; set; }
        public bool ConsentimientoTratamiento { get; set; }
        public bool ConsentimientoRIPS { get; set; }
        public bool ConsentimientoInteroperabilidad { get; set; }
    }

    public class UpdatePacienteDto : CreatePacienteDto
    {
        public int Id { get; set; }
    }
}
