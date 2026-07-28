using FisioTrackWeb.Application.DTOs.Catalogos;

namespace FisioTrackWeb.Application.DTOs.Pacientes
{
    public class PacienteDto
    {
        public int Id { get; set; }
        public string Numero_Documento { get; set; }
        public string Primer_Nombre { get; set; }
        public string? Segundo_Nombre { get; set; }
        public string Primer_Apellido { get; set; }
        public string? Segundo_Apellido { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Direccion { get; set; }
        public CatalogoDto? Genero { get; set; }
        public CatalogoDto? TipoDocumento { get; set; }
        public CatalogoDto? EstadoCivil { get; set; }
        public bool Diagnosticado { get; set; }
        public string? Eps { get; set; }
        public bool TieneSeguro { get; set; }
        public string? NombreSeguro { get; set; }
        public bool ConsentimientoTratamiento { get; set; }
        public bool ConsentimientoRIPS { get; set; }
        public bool ConsentimientoInteroperabilidad { get; set; }
        public DateTime? FechaConsentimientos { get; set; }
    }
}
