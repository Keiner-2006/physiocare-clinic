using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class RecepcionistaRepository : BaseRepository<Recepcionista>, IRecepcionistaRepository
    {
        public RecepcionistaRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<Recepcionista> GetByDocumentoAsync(string numeroDocumento)
        {
            return await _context.Recepcionistas
                .FirstOrDefaultAsync(r => r.Numero_Documento == numeroDocumento);
        }

        public async Task<Recepcionista> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Recepcionistas
                .Include(r => r.Genero)
                .Include(r => r.Estado_Civil)
                .Include(r => r.TipoDeSangre)
                .Include(r => r.TipoDocumento)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Recepcionista>> GetAllWithDetailsAsync()
        {
            return await _context.Recepcionistas
                .Include(r => r.Genero)
                .Include(r => r.Estado_Civil)
                .Include(r => r.TipoDeSangre)
                .Include(r => r.TipoDocumento)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recepcionista>> SearchByNameAsync(string name)
        {
            return await _context.Recepcionistas
                .Where(r => r.Primer_Nombre.Contains(name) || r.Primer_Apellido.Contains(name))
                .ToListAsync();
        }
    }
}
