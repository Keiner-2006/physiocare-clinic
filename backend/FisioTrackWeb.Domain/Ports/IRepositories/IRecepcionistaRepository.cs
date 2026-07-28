using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IRecepcionistaRepository : IRepository<Recepcionista>
    {
        Task<Recepcionista> GetByDocumentoAsync(string numeroDocumento);
        Task<Recepcionista> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Recepcionista>> GetAllWithDetailsAsync();
        Task<IEnumerable<Recepcionista>> SearchByNameAsync(string name);
    }
}
