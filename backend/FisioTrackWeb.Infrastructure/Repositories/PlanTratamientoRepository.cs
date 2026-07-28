using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class PlanTratamientoRepository : BaseRepository<PlanTratamiento>, IPlanTratamientoRepository
    {
        public PlanTratamientoRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PlanTratamiento>> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.PlanesTratamiento
                .Where(p => p.PacienteId == pacienteId)
                .Include(p => p.TiposTerapia)
                .Include(p => p.EstadoPlanTratamiento)
                .ToListAsync();
        }

        public async Task<IEnumerable<PlanTratamiento>> GetPlanesParaReevaluacionAsync()
        {
            return await _context.PlanesTratamiento
                .Where(p => p.RequiereReevaluacion == true)
                .Include(p => p.TiposTerapia)
                .Include(p => p.EstadoPlanTratamiento)
                .Include(p => p.Paciente)
                .Include(p => p.FisioterapeutaResponsable)
                .ToListAsync();
        }

        public async Task<IEnumerable<PlanTratamiento>> GetByFisioterapeutaIdAsync(int fisioterapeutaId)
        {
            return await _context.PlanesTratamiento
                .Where(p => p.FisioterapeutaResponsableId == fisioterapeutaId)
                .Include(p => p.TiposTerapia)
                .Include(p => p.EstadoPlanTratamiento)
                .Include(p => p.Paciente)
                .ToListAsync();
        }
    }
}
