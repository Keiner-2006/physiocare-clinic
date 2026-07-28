using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class CitaRepository : BaseRepository<Cita>, ICitaRepository
    {
        public CitaRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Cita>> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.Citas
                .Where(c => c.PacienteId == pacienteId)
                .Include(c => c.Fisioterapeuta)
                .Include(c => c.EstadoCita)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cita>> GetByFisioterapeutaIdAsync(int fisioterapeutaId)
        {
            return await _context.Citas
                .Where(c => c.FisioterapeutaId == fisioterapeutaId)
                .Include(c => c.Paciente)
                .Include(c => c.EstadoCita)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cita>> GetByDateRangeAsync(DateTimeOffset startDate, DateTimeOffset endDate)
        {
            return await _context.Citas
                .Where(c => c.FechaHoraInicio >= startDate && c.FechaHoraInicio <= endDate)
                .Include(c => c.Paciente)
                .Include(c => c.Fisioterapeuta)
                .Include(c => c.EstadoCita)
                .ToListAsync();
        }

        public async Task<Cita> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Fisioterapeuta)
                .Include(c => c.EstadoCita)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cita> GetByIdWithRecursosAsync(int id)
        {
            return await _context.Citas
                .Include(c => c.RecursosPlanificados)
                    .ThenInclude(r => r.RecursoTerapia)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public new async Task<IEnumerable<Cita>> GetAllAsync()
        {
            return await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Fisioterapeuta)
                .Include(c => c.EstadoCita)
                .ToListAsync();
        }
    }
}
