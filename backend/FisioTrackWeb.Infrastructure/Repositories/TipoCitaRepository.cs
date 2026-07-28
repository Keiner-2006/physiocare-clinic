using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class TipoCitaRepository : BaseRepository<TipoCita>, ITipoCitaRepository
    {
        public TipoCitaRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public new async Task<IEnumerable<TipoCita>> GetAllAsync()
        {
            return await _context.TiposCitas
                .Where(t => t.EsActivo)
                .ToListAsync();
        }
    }
}
