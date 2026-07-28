using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IListaEsperaDiagnosticoRepository : IRepository<ListaEsperaDiagnostico>
    {
        Task<IEnumerable<ListaEsperaDiagnostico>> GetByEstadoAsync(string estado);
        Task<IEnumerable<ListaEsperaDiagnostico>> GetByPacienteIdAsync(int pacienteId);
        Task<IEnumerable<ListaEsperaDiagnostico>> GetByFisioterapeutaAsignadoIdAsync(int fisioterapeutaId);
    }
}
