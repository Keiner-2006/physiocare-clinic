namespace FisioTrackWeb.Domain.Entities
{
    public class LogAuditoria
    {
        public int Id { get; set; }
        public string Accion { get; set; } = string.Empty;        // "CrearPlan", "CancelarSesion", "Pago", etc.
        public string Modulo { get; set; } = string.Empty;         // "PlanTratamiento", "Sesion", "Pago"
        public int? RegistroId { get; set; }                        // ID del registro afectado
        public int UsuarioId { get; set; }                          // Quién hizo la acción
        public DateTime Fecha { get; set; }
        public string? Detalle { get; set; }                       // Descripción breve
        
        // Campos de auditoría estándar
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public string? UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}
