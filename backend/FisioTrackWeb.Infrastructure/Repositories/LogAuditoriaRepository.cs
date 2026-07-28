using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports.IRepositories;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class LogAuditoriaRepository : BaseRepository<LogAuditoria>, ILogAuditoriaRepository
    {
        public LogAuditoriaRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<LogAuditoria>> GetByModuloAsync(string modulo)
        {
            return await _context.Set<LogAuditoria>()
                .Where(l => l.Modulo == modulo)
                .OrderByDescending(l => l.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<LogAuditoria>> GetByUsuarioAsync(int usuarioId)
        {
            return await _context.Set<LogAuditoria>()
                .Where(l => l.UsuarioId == usuarioId)
                .OrderByDescending(l => l.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<LogAuditoria>> GetByRegistroAsync(string modulo, int registroId)
        {
            return await _context.Set<LogAuditoria>()
                .Where(l => l.Modulo == modulo && l.RegistroId == registroId)
                .OrderByDescending(l => l.Fecha)
                .ToListAsync();
        }
    }
}
