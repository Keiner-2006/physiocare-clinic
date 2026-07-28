using FisioTrackWeb.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Domain.Ports
{
    public interface ITransaccionPagoRepository : IRepository<TransaccionPago>
    {
        Task<IEnumerable<TransaccionPago>> GetByPlanTratamientoIdAsync(int planId);
    }
}
