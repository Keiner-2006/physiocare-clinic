using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.DTOs.Recepcionistas;
using FisioTrackWeb.Domain.Entities;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class RecepcionistaFixture
    {
        public static Recepcionista CreateValidRecepcionista()
        {
            return new Recepcionista(
                tipoDocumentoId: 1,
                tipoDocumento: new TipoDocumentoPersona { Id = 1, TipoDocumento = "Cédula" },
                numero_Documento: "123456789",
                primer_Nombre: "Juana",
                segundo_Nombre: "María",
                primer_Apellido: "Pérez",
                segundo_Apellido: "Gómez",
                telefono: "3001234567",
                estadoCivilId: 1,
                estado_Civil: new Estado_Civil { Id = 1, EstadoCivil = "Soltero" },
                tipoDeSangreId: 1,
                tipoDeSangre: new TipoDeSangre { Id = 1, NombreTipo = "O+" },
                correoElectronico: "juana.perez@test.com",
                contactoEmergencia: "3201234567",
                fechaNacimiento: new DateTime(1990, 05, 10),
                direccion: "Calle 123",
                generoId: 1,
                genero: new Genero { Id = 1, Nombre_Genero = "Femenino" }
            )
            {
                Id = 1
            };
        }

        public static CreateRecepcionistaDto CreateValidCreateRecepcionistaDto()
        {
            return new CreateRecepcionistaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juana",
                Segundo_Nombre = "María",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "Gómez",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                CorreoElectronico = "juana.perez@test.com",
                ContactoEmergencia = "3201234567",
                FechaNacimiento = new DateTime(1990, 05, 10),
                Direccion = "Calle 123",
                GeneroId = 1,
                RolId = 4
            };
        }

        public static UpdateRecepcionistaDto CreateValidUpdateRecepcionistaDto()
        {
            return new UpdateRecepcionistaDto
            {
                Id = 1,
                TipoDocumentoId = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juana",
                Segundo_Nombre = "María",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "Gómez",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                CorreoElectronico = "juana.perez@test.com",
                ContactoEmergencia = "3201234567",
                FechaNacimiento = new DateTime(1990, 05, 10),
                Direccion = "Calle 123",
                GeneroId = 1,
                RolId = 4
            };
        }

        public static RecepcionistaDto CreateValidRecepcionistaDto()
        {
            return new RecepcionistaDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juana",
                Segundo_Nombre = "María",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "Gómez",
                Telefono = "3001234567",
                CorreoElectronico = "juana.perez@test.com",
                FechaNacimiento = new DateTime(1990, 05, 10),
                Direccion = "Calle 123",
                Genero = new CatalogoDto { Id = 1, Nombre = "Femenino" }
            };
        }

        public static List<Recepcionista> CreateValidRecepcionistaList()
        {
            return new List<Recepcionista> { CreateValidRecepcionista() };
        }
    }
}
