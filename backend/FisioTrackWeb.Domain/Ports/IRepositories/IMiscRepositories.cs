using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Domain.Ports
{
    public interface IAlergiaRepository : IRepository<Alergia> { }
    public interface IHistorialAlergiasRepository : IRepository<Historial_Alergias>
    {
        Task<IEnumerable<Historial_Alergias>> GetByPacienteIdAsync(int pacienteId);
    }
    public interface IHistorialEstaticoPacienteRepository : IRepository<Historial_Estatico_Paciente>
    {
        Task<Historial_Estatico_Paciente?> GetByPacienteIdAsync(int pacienteId);
    }
    public interface IRecursoTerapiaRepository : IRepository<RecursoTerapia> 
    {
        Task<IEnumerable<RecursoTerapia>> GetByTipoAsync(int tipo);
    }
    public interface IPersonaRepository : IRepository<Persona> { }
    public interface ITiposTerapiaRepository : IRepository<TiposTerapia> { }
    public interface ITiposDocumentoClinicoRepository : IRepository<TiposDocumentoClinico> { }
    public interface IGeneroRepository : IRepository<Genero> { }
    public interface IEstadoCivilRepository : IRepository<Estado_Civil> { }
    public interface ITipoDeSangreRepository : IRepository<TipoDeSangre> { }
    public interface ITipoDocumentoPersonaRepository : IRepository<TipoDocumentoPersona> { }
    public interface IEstadoCitasRepository : IRepository<Estado_Citas> { }
    public interface IEstadoPlanTratamientoRepository : IRepository<Estado_PlanTratamiento> { }
}
