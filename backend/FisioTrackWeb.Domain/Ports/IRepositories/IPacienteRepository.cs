using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IPacienteRepository : IRepository<Paciente>
    {
        Task<Paciente> GetByDocumentoAsync(string numeroDocumento);
        Task<Paciente> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Paciente>> GetAllWithDetailsAsync();
        Task<IEnumerable<Paciente>> SearchByNameAsync(string name);
    }
}
