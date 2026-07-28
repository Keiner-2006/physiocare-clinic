using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class PacienteRepository : BaseRepository<Paciente>, IPacienteRepository
    {
        public PacienteRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<Paciente> GetByDocumentoAsync(string numeroDocumento)
        {
            return await _context.Pacientes
                .FirstOrDefaultAsync(p => p.Numero_Documento == numeroDocumento);
        }

        public async Task<Paciente> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Pacientes
                .Include(p => p.Genero)
                .Include(p => p.Estado_Civil)
                .Include(p => p.TipoDeSangre)
                .Include(p => p.TipoDocumento)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Paciente>> GetAllWithDetailsAsync()
        {
            return await _context.Pacientes
                .Include(p => p.Genero)
                .Include(p => p.Estado_Civil)
                .Include(p => p.TipoDeSangre)
                .Include(p => p.TipoDocumento)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paciente>> SearchByNameAsync(string name)
        {
            return await _context.Pacientes
                .Where(p => p.Primer_Nombre.Contains(name) || p.Primer_Apellido.Contains(name))
                .ToListAsync();
        }
    }
}
