using System;

namespace FisioTrackWeb.Model
{
    public class Terapeuta : Persona
    {
        public Terapeuta() { }

        public Terapeuta(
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
        : base(
            tipoDocumentoId,
            tipoDocumento,
            numero_Documento,
            primer_Nombre,
            segundo_Nombre,
            primer_Apellido,
            segundo_Apellido,
            telefono,
            estadoCivilId,
            estado_Civil,
            tipoDeSangreId,
            tipoDeSangre,
            correoElectronico,
            contactoEmergencia,
            fechaNacimiento,
            direccion,
            generoId,
            genero
        )
        {
        }

        public List<Terapeuta_Especialidad> Terapeutas_Especialidades { get; set; } = new List<Terapeuta_Especialidad>();
    }
}
