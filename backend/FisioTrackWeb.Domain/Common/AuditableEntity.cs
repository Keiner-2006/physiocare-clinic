using System;

namespace FisioTrackWeb.Domain.Common
{
    public abstract class AuditableEntity
    {
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public string? UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}
