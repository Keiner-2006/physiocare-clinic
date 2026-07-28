using FisioTrackWeb.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Domain.Ports
{
    public interface ISalaRepository
    {
        Task<IEnumerable<Sala>> GetAllAsync();
        Task<Sala?> GetByIdAsync(int id);
        Task<Sala> AddAsync(Sala sala);
        Task UpdateAsync(Sala sala);
        Task DeleteAsync(int id);
    }
}
