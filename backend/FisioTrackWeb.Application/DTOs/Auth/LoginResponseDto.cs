namespace FisioTrackWeb.Application.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public int RolId { get; set; }
        public int PersonaId { get; set; }
    }
}
