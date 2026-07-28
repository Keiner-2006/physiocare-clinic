using AutoMapper;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Common;

namespace FisioTrackWeb.Application.UseCases.PlanesTratamiento
{
    public class CreatePlanTratamientoUseCase : ICreatePlanTratamientoUseCase
    {
        private readonly IPlanTratamientoRepository _repository;
        private readonly ITiposTerapiaRepository _tiposTerapiaRepository;
        private readonly IMapper _mapper;
        private readonly IAuditoriaService _auditoriaService;

        public CreatePlanTratamientoUseCase(
            IPlanTratamientoRepository repository, 
            ITiposTerapiaRepository tiposTerapiaRepository,
            IMapper mapper,
            IAuditoriaService auditoriaService)
        {
            _repository = repository;
            _tiposTerapiaRepository = tiposTerapiaRepository;
            _mapper = mapper;
            _auditoriaService = auditoriaService;
        }

        public async Task<PlanTratamientoDto> ExecuteAsync(CreatePlanTratamientoDto dto, int usuarioId)
        {
            var tipoTerapia = await _tiposTerapiaRepository.GetByIdAsync(dto.TiposTerapiaId);
            if (tipoTerapia == null) throw new Exception("Tipo de terapia no encontrado");

            var plan = _mapper.Map<PlanTratamiento>(dto);
            plan.EstadoPlanTratamientoId = 1; // Default
            
            // Asignar el fisioterapeuta responsable desde el token JWT
            plan.FisioterapeutaResponsableId = usuarioId;
            
            // Valores por defecto para los nuevos campos
            plan.PermiteOtrosProfesionales = dto.PermiteOtrosProfesionales;
            plan.EsCasoComplejo = dto.EsCasoComplejo;
            plan.SesionesAntesReevaluacion = dto.SesionesAntesReevaluacion;
            
            // Calcular ProximaReevaluacion si SesionesAntesReevaluacion tiene valor
            if (dto.SesionesAntesReevaluacion.HasValue && dto.SesionesAntesReevaluacion.Value > 0)
            {
                plan.RequiereReevaluacion = true;
                // Por defecto, la primera reevaluación se calcula después de las sesiones especificadas
                plan.ProximaReevaluacion = null; // Se actualizará cuando se completen sesiones
            }
            else
            {
                plan.RequiereReevaluacion = false;
                plan.ProximaReevaluacion = null;
            }
            
            // Inicializar campos de seguimiento
            plan.SesionesRealizadas = 0;
            plan.FechaRealCierre = null;
            
            // Lógica financiera
            plan.ValorTotal = tipoTerapia.CostoBase * dto.SesionesProgramadas;
            plan.SaldoPendiente = plan.ValorTotal;
            plan.EstadoPago = EstadoPago.Pendiente;

            var created = await _repository.AddAsync(plan);
            
            // Registrar auditoría
            if (usuarioId > 0)
            {
                await _auditoriaService.RegistrarAccion("CrearPlan", "PlanTratamiento", created.Id, usuarioId, 
                    $"Plan de tratamiento creado para paciente {created.PacienteId}");
            }
            
            return _mapper.Map<PlanTratamientoDto>(created);
        }
    }

    public class UpdatePlanTratamientoUseCase : IUpdatePlanTratamientoUseCase
    {
        private readonly IPlanTratamientoRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAuditoriaService _auditoriaService;

        public UpdatePlanTratamientoUseCase(
            IPlanTratamientoRepository repository,
            IMapper mapper,
            IAuditoriaService auditoriaService)
        {
            _repository = repository;
            _mapper = mapper;
            _auditoriaService = auditoriaService;
        }

        public async Task<PlanTratamientoDto> ExecuteAsync(UpdatePlanTratamientoDto dto, int usuarioId = 0, bool esCierre = false)
        {
            var plan = await _repository.GetByIdAsync(dto.Id);
            if (plan == null) throw new Exception("Plan de tratamiento no encontrado");

            // Actualizar campos de gestión del plan
            if (dto.PermiteOtrosProfesionales.HasValue)
            {
                plan.PermiteOtrosProfesionales = dto.PermiteOtrosProfesionales.Value;
            }

            if (dto.EsCasoComplejo.HasValue)
            {
                plan.EsCasoComplejo = dto.EsCasoComplejo.Value;
            }

            if (dto.SesionesAntesReevaluacion.HasValue)
            {
                plan.SesionesAntesReevaluacion = dto.SesionesAntesReevaluacion.Value;
                // Actualizar la bandera de requiere reevaluación
                plan.RequiereReevaluacion = dto.SesionesAntesReevaluacion.Value > 0;
            }

            // Manejar el cierre del plan
            if (dto.FechaRealCierre.HasValue)
            {
                plan.FechaRealCierre = dto.FechaRealCierre;
                plan.FechaFinalizacion = dto.FechaRealCierre;
                
                // Cambiar el estado a "Cerrado" (asumiendo que 3 es el estado de cerrado)
                plan.EstadoPlanTratamientoId = 3;
            }

            await _repository.UpdateAsync(plan);
            
            // Registrar auditoría
            if (usuarioId > 0)
            {
                var accion = esCierre ? "CerrarPlan" : "ActualizarPlan";
                var detalle = esCierre ? 
                    $"Plan de tratamiento cerrado el {dto.FechaRealCierre:yyyy-MM-dd}" : 
                    "Plan de tratamiento actualizado";
                await _auditoriaService.RegistrarAccion(accion, "PlanTratamiento", plan.Id, usuarioId, detalle);
            }
            
            return _mapper.Map<PlanTratamientoDto>(plan);
        }
    }

    public class GetPlanesParaReevaluacionUseCase : IGetPlanesParaReevaluacionUseCase
    {
        private readonly IPlanTratamientoRepository _repository;
        private readonly IMapper _mapper;

        public GetPlanesParaReevaluacionUseCase(IPlanTratamientoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanTratamientoDto>> ExecuteAsync()
        {
            var planes = await _repository.GetPlanesParaReevaluacionAsync();
            return _mapper.Map<IEnumerable<PlanTratamientoDto>>(planes);
        }
    }

    public class GetPlanesByFisioterapeutaUseCase : IGetPlanesByFisioterapeutaUseCase
    {
        private readonly IPlanTratamientoRepository _repository;
        private readonly IMapper _mapper;

        public GetPlanesByFisioterapeutaUseCase(IPlanTratamientoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanTratamientoDto>> ExecuteAsync(int fisioterapeutaId)
        {
            var planes = await _repository.GetByFisioterapeutaIdAsync(fisioterapeutaId);
            return _mapper.Map<IEnumerable<PlanTratamientoDto>>(planes);
        }
    }

    public class GetPlanesByPacienteUseCase : IGetPlanesByPacienteUseCase
    {
        private readonly IPlanTratamientoRepository? _repository;
        private readonly IMapper? _mapper;

        public GetPlanesByPacienteUseCase()
        {
            // Parameterless constructor for testing - fields will be null
        }

        public GetPlanesByPacienteUseCase(IPlanTratamientoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanTratamientoDto>> ExecuteAsync(int pacienteId)
        {
            if (_repository == null || _mapper == null)
                throw new InvalidOperationException("Repository or mapper not initialized");
                
            var planes = await _repository.GetByPacienteIdAsync(pacienteId);
            return _mapper.Map<IEnumerable<PlanTratamientoDto>>(planes);
        }
    }
}
