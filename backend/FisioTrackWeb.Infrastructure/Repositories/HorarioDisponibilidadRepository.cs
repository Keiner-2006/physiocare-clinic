using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class HorarioDisponibilidadRepository : BaseRepository<Horario_Disponibilidad>, IHorarioDisponibilidadRepository
    {
        public HorarioDisponibilidadRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Horario_Disponibilidad>> GetByFisioterapeutaIdAsync(int fisioterapeutaId)
        {
            return await _context.Horarios_Disponibilidad
                .Where(h => h.TerapeutaId == fisioterapeutaId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Horario_Disponibilidad>> GetAllAsync()
        {
            return await _context.Horarios_Disponibilidad
                .Include(h => h.Fisioterapeuta)
                .ToListAsync();
        }
    }
}
