using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IDiagnosticoRepository : IRepository<Diagnostico>
    {
        Task<IEnumerable<Diagnostico>> GetByPacienteIdAsync(int pacienteId);
        Task<Diagnostico?> GetUltimoDiagnosticoAsync(int pacienteId);
        Task<IEnumerable<Diagnostico>> GetDiagnosticosActivosAsync(int pacienteId);
    }
}
