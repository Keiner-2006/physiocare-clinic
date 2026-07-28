using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public class CreateFisioterapeutaUseCase : ICreateFisioterapeutaUseCase
    {
        private readonly IFisioterapeutaRepository _repository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IHorarioDisponibilidadRepository _horarioRepository;
        private readonly IMapper _mapper;

        public CreateFisioterapeutaUseCase(
            IFisioterapeutaRepository repository,
            IUsuarioRepository usuarioRepository,
            IHorarioDisponibilidadRepository horarioRepository,
            IMapper mapper)
        {
            _repository = repository;
            _usuarioRepository = usuarioRepository;
            _horarioRepository = horarioRepository;
            _mapper = mapper;
        }

        public async Task<FisioterapeutaDto> ExecuteAsync(CreateFisioterapeutaDto dto)
        {
            var fisioterapeuta = new Fisioterapeuta
            {
                TipoDocumentoId = dto.TipoDocumentoId,
                Numero_Documento = dto.Numero_Documento,
                Primer_Nombre = dto.Primer_Nombre,
                Segundo_Nombre = dto.Segundo_Nombre ?? string.Empty,
                Primer_Apellido = dto.Primer_Apellido,
                Segundo_Apellido = dto.Segundo_Apellido ?? string.Empty,
                Telefono = dto.Telefono,
                EstadoCivilId = dto.EstadoCivilId,
                TipoDeSangreId = dto.TipoDeSangreId,
                CorreoElectronico = dto.CorreoElectronico,
                ContactoEmergencia = dto.ContactoEmergencia ?? string.Empty,
                FechaNacimiento = dto.FechaNacimiento,
                Direccion = dto.Direccion ?? string.Empty,
                GeneroId = dto.GeneroId
            };

            // Asociar especialidades
            if (dto.EspecialidadesIds != null && dto.EspecialidadesIds.Count > 0)
            {
                foreach (var especialidadId in dto.EspecialidadesIds)
                {
                    fisioterapeuta.Fisioterapeutas_Especialidades.Add(new Fisioterapeuta_Especialidad
                    {
                        EspecialidadId = especialidadId
                    });
                }
            }

            var result = await _repository.AddAsync(fisioterapeuta);

            // Crear usuario automáticamente para el fisioterapeuta
            // La contraseña inicial será el número de documento
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Numero_Documento);
            var usuario = new Usuario
            {
                Email = dto.CorreoElectronico,
                HashsContraseña = passwordHash,
                RolId = 3, // Rol solicitado: Fisioterapeuta
                PersonaId = result.Id,
                Activo = true
            };
            await _usuarioRepository.AddAsync(usuario);

            // Crear horarios por defecto para el fisioterapeuta
            // Lunes a viernes: 6:00 AM - 5:00 PM (11 horas)
            // Sábado: 6:00 AM - 12:00 PM (6 horas)
            // Domingo: No disponible
            await CrearHorariosPorDefectoAsync(result.Id);

            return _mapper.Map<FisioterapeutaDto>(result);
        }

        /// <summary>
        /// Crea los horarios por defecto para un fisioterapeuta recién creado.
        /// Horario padrão: Lunes-Viernes 6am-5pm, Sábado 6am-12pm
        /// </summary>
        private async Task CrearHorariosPorDefectoAsync(int fisioterapeutaId)
        {
            // Lunes a viernes: 6:00 AM - 5:00 PM
            var horaInicioSemana = TimeSpan.FromHours(6);   // 6:00 AM
            var horaFinSemana = TimeSpan.FromHours(17);      // 5:00 PM

            // Sábado: 6:00 AM - 12:00 PM
            var horaFinSabado = TimeSpan.FromHours(12);      // 12:00 PM

            // Días de lunes a viernes (DayOfWeek.Monday = 1 a Friday = 5)
            for (int dia = 1; dia <= 5; dia++)
            {
                var horario = new Horario_Disponibilidad
                {
                    TerapeutaId = fisioterapeutaId,
                    DiaSemana = (DayOfWeek)dia,
                    HoraInicio = horaInicioSemana,
                    HoraFin = horaFinSemana,
                    Disponible = true
                };
                await _horarioRepository.AddAsync(horario);
            }

            // Sábado (DayOfWeek.Saturday = 6)
            var horarioSabado = new Horario_Disponibilidad
            {
                TerapeutaId = fisioterapeutaId,
                DiaSemana = DayOfWeek.Saturday,
                HoraInicio = horaInicioSemana,
                HoraFin = horaFinSabado,
                Disponible = true
            };
            await _horarioRepository.AddAsync(horarioSabado);

            // Domingo no se crea registro (día de descanso por defecto)
        }
    }
}
