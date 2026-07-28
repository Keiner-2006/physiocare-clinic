namespace FisioTrackWeb.Domain.Ports
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(string email, int rolId, int usuarioId);
    }
}
