namespace FisioTrackWeb.Application.Ports.IServices
{
    public interface IValidacionAgendaService
    {
        Task<ResultadoValidacion> ValidarDisponibilidad(
            int fisioterapeutaId, 
            int salaId, 
            DateTime fechaHora, 
            int duracionMinutos);
    }

    public class ResultadoValidacion
    {
        public bool EsValido { get; set; }
        public string? MensajeError { get; set; }
        
        public static ResultadoValidacion Ok() => new() { EsValido = true };
        public static ResultadoValidacion Error(string mensaje) => new() { EsValido = false, MensajeError = mensaje };
    }
}
