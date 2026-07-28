using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public abstract class Persona
    {
        public int Id { get; set; }

        // 🔹 Relación con TipoDocumentoPersona
        public int TipoDocumentoId { get; set; }

        [ForeignKey("TipoDocumentoId")]
        public TipoDocumentoPersona? TipoDocumento { get; set; }

        public string Numero_Documento { get; set; }
        public string Primer_Nombre { get; set; }
        public string Segundo_Nombre { get; set; }
        public string Primer_Apellido { get; set; }
        public string Segundo_Apellido { get; set; }
        public string Telefono { get; set; }

        // 🔹 Relación con Estado_Civil
        public int EstadoCivilId { get; set; }

        [ForeignKey("EstadoCivilId")]
        public Estado_Civil? Estado_Civil { get; set; }

        public int? TipoDeSangreId { get; set; }
        [ForeignKey("TipoDeSangreId")]
        public TipoDeSangre? TipoDeSangre { get; set; }

        public string CorreoElectronico { get; set; }
        public string ContactoEmergencia { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; }

        // 🔹 Relación con Genero
        public int GeneroId { get; set; }

        [ForeignKey("GeneroId")]
        public Genero? Genero { get; set; }

        // Constructor vacío requerido por EF Core
        public Persona() { }

        // Constructor con parámetros
        public Persona(
            int tipoDocumentoId,
            TipoDocumentoPersona tipoDocumento,
            string numero_Documento,
            string primer_Nombre,
            string segundo_Nombre,
            string primer_Apellido,
            string segundo_Apellido,
            string telefono,
            int estadoCivilId,
            Estado_Civil estado_Civil,
            int tipoDeSangreId,
            TipoDeSangre tipoDeSangre,
            string correoElectronico,
            string contactoEmergencia,
            DateTime fechaNacimiento,
            string direccion,
            int generoId,
            Genero genero
        )
        {
            TipoDocumentoId = tipoDocumentoId;
            TipoDocumento = tipoDocumento;
            Numero_Documento = numero_Documento;
            Primer_Nombre = primer_Nombre;
            Segundo_Nombre = segundo_Nombre;
            Primer_Apellido = primer_Apellido;
            Segundo_Apellido = segundo_Apellido;
            Telefono = telefono;
            EstadoCivilId = estadoCivilId;
            TipoDeSangreId = tipoDeSangreId;
            TipoDeSangre = tipoDeSangre;
            Estado_Civil = estado_Civil;
            CorreoElectronico = correoElectronico;
            ContactoEmergencia = contactoEmergencia;
            FechaNacimiento = fechaNacimiento;
            Direccion = direccion;
            GeneroId = generoId;
            Genero = genero;
        }
    }
}
