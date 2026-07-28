using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class FisioterapeutaRepository : BaseRepository<Fisioterapeuta>, IFisioterapeutaRepository
    {
        public FisioterapeutaRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<Fisioterapeuta> GetByDocumentoAsync(string numeroDocumento)
        {
            return await _context.Fisioterapeutas
                .FirstOrDefaultAsync(t => t.Numero_Documento == numeroDocumento);
        }

        public async Task<Fisioterapeuta> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Fisioterapeutas
                .Include(t => t.Genero)
                .Include(t => t.Estado_Civil)
                .Include(t => t.TipoDeSangre)
                .Include(t => t.TipoDocumento)
                .Include(t => t.Fisioterapeutas_Especialidades)
                    .ThenInclude(te => te.Especialidad)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Fisioterapeuta>> GetByEspecialidadIdAsync(int especialidadId)
        {
            return await _context.FisioterapeutasEspecialidades
                .Where(te => te.EspecialidadId == especialidadId)
                .Select(te => te.Fisioterapeuta)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fisioterapeuta>> SearchByNameAsync(string name)
        {
            return await _context.Fisioterapeutas
                .Where(t => t.Primer_Nombre.Contains(name) || t.Primer_Apellido.Contains(name))
                .ToListAsync();
        }

        public async Task<IEnumerable<Fisioterapeuta>> GetAllWithEspecialidadesAsync()
        {
            return await _context.Fisioterapeutas
                .Include(t => t.Genero)
                .Include(t => t.Estado_Civil)
                .Include(t => t.TipoDeSangre)
                .Include(t => t.TipoDocumento)
                .Include(t => t.Fisioterapeutas_Especialidades)
                    .ThenInclude(te => te.Especialidad)
                .ToListAsync();
        }
    }
}
