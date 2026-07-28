using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface ICitaRepository : IRepository<Cita>
    {
        Task<IEnumerable<Cita>> GetByPacienteIdAsync(int pacienteId);
        Task<IEnumerable<Cita>> GetByFisioterapeutaIdAsync(int fisioterapeutaId);
        Task<IEnumerable<Cita>> GetByDateRangeAsync(DateTimeOffset startDate, DateTimeOffset endDate);
        Task<Cita> GetByIdWithDetailsAsync(int id);
    }
}
