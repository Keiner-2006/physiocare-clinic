namespace FisioTrackWeb.Application.DTOs.TiposCita
{
    public class TipoCitaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int DuracionMinutos { get; set; }
        public string? ColorHex { get; set; }
        public bool RequiereDiagnostico { get; set; }
        public bool EsActivo { get; set; }
    }
}
