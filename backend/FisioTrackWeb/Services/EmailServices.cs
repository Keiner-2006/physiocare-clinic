using System;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace FisioTrackWeb.Services
{
    public class EmailService : FisioTrackWeb.Domain.Ports.IServices.IEmailService
    {
        private readonly SmtpClient _smtpClient;
        private readonly string _fromAddress;
        private readonly string _appBaseUrl;

        public EmailServices(IConfiguration configuration)
        {
            var host = configuration["Smtp:Host"] ?? string.Empty;
            var port = int.TryParse(configuration["Smtp:Port"], out var p) ? p : 587;
            var enableSsl = bool.TryParse(configuration["Smtp:EnableSsl"], out var ssl) ? ssl : true;
            var user = configuration["Smtp:User"] ?? string.Empty;
            var pass = configuration["Smtp:Password"] ?? string.Empty;
            _fromAddress = configuration["Smtp:From"] ?? user;
            _appBaseUrl = configuration["Smtp:AppBaseUrl"] ?? string.Empty;

            _smtpClient = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                Credentials = string.IsNullOrEmpty(user) ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(user, pass)
            };
        }

        /// <summary>
        /// Envía email de cita apartada - SIN opción de confirmar, solo información
        /// </summary>
        public void SendAppointmentEmail(string toEmail, int citaId, string pacienteNombre, DateTime fecha, string? nombreFisioterapeuta = null, string? detalle = null)
        {
            if (string.IsNullOrWhiteSpace(toEmail)) throw new ArgumentException("toEmail requerido");

            var subject = $"Cita apartada - #{citaId}";
            
            var fisioterapeutaInfo = string.IsNullOrWhiteSpace(nombreFisioterapeuta) 
                ? "" 
                : $"con el fisioterapeuta <strong>{nombreFisioterapeuta}</strong>";

            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: #2c3e50;'>?? Cita Apartada</h2>
                    
                    <p>Hola <strong>{pacienteNombre}</strong>,</p>
                    
                    <p>Le informamos que se ha <strong>apartado una cita</strong> para el día:</p>
                    
                    <div style='background-color: #f8f9fa; padding: 15px; border-radius: 8px; margin: 20px 0;'>
                        <p style='margin: 5px 0; font-size: 18px;'>
                            <strong>?? {fecha:dddd, dd de MMMM de yyyy}</strong>
                        </p>
                        <p style='margin: 5px 0; font-size: 18px;'>
                            <strong>?? {fecha:HH:mm} horas</strong>
                        </p>
                        {(string.IsNullOrWhiteSpace(nombreFisioterapeuta) ? "" : $"<p style='margin: 5px 0;'><strong>????? Fisioterapeuta:</strong> {nombreFisioterapeuta}</p>")}
                    </div>
                    
                    {(string.IsNullOrWhiteSpace(detalle) ? "" : $"<p><strong>Detalles:</strong> {detalle}</p>")}
                    
                    <div style='background-color: #fff3cd; padding: 15px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #ffc107;'>
                        <p style='margin: 0; color: #856404;'>
                            <strong>?? Si desea cancelarla o reprogramarla, por favor comuníquese con la clínica</strong>
                        </p>
                    </div>
                    
                    <p style='color: #6c757d; font-size: 14px; margin-top: 30px;'>
                        Thank you for trusting us.<br>
                        <strong>FisiTrack - Centro de Fisioterapia</strong>
                    </p>
                </div>";

            var mail = new MailMessage(_fromAddress, toEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            _smtpClient.Send(mail);
        }

        /// <summary>
        /// Envía email de bienvenida a nuevo paciente con credenciales
        /// </summary>
        public void SendWelcomeEmail(string toEmail, string pacienteNombre, string usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(toEmail)) throw new ArgumentException("toEmail requerido");

            var subject = "Bienvenido a FisiTrack - Tus credenciales de acceso";
            
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: #2c3e50;'>?? Bienvenido a FisiTrack</h2>
                    
                    <p>Hola <strong>{pacienteNombre}</strong>,</p>
                    
                    <p>¡Gracias por confiar en nosotros! Nos complace darle la bienvenida a nuestro centro de fisioterapia.</p>
                    
                    <p>A continuación encontrará sus credenciales de acceso al sistema:</p>
                    
                    <div style='background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0;'>
                        <p style='margin: 10px 0;'><strong>?? Correo electrónico:</strong> {toEmail}</p>
                        <p style='margin: 10px 0;'><strong>?? Contraseña:</strong> <code style='background-color: #e9ecef; padding: 3px 8px; border-radius: 4px;'>{contrasena}</code></p>
                    </div>
                    
                    <p>Con estas credenciales podrá:</p>
                    <ul style='line-height: 1.8;'>
                        <li>Ver sus citas programadas</li>
                        <li>Consultar su historial de tratamientos</li>
                        <li>Acceder a información de su plan de tratamiento</li>
                    </ul>
                    
                    <div style='background-color: #d4edda; padding: 15px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #28a745;'>
                        <p style='margin: 0; color: #155724;'>
                            <strong>?? Recomendación:</strong> Cambie su contraseña después del primer ingreso
                        </p>
                    </div>
                    
                    <p style='color: #6c757d; font-size: 14px; margin-top: 30px;'>
                        Si tiene alguna pregunta, no dude en contactarnos.<br>
                        <strong>Equipo de FisiTrack</strong>
                    </p>
                </div>";

            var mail = new MailMessage(_fromAddress, toEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            _smtpClient.Send(mail);
        }

        private static string CombineUrl(string baseUrl, string path)
        {
            if (string.IsNullOrEmpty(baseUrl)) return path;
            if (!baseUrl.EndsWith("/")) baseUrl += "/";
            if (path.StartsWith("/")) path = path.Substring(1);
            return baseUrl + path;
        }
    }
}
