using AutoMapper;
using FisioTrackWeb.Application.DTOs.Diagnostico;
using FisioTrackWeb.Domain.Ports;
using DomainDiagnostico = FisioTrackWeb.Domain.Entities.Diagnostico;
using DomainTipoDiagnostico = FisioTrackWeb.Domain.Entities.TipoDiagnostico;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Application.UseCases.Diagnostico
{
    public class CreateDiagnosticoUseCase : ICreateDiagnosticoUseCase
    {
        private readonly IDiagnosticoRepository _repository;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly ICitaRepository _citaRepository;
        private readonly IMapper _mapper;

        public CreateDiagnosticoUseCase(
            IDiagnosticoRepository repository,
            IPacienteRepository pacienteRepository,
            ICitaRepository citaRepository,
            IMapper mapper)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
            _citaRepository = citaRepository;
            _mapper = mapper;
        }

        public async Task<DiagnosticoDto> ExecuteAsync(CreateDiagnosticoDto dto)
        {
            // Validar que el paciente existe
            var paciente = await _pacienteRepository.GetByIdAsync(dto.PacienteId);
            if (paciente == null)
            {
                throw new Exception("Paciente no encontrado");
            }

            // Validar que la cita existe
            var cita = await _citaRepository.GetByIdAsync(dto.CitaId);
            if (cita == null)
            {
                throw new Exception("Cita no encontrada");
            }

            var diagnostico = new DomainDiagnostico
            {
                PacienteId = dto.PacienteId,
                PlanTratamientoId = dto.PlanTratamientoId,
                CitaId = dto.CitaId,
                Tipo = DomainTipoDiagnostico.Presuntivo,
                DescripcionPresuntiva = dto.DescripcionPresuntiva,
                CodigoCIE10 = dto.CodigoCIE10,
                Observaciones = dto.Observaciones,
                FechaRegistro = DateTime.UtcNow,
                EstaActivo = true
            };

            var created = await _repository.AddAsync(diagnostico);
            await _repository.SaveChangesAsync();

            return MapToDto(created, paciente);
        }

        private DiagnosticoDto MapToDto(DomainDiagnostico diagnostico, Paciente paciente)
        {
            return new DiagnosticoDto
            {
                Id = diagnostico.Id,
                PacienteId = diagnostico.PacienteId,
                PacienteNombre = $"{paciente.Primer_Nombre} {paciente.Primer_Apellido}",
                PlanTratamientoId = diagnostico.PlanTratamientoId,
                CitaId = diagnostico.CitaId,
                Tipo = diagnostico.Tipo,
                DescripcionPresuntiva = diagnostico.DescripcionPresuntiva,
                DescripcionConfirmada = diagnostico.DescripcionConfirmada,
                CodigoCIE10 = diagnostico.CodigoCIE10,
                Evidencia = diagnostico.Evidencia,
                TipoExamen = diagnostico.TipoExamen,
                FechaExamen = diagnostico.FechaExamen,
                RutaDocumento = diagnostico.RutaDocumento,
                EstaActivo = diagnostico.EstaActivo,
                FechaRegistro = diagnostico.FechaRegistro,
                FechaConfirmacion = diagnostico.FechaConfirmacion,
                Observaciones = diagnostico.Observaciones
            };
        }
    }

    public class ConfirmarDiagnosticoUseCase : IConfirmarDiagnosticoUseCase
    {
        private readonly IDiagnosticoRepository _repository;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMapper _mapper;

        public ConfirmarDiagnosticoUseCase(
            IDiagnosticoRepository repository,
            IPacienteRepository pacienteRepository,
            IMapper mapper)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
            _mapper = mapper;
        }

        public async Task<DiagnosticoDto> ExecuteAsync(ConfirmarDiagnosticoDto dto)
        {
            var diagnostico = await _repository.GetByIdAsync(dto.DiagnosticoId);
            if (diagnostico == null)
            {
                throw new Exception("Diagnóstico no encontrado");
            }

            // Actualizar con la información de confirmación
            diagnostico.Tipo = DomainTipoDiagnostico.Confirmado;
            diagnostico.DescripcionConfirmada = dto.DescripcionConfirmada;
            diagnostico.CodigoCIE10 = dto.CodigoCIE10;
            diagnostico.Evidencia = dto.Evidencia;
            diagnostico.TipoExamen = dto.TipoExamen;
            diagnostico.FechaExamen = dto.FechaExamen;
            diagnostico.RutaDocumento = dto.RutaDocumento;
            diagnostico.Observaciones = dto.Observaciones;
            diagnostico.FechaConfirmacion = DateTime.UtcNow;

            await _repository.UpdateAsync(diagnostico);
            await _repository.SaveChangesAsync();

            var paciente = await _pacienteRepository.GetByIdAsync(diagnostico.PacienteId);
            
            return new DiagnosticoDto
            {
                Id = diagnostico.Id,
                PacienteId = diagnostico.PacienteId,
                PacienteNombre = paciente != null ? $"{paciente.Primer_Nombre} {paciente.Primer_Apellido}" : null,
                PlanTratamientoId = diagnostico.PlanTratamientoId,
                CitaId = diagnostico.CitaId,
                Tipo = diagnostico.Tipo,
                DescripcionPresuntiva = diagnostico.DescripcionPresuntiva,
                DescripcionConfirmada = diagnostico.DescripcionConfirmada,
                CodigoCIE10 = diagnostico.CodigoCIE10,
                Evidencia = diagnostico.Evidencia,
                TipoExamen = diagnostico.TipoExamen,
                FechaExamen = diagnostico.FechaExamen,
                RutaDocumento = diagnostico.RutaDocumento,
                EstaActivo = diagnostico.EstaActivo,
                FechaRegistro = diagnostico.FechaRegistro,
                FechaConfirmacion = diagnostico.FechaConfirmacion,
                Observaciones = diagnostico.Observaciones
            };
        }
    }

    public class GetDiagnosticosByPacienteUseCase : IGetDiagnosticosByPacienteUseCase
    {
        private readonly IDiagnosticoRepository _repository;
        private readonly IPacienteRepository _pacienteRepository;

        public GetDiagnosticosByPacienteUseCase(
            IDiagnosticoRepository repository,
            IPacienteRepository pacienteRepository)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
        }

        public async Task<IEnumerable<DiagnosticoDto>> ExecuteAsync(int pacienteId)
        {
            var diagnosticos = await _repository.GetByPacienteIdAsync(pacienteId);
            var paciente = await _pacienteRepository.GetByIdAsync(pacienteId);
            var pacienteNombre = paciente != null ? $"{paciente.Primer_Nombre} {paciente.Primer_Apellido}" : null;

            var result = new List<DiagnosticoDto>();
            foreach (var d in diagnosticos)
            {
                result.Add(new DiagnosticoDto
                {
                    Id = d.Id,
                    PacienteId = d.PacienteId,
                    PacienteNombre = pacienteNombre,
                    PlanTratamientoId = d.PlanTratamientoId,
                    CitaId = d.CitaId,
                    Tipo = d.Tipo,
                    DescripcionPresuntiva = d.DescripcionPresuntiva,
                    DescripcionConfirmada = d.DescripcionConfirmada,
                    CodigoCIE10 = d.CodigoCIE10,
                    Evidencia = d.Evidencia,
                    TipoExamen = d.TipoExamen,
                    FechaExamen = d.FechaExamen,
                    RutaDocumento = d.RutaDocumento,
                    EstaActivo = d.EstaActivo,
                    FechaRegistro = d.FechaRegistro,
                    FechaConfirmacion = d.FechaConfirmacion,
                    Observaciones = d.Observaciones
                });
            }

            return result;
        }
    }

    public class GetUltimoDiagnosticoUseCase : IGetUltimoDiagnosticoUseCase
    {
        private readonly IDiagnosticoRepository _repository;
        private readonly IPacienteRepository _pacienteRepository;

        public GetUltimoDiagnosticoUseCase(
            IDiagnosticoRepository repository,
            IPacienteRepository pacienteRepository)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
        }

        public async Task<DiagnosticoDto?> ExecuteAsync(int pacienteId)
        {
            var diagnostico = await _repository.GetUltimoDiagnosticoAsync(pacienteId);
            if (diagnostico == null) return null;

            var paciente = await _pacienteRepository.GetByIdAsync(pacienteId);
            
            return new DiagnosticoDto
            {
                Id = diagnostico.Id,
                PacienteId = diagnostico.PacienteId,
                PacienteNombre = paciente != null ? $"{paciente.Primer_Nombre} {paciente.Primer_Apellido}" : null,
                PlanTratamientoId = diagnostico.PlanTratamientoId,
                CitaId = diagnostico.CitaId,
                Tipo = diagnostico.Tipo,
                DescripcionPresuntiva = diagnostico.DescripcionPresuntiva,
                DescripcionConfirmada = diagnostico.DescripcionConfirmada,
                CodigoCIE10 = diagnostico.CodigoCIE10,
                Evidencia = diagnostico.Evidencia,
                TipoExamen = diagnostico.TipoExamen,
                FechaExamen = diagnostico.FechaExamen,
                RutaDocumento = diagnostico.RutaDocumento,
                EstaActivo = diagnostico.EstaActivo,
                FechaRegistro = diagnostico.FechaRegistro,
                FechaConfirmacion = diagnostico.FechaConfirmacion,
                Observaciones = diagnostico.Observaciones
            };
        }
    }
}
