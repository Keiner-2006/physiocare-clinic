using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface ISesionRepository : IRepository<Sesion>
    {
        Task<IEnumerable<Sesion>> GetByPlanTratamientoIdAsync(int planTratamientoId);
        bool IsSalaAvailable(int salaId, DateTime fecha);
        
        // Métodos para validación de disponibilidad
        bool EstaFisioterapeutaDisponible(int fisioterapeutaId, DateTime fecha, int duracionMinutos);
        bool EstaSalaDisponible(int salaId, DateTime fecha, int duracionMinutos);
    }
}
