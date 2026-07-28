using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class UsuarioRepository : BaseRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<Usuario> GetByEmailAsync(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Usuario> GetByEmailAndPasswordAsync(string email, string password)
        {
            // Note: In a real scenario, we would verify the hash here or in a service.
            // But the interface suggests this method.
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
            if (usuario != null && BCrypt.Net.BCrypt.Verify(password, usuario.HashsContraseña))
            {
                return usuario;
            }
            return null;
        }
    }
}
