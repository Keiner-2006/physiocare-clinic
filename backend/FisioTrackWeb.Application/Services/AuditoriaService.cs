using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports.IRepositories;

namespace FisioTrackWeb.Application.Services
{
    public interface IAuditoriaService
    {
        Task RegistrarAccion(string accion, string modulo, int? registroId, int usuarioId, string? detalle = null);
    }

    public class AuditoriaService : IAuditoriaService
    {
        private readonly ILogAuditoriaRepository _repository;

        public AuditoriaService(ILogAuditoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task RegistrarAccion(string accion, string modulo, int? registroId, int usuarioId, string? detalle = null)
        {
            var log = new LogAuditoria
            {
                Accion = accion,
                Modulo = modulo,
                RegistroId = registroId,
                UsuarioId = usuarioId,
                Fecha = DateTime.UtcNow,
                Detalle = detalle
            };
            await _repository.AddAsync(log);
        }
    }
}
