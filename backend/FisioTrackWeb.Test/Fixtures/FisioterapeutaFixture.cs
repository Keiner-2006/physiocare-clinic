using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Domain.Entities;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class FisioterapeutaFixture
    {
        // Entidades
        public static Fisioterapeuta CreateFisioterapeuta(
            int id = 1,
            string numeroDocumento = "12345678",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new Fisioterapeuta
            {
                Id = id,
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Primer_Apellido = primerApellido,
                Telefono = "3001234567",
                CorreoElectronico = "juan@fisiotrack.com"
            };
        }

        public static IEnumerable<Fisioterapeuta> CreateMultipleFisioterapeutas()
        {
            return new List<Fisioterapeuta>
            {
                new Fisioterapeuta { Id = 1, Numero_Documento = "12345678", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "3001234567", CorreoElectronico = "juan@fisiotrack.com" },
                new Fisioterapeuta { Id = 2, Numero_Documento = "87654321", Primer_Nombre = "María", Primer_Apellido = "García", Telefono = "3009876543", CorreoElectronico = "maria@fisiotrack.com" }
            };
        }

        // DTOs
        public static FisioterapeutaDto CreateFisioterapeutaDto(
            int id = 1,
            string numeroDocumento = "12345678",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new FisioterapeutaDto
            {
                Id = id,
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Primer_Apellido = primerApellido,
                Telefono = "3001234567",
                CorreoElectronico = "juan@fisiotrack.com"
            };
        }

        public static IEnumerable<FisioterapeutaDto> CreateMultipleFisioterapeutaDtos()
        {
            return new List<FisioterapeutaDto>
            {
                new FisioterapeutaDto { Id = 1, Numero_Documento = "12345678", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "3001234567", CorreoElectronico = "juan@fisiotrack.com" },
                new FisioterapeutaDto { Id = 2, Numero_Documento = "87654321", Primer_Nombre = "María", Primer_Apellido = "García", Telefono = "3009876543", CorreoElectronico = "maria@fisiotrack.com" }
            };
        }

        public static CreateFisioterapeutaDto CreateCreateFisioterapeutaDto(
            string numeroDocumento = "12345678",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Primer_Apellido = primerApellido,
                Telefono = "3001234567",
                EstadoCivilId = 1,
                CorreoElectronico = "juan@fisiotrack.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                GeneroId = 1,
                EspecialidadesIds = new List<int> { 1, 2 }
            };
        }

        // Horario Disponibilidad
        public static HorarioDisponibilidadDto CreateHorarioDisponibilidadDto(
            int id = 1,
            int fisioterapeutaId = 1)
        {
            return new HorarioDisponibilidadDto
            {
                Id = id,
                FisioterapeutaId = fisioterapeutaId,
                NombreFisioterapeuta = "Juan Pérez",
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeSpan(8, 0, 0),
                HoraFin = new TimeSpan(17, 0, 0),
                Disponible = true
            };
        }

        public static CreateHorarioDto CreateCreateHorarioDto(
            int fisioterapeutaId = 1)
        {
            return new CreateHorarioDto
            {
                FisioterapeutaId = fisioterapeutaId,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeSpan(8, 0, 0),
                HoraFin = new TimeSpan(17, 0, 0),
                Disponible = true
            };
        }

        public static IEnumerable<HorarioDisponibilidadDto> CreateMultipleHorarioDisponibilidadDtos()
        {
            return new List<HorarioDisponibilidadDto>
            {
                new HorarioDisponibilidadDto { Id = 1, FisioterapeutaId = 1, NombreFisioterapeuta = "Juan Pérez", DiaSemana = DayOfWeek.Monday, HoraInicio = new TimeSpan(8, 0, 0), HoraFin = new TimeSpan(17, 0, 0), Disponible = true },
                new HorarioDisponibilidadDto { Id = 2, FisioterapeutaId = 1, NombreFisioterapeuta = "Juan Pérez", DiaSemana = DayOfWeek.Tuesday, HoraInicio = new TimeSpan(8, 0, 0), HoraFin = new TimeSpan(17, 0, 0), Disponible = true }
            };
        }
    }
}
