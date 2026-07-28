namespace FisioTrackWeb.Application.DTOs.Fisioterapeutas
{
    public class FisioterapeutaDto
    {
        public int Id { get; set; }
        public string Numero_Documento { get; set; }
        public string Primer_Nombre { get; set; }
        public string? Segundo_Nombre { get; set; }
        public string Primer_Apellido { get; set; }
        public string? Segundo_Apellido { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public List<FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto>? Especialidades { get; set; }
    }
}
