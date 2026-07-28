using AutoMapper;
using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Application.Ports.IServices;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Enums;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Sesiones
{
    public class CreateSesionUseCase : ICreateSesionUseCase
    {
        private readonly ISesionRepository _repository;
        private readonly IMapper _mapper;
        private readonly IValidacionAgendaService _validacionService;

        public CreateSesionUseCase(
            ISesionRepository repository, 
            IMapper mapper,
            IValidacionAgendaService validacionService)
        {
            _repository = repository;
            _mapper = mapper;
            _validacionService = validacionService;
        }

        public async Task<SesionDto> ExecuteAsync(CreateSesionDto dto)
        {
            // Validar disponibilidad del fisioterapeuta y la sala
            var resultadoValidacion = await _validacionService.ValidarDisponibilidad(
                dto.FisioterapeutaId,
                dto.SalaId,
                dto.Fecha,
                60); // Duración por defecto de 60 minutos

            if (!resultadoValidacion.EsValido)
            {
                throw new InvalidOperationException(resultadoValidacion.MensajeError);
            }

            var sesion = _mapper.Map<Sesion>(dto);
            sesion.Realizada = false;
            sesion.Estado = EstadoSesion.Programada;
            var created = await _repository.AddAsync(sesion);
            return _mapper.Map<SesionDto>(created);
        }
    }

    public class GetSesionesByPlanUseCase : IGetSesionesByPlanUseCase
    {
        private readonly ISesionRepository _repository;
        private readonly IMapper _mapper;

        public GetSesionesByPlanUseCase(ISesionRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SesionDto>> ExecuteAsync(int planId)
        {
            var sesiones = await _repository.GetByPlanTratamientoIdAsync(planId);
            return _mapper.Map<IEnumerable<SesionDto>>(sesiones);
        }
    }

    public class UpdateSesionUseCase : IUpdateSesionUseCase
    {
        private readonly ISesionRepository _repository;
        private readonly IMapper _mapper;

        public UpdateSesionUseCase(ISesionRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<SesionDto> ExecuteAsync(UpdateSesionDto dto)
        {
            var sesion = await _repository.GetByIdAsync(dto.Id);
            if (sesion == null)
            {
                throw new InvalidOperationException($"Sesión con ID {dto.Id} no encontrada");
            }

            // Actualizar los campos de la sesión
            sesion.NotasSesion = dto.NotasSesion;
            sesion.ProgresoRealizado = dto.ProgresoRealizado;
            sesion.Recomendaciones = dto.Recomendaciones;
            sesion.EvolucionPaciente = dto.EvolucionPaciente;
            sesion.CodigoProcedimiento = dto.CodigoProcedimiento;
            sesion.CodigoDiagnostico = dto.CodigoDiagnostico;
            sesion.MotivoNoAsistencia = dto.MotivoNoAsistencia;

            await _repository.UpdateAsync(sesion);
            await _repository.SaveChangesAsync();

            return _mapper.Map<SesionDto>(sesion);
        }
    }

    public class FinalizarSesionUseCase : IFinalizarSesionUseCase
    {
        private readonly ISesionRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAuditoriaService _auditoriaService;

        public FinalizarSesionUseCase(ISesionRepository repository, IMapper mapper, IAuditoriaService auditoriaService)
        {
            _repository = repository;
            _mapper = mapper;
            _auditoriaService = auditoriaService;
        }

        public async Task<SesionDto> ExecuteAsync(int sesionId, FinalizarSesionDto dto, int usuarioId = 0)
        {
            var sesion = await _repository.GetByIdAsync(sesionId);
            if (sesion == null)
            {
                throw new InvalidOperationException($"Sesión con ID {sesionId} no encontrada");
            }

            // Actualizar los campos de la sesión
            sesion.NotasSesion = dto.NotasSesion;
            sesion.ProgresoRealizado = dto.ProgresoRealizado;
            sesion.Recomendaciones = dto.Recomendaciones;
            sesion.EvolucionPaciente = dto.EvolucionPaciente;
            sesion.CodigoProcedimiento = dto.CodigoProcedimiento;
            sesion.CodigoDiagnostico = dto.CodigoDiagnostico;
            sesion.Realizada = dto.Realizada;

            // Actualizar campos de seguimiento
            sesion.FechaHoraReal = DateTime.UtcNow;
            sesion.FechaHoraAtencion = DateTime.UtcNow;

            // Actualizar estado según si fue realizada
            bool esCancelada = false;
            if (dto.Realizada)
            {
                sesion.Estado = EstadoSesion.Completada;
            }
            else
            {
                sesion.Estado = EstadoSesion.NoAsistio;
                esCancelada = true;
            }

            await _repository.UpdateAsync(sesion);
            await _repository.SaveChangesAsync();

            // Registrar auditoría
            if (usuarioId > 0 && esCancelada)
            {
                await _auditoriaService.RegistrarAccion("CancelarSesion", "Sesion", sesion.Id, usuarioId, 
                    "Sesión cancelada/marcada como no asistida");
            }

            return _mapper.Map<SesionDto>(sesion);
        }
    }
}
