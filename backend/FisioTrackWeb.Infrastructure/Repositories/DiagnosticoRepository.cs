using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class DiagnosticoRepository : BaseRepository<Diagnostico>, IDiagnosticoRepository
    {
        public DiagnosticoRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Diagnostico>> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.Diagnosticos
                .Where(d => d.PacienteId == pacienteId)
                .Include(d => d.Paciente)
                .Include(d => d.PlanTratamiento)
                .Include(d => d.Cita)
                .OrderByDescending(d => d.FechaRegistro)
                .ToListAsync();
        }

        public async Task<Diagnostico?> GetUltimoDiagnosticoAsync(int pacienteId)
        {
            return await _context.Diagnosticos
                .Where(d => d.PacienteId == pacienteId)
                .Include(d => d.Paciente)
                .Include(d => d.PlanTratamiento)
                .Include(d => d.Cita)
                .OrderByDescending(d => d.FechaRegistro)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Diagnostico>> GetDiagnosticosActivosAsync(int pacienteId)
        {
            return await _context.Diagnosticos
                .Where(d => d.PacienteId == pacienteId && d.EstaActivo)
                .Include(d => d.Paciente)
                .Include(d => d.PlanTratamiento)
                .Include(d => d.Cita)
                .OrderByDescending(d => d.FechaRegistro)
                .ToListAsync();
        }
    }
}
