using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IDocumentosClinicosRepository : IRepository<DocumentosClinicosPaciente>
    {
        Task<IEnumerable<DocumentosClinicosPaciente>> GetByPacienteIdAsync(int pacienteId);
        Task<IEnumerable<DocumentosClinicosPaciente>> GetByTipoDocumentoAsync(int tipoDocumentoClinico);
    }
}
