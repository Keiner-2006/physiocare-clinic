using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IHorarioDisponibilidadRepository : IRepository<Horario_Disponibilidad>
    {
        Task<IEnumerable<Horario_Disponibilidad>> GetByFisioterapeutaIdAsync(int fisioterapeutaId);
        Task<IEnumerable<Horario_Disponibilidad>> GetAllAsync();
    }
}
