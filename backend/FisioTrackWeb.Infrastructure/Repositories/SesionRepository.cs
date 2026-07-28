using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class SesionRepository : BaseRepository<Sesion>, ISesionRepository
    {
        public SesionRepository(FisioTrackDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Sesion>> GetByPlanTratamientoIdAsync(int planTratamientoId)
        {
            return await _context.Sesiones
                .Where(s => s.PlanTratamientoId == planTratamientoId)
                .Include(s => s.Cita)
                .Include(s => s.Fisioterapeuta)
                .ToListAsync();
        }

        public async Task<Sesion> GetByIdWithRecursosAsync(int id)
        {
            return await _context.Sesiones
                .Include(s => s.RecursosUtilizados)
                    .ThenInclude(r => r.RecursoTerapia)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public bool IsSalaAvailable(int salaId, DateTime fecha)
        {
            bool occupiedBySesion = _context.Sesiones.Any(s => s.SalaId == salaId && s.FechaHora == fecha);
            bool occupiedByCita = _context.Citas.Any(c => c.SalaId == salaId && 
                ((c.FechaHoraInicio <= fecha && c.FechaHoraFin > fecha) || 
                 (c.FechaHoraInicio.Date == fecha.Date && c.TipoCitaId == 1))); // Simple check for now
            
            return !occupiedBySesion && !occupiedByCita;
        }

        public bool EstaFisioterapeutaDisponible(int fisioterapeutaId, DateTime fecha, int duracionMinutos)
        {
            var fechaFin = fecha.AddMinutes(duracionMinutos);
            
            // Verificar si hay sesiones del fisioterapeuta que se solapen
            bool tieneSesionSolapada = _context.Sesiones
                .Any(s => s.TerapeutaId == fisioterapeutaId &&
                          s.Estado != Domain.Enums.EstadoSesion.Cancelada &&
                          ((s.FechaHora <= fecha && s.FechaHora.AddMinutes(60) > fecha) ||  // La nueva sesión empieza durante una existente
                           (s.FechaHora < fechaFin && s.FechaHora.AddMinutes(60) >= fechaFin) ||  // La nueva sesión termina durante una existente
                           (s.FechaHora >= fecha && s.FechaHora.AddMinutes(60) <= fechaFin))); // La nueva sesión contiene a la existente

            // Verificar si hay citas del fisioterapeuta que se solapen
            bool tieneCitaSolapada = _context.Citas
                .Any(c => c.FisioterapeutaId == fisioterapeutaId &&
                          ((c.FechaHoraInicio <= fecha && c.FechaHoraFin > fecha) ||
                           (c.FechaHoraInicio < fechaFin && c.FechaHoraFin >= fechaFin) ||
                           (c.FechaHoraInicio >= fecha && c.FechaHoraFin <= fechaFin)));

            return !tieneSesionSolapada && !tieneCitaSolapada;
        }

        public bool EstaSalaDisponible(int salaId, DateTime fecha, int duracionMinutos)
        {
            var fechaFin = fecha.AddMinutes(duracionMinutos);
            
            // Verificar si la sala existe y está disponible
            var sala = _context.Salas.FirstOrDefault(s => s.Id == salaId);
            if (sala == null)
            {
                return false;
            }

            // Verificar estado de la sala
            if (sala.Estado != "Disponible")
            {
                return false;
            }

            // Verificar si hay sesiones que se solapen en la sala
            bool tieneSesionSolapada = _context.Sesiones
                .Any(s => s.SalaId == salaId &&
                          s.Estado != Domain.Enums.EstadoSesion.Cancelada &&
                          ((s.FechaHora <= fecha && s.FechaHora.AddMinutes(60) > fecha) ||
                           (s.FechaHora < fechaFin && s.FechaHora.AddMinutes(60) >= fechaFin) ||
                           (s.FechaHora >= fecha && s.FechaHora.AddMinutes(60) <= fechaFin)));

            // Verificar si hay citas que se solapen en la sala
            bool tieneCitaSolapada = _context.Citas
                .Any(c => c.SalaId == salaId &&
                          ((c.FechaHoraInicio <= fecha && c.FechaHoraFin > fecha) ||
                           (c.FechaHoraInicio < fechaFin && c.FechaHoraFin >= fechaFin) ||
                           (c.FechaHoraInicio >= fecha && c.FechaHoraFin <= fechaFin)));

            return !tieneSesionSolapada && !tieneCitaSolapada;
        }
    }
}
