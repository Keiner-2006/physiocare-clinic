using System;

namespace FisioTrackWeb.Application.DTOs.Usuarios
{
    public class CreateUsuarioDto
    {
        public string Email { get; set; }
        public string Contrasena { get; set; }
        public int RolId { get; set; }
        public int PersonaId { get; set; }
    }
}
