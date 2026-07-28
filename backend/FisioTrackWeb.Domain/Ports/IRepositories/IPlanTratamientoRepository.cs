using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IPlanTratamientoRepository : IRepository<PlanTratamiento>
    {
        Task<IEnumerable<PlanTratamiento>> GetByPacienteIdAsync(int pacienteId);
        
        Task<IEnumerable<PlanTratamiento>> GetPlanesParaReevaluacionAsync();
        
        Task<IEnumerable<PlanTratamiento>> GetByFisioterapeutaIdAsync(int fisioterapeutaId);
    }
}
