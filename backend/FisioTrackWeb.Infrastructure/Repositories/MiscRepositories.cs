using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Repositories
{
    public class AlergiaRepository : BaseRepository<Alergia>, IAlergiaRepository
    {
        public AlergiaRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class HistorialAlergiasRepository : BaseRepository<Historial_Alergias>, IHistorialAlergiasRepository
    {
        public HistorialAlergiasRepository(FisioTrackDbContext context) : base(context) { }

        public async Task<IEnumerable<Historial_Alergias>> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.HistorialesAlergias
                .Include(h => h.Alergia)
                .Include(h => h.Historial_Estatico_Paciente)
                .Where(h => h.Historial_Estatico_Paciente != null && h.Historial_Estatico_Paciente.PacienteId == pacienteId)
                .ToListAsync();
        }
    }

    public class HistorialEstaticoPacienteRepository : BaseRepository<Historial_Estatico_Paciente>, IHistorialEstaticoPacienteRepository
    {
        public HistorialEstaticoPacienteRepository(FisioTrackDbContext context) : base(context) { }

        public async Task<Historial_Estatico_Paciente?> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.HistorialesEstaticosPacientes
                .FirstOrDefaultAsync(h => h.PacienteId == pacienteId);
        }
    }

    public class RecursoTerapiaRepository : BaseRepository<RecursoTerapia>, IRecursoTerapiaRepository
    {
        public RecursoTerapiaRepository(FisioTrackDbContext context) : base(context) { }

        public async Task<IEnumerable<RecursoTerapia>> GetByTipoAsync(int tipo)
        {
            return await _context.RecursosTerapia
                .Where(r => r.Tipo == tipo)
                .ToListAsync();
        }
    }

    public class PersonaRepository : BaseRepository<Persona>, IPersonaRepository
    {
        public PersonaRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class DocumentosClinicosRepository : BaseRepository<DocumentosClinicosPaciente>, IDocumentosClinicosRepository
    {
        public DocumentosClinicosRepository(FisioTrackDbContext context) : base(context) { }

        public async Task<IEnumerable<DocumentosClinicosPaciente>> GetByPacienteIdAsync(int pacienteId)
        {
            return await _context.DocumentosClinicosPacientes
                .Where(d => d.PacienteId == pacienteId)
                .ToListAsync();
        }

        public async Task<IEnumerable<DocumentosClinicosPaciente>> GetByTipoDocumentoAsync(int tipoDocumentoClinico)
        {
            return await _context.DocumentosClinicosPacientes
                .Where(d => d.TipoDocumentoClinico == tipoDocumentoClinico)
                .ToListAsync();
        }
    }

    public class TiposTerapiaRepository : BaseRepository<TiposTerapia>, ITiposTerapiaRepository
    {
        public TiposTerapiaRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class TiposDocumentoClinicoRepository : BaseRepository<TiposDocumentoClinico>, ITiposDocumentoClinicoRepository
    {
        public TiposDocumentoClinicoRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class GeneroRepository : BaseRepository<Genero>, IGeneroRepository
    {
        public GeneroRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class EstadoCivilRepository : BaseRepository<Estado_Civil>, IEstadoCivilRepository
    {
        public EstadoCivilRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class TipoDeSangreRepository : BaseRepository<TipoDeSangre>, ITipoDeSangreRepository
    {
        public TipoDeSangreRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class TipoDocumentoPersonaRepository : BaseRepository<TipoDocumentoPersona>, ITipoDocumentoPersonaRepository
    {
        public TipoDocumentoPersonaRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class EstadoCitasRepository : BaseRepository<Estado_Citas>, IEstadoCitasRepository
    {
        public EstadoCitasRepository(FisioTrackDbContext context) : base(context) { }
    }

    public class EstadoPlanTratamientoRepository : BaseRepository<Estado_PlanTratamiento>, IEstadoPlanTratamientoRepository
    {
        public EstadoPlanTratamientoRepository(FisioTrackDbContext context) : base(context) { }
    }
}
