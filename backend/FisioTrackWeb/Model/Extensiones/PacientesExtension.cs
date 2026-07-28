using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Model.Extensiones
{
    public static class PacientesExtension
    {
        public static IQueryable<object> ProyeccionCompletaPacientes(this DbSet<Paciente> pacientes)
        {
            return pacientes.Select(p => new
            {
                p.Id,
                p.Primer_Nombre,
                p.Segundo_Nombre,
                p.Primer_Apellido,
                p.Segundo_Apellido,
                p.Numero_Documento,
                TipoDocumento = p.TipoDocumento.TipoDocumento,
                Genero = p.Genero.Nombre_Genero,
                EstadoCivil = p.Estado_Civil.EstadoCivil,
                TipoDeSangre = p.TipoDeSangre.NombreTipo,
                p.Telefono,
                p.CorreoElectronico,
                p.ContactoEmergencia,
                p.Direccion,
                p.FechaNacimiento
            });
        }
    }
}
