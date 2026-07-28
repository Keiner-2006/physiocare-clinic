using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string HashsContraseña { get; set; }

        public int RolId { get; set; }
        [ForeignKey("RolId")]
        public Rol? Rol { get; set; }

        public int PersonaId { get; set; }
        [ForeignKey("PersonaId")]
        public Persona? Persona { get; set; }

        public bool Activo { get; set; } = true;

        public Usuario() { }

        public Usuario(string email, string hashsContraseña, int rolId, Rol rol, int personaId, Persona persona)
        {
            Email = email;
            HashsContraseña = hashsContraseña;
            RolId = rolId;
            Rol = rol;
            PersonaId = personaId;
            Persona = persona;
        }
    }


    public class LoginRequest
    {
        public string Correo { get; set; }
        public string Contrasena { get; set; }

    }
}
