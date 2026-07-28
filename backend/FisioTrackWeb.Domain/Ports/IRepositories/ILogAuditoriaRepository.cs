using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports.IRepositories
{
    public interface ILogAuditoriaRepository : IRepository<LogAuditoria>
    {
        Task<IEnumerable<LogAuditoria>> GetByModuloAsync(string modulo);
        Task<IEnumerable<LogAuditoria>> GetByUsuarioAsync(int usuarioId);
        Task<IEnumerable<LogAuditoria>> GetByRegistroAsync(string modulo, int registroId);
    }
}
