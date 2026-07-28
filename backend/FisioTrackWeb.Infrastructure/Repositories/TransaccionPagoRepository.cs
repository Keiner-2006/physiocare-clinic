using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class TransaccionPagoRepository : BaseRepository<TransaccionPago>, ITransaccionPagoRepository
    {
        public TransaccionPagoRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TransaccionPago>> GetByPlanTratamientoIdAsync(int planId)
        {
            return await _context.TransaccionesPagos
                .Where(t => t.PlanTratamientoId == planId)
                .OrderByDescending(t => t.FechaPago)
                .ToListAsync();
        }
    }
}
