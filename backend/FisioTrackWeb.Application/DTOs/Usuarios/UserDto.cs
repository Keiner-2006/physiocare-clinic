namespace FisioTrackWeb.Application.DTOs.Usuarios
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public int RolId { get; set; }
        public int PersonaId { get; set; }
        public bool Activo { get; set; }
    }
}
