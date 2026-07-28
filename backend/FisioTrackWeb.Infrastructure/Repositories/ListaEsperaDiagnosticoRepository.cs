using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class ListaEsperaDiagnosticoRepository : BaseRepository<ListaEsperaDiagnostico>, IListaEsperaDiagnosticoRepository
    {
        public ListaEsperaDiagnosticoRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ListaEsperaDiagnostico>> GetByEstadoAsync(string estado)
        {
            return await _context.ListaEsperaDiagnostico
                .Include(l => l.Paciente)
                .Include(l => l.FisioterapeutaAsignado)
                .Where(l => l.Estado == estado)
                .OrderByDescending(l => l.Prioridad)
                .ThenBy(l => l.FechaRegistro)
                .ToListAsync();
        }

        public async Task<IEnumerable<ListaEsperaDiagnostico>> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.ListaEsperaDiagnostico
                .Include(l => l.Paciente)
                .Include(l => l.FisioterapeutaAsignado)
                .Where(l => l.PacienteId == pacienteId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ListaEsperaDiagnostico>> GetByFisioterapeutaAsignadoIdAsync(int fisioterapeutaId)
        {
            return await _context.ListaEsperaDiagnostico
                .Include(l => l.Paciente)
                .Include(l => l.FisioterapeutaAsignado)
                .Where(l => l.FisioterapeutaAsignadoId == fisioterapeutaId)
                .OrderByDescending(l => l.Prioridad)
                .ThenBy(l => l.FechaRegistro)
                .ToListAsync();
        }

        public new async Task<IEnumerable<ListaEsperaDiagnostico>> GetAllAsync()
        {
            return await _context.ListaEsperaDiagnostico
                .Include(l => l.Paciente)
                .Include(l => l.FisioterapeutaAsignado)
                .OrderByDescending(l => l.Prioridad)
                .ThenBy(l => l.FechaRegistro)
                .ToListAsync();
        }
    }
}
