namespace FisioTrackWeb.Domain.Ports.IServices
{
    public interface IEmailService
    {
        void SendAppointmentEmail(string toEmail, int citaId, string pacienteNombre, DateTime fecha, string? nombreFisioterapeuta = null, string? detalle = null);
        
        void SendWelcomeEmail(string toEmail, string pacienteNombre, string usuario, string contrasena);
    }
}
