using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IFisioterapeutaRepository : IRepository<Fisioterapeuta>
    {
        Task<Fisioterapeuta> GetByDocumentoAsync(string numeroDocumento);
        Task<Fisioterapeuta> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Fisioterapeuta>> GetByEspecialidadIdAsync(int especialidadId);
        Task<IEnumerable<Fisioterapeuta>> SearchByNameAsync(string name);
        Task<IEnumerable<Fisioterapeuta>> GetAllWithEspecialidadesAsync();
    }
}
