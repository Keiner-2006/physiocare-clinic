using AutoMapper;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IServices;

namespace FisioTrackWeb.Application.UseCases.Citas
{
    public class CreateCitaUseCase : ICreateCitaUseCase
    {
        private readonly ICitaRepository _citaRepository;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IFisioterapeutaRepository _fisioterapeutaRepository;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public CreateCitaUseCase(
            ICitaRepository citaRepository,
            IPacienteRepository pacienteRepository,
            IFisioterapeutaRepository fisioterapeutaRepository,
            IEmailService emailService,
            INotificationService notificationService,
            IMapper mapper)
        {
            _citaRepository = citaRepository;
            _pacienteRepository = pacienteRepository;
            _fisioterapeutaRepository = fisioterapeutaRepository;
            _emailService = emailService;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<CitaDto> ExecuteAsync(CreateCitaDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.FechaHoraInicio < DateTimeOffset.Now)
                throw new InvalidOperationException("No se puede crear una cita en el pasado.");

            // Validar que el paciente existe
            var paciente = await _pacienteRepository.GetByIdAsync(dto.PacienteId);
            if (paciente == null)
                throw new InvalidOperationException("El paciente no existe.");

            // Validar que el fisioterapeuta existe
            var fisioterapeuta = await _fisioterapeutaRepository.GetByIdAsync(dto.FisioterapeutaId);
            if (fisioterapeuta == null)
                throw new InvalidOperationException("El fisioterapeuta no existe.");

            var cita = _mapper.Map<Cita>(dto);
            var createdCita = await _citaRepository.AddAsync(cita);

            string? nombreFisioterapeuta = null;

            try
            {
                if (fisioterapeuta != null)
                {
                    nombreFisioterapeuta = $"{fisioterapeuta.Primer_Nombre} {fisioterapeuta.Primer_Apellido}";
                }
                
                if (paciente != null && !string.IsNullOrWhiteSpace(paciente.CorreoElectronico))
                {
                    _emailService.SendAppointmentEmail(
                        paciente.CorreoElectronico,
                        createdCita.Id,
                        paciente.Primer_Nombre ?? "Paciente",
                        createdCita.FechaHoraInicio.DateTime,
                        nombreFisioterapeuta,
                        createdCita.Notas);
                }
            }
            catch
            {
                // No bloquear creación por fallo de email
            }

            try
            {
                var message = $"Se ha agendado una nueva cita para el {createdCita.FechaHoraInicio:dd/MM/yyyy HH:mm}";
                await _notificationService.NotifyNewAppointmentAsync(message);
                
                if (paciente != null && !string.IsNullOrWhiteSpace(paciente.CorreoElectronico))
                {
                    await _notificationService.NotifyUserAsync(paciente.CorreoElectronico, message);
                }
                if (fisioterapeuta != null && !string.IsNullOrWhiteSpace(fisioterapeuta.CorreoElectronico))
                {
                    await _notificationService.NotifyUserAsync(fisioterapeuta.CorreoElectronico, message);
                }
            }
            catch
            {
                // No bloquear creación por fallo de notificación
            }

            return _mapper.Map<CitaDto>(createdCita);
        }
    }
}
