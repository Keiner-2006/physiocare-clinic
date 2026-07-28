using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Model.Extensiones
{
    public static class TerapeutaExtension
    {
        public static IQueryable<object> ProyeccionCompletaTerapeutas(this DbSet<Terapeuta> terapeutas)
        {
            return terapeutas
                 .Include(t => t.Genero)
                 .Include(t => t.TipoDocumento)
                 .Include(t => t.Estado_Civil)
                 .Include(t => t.TipoDeSangre)
                 .Include(t => t.Terapeutas_Especialidades)
                     .ThenInclude(te => te.Especialidad)
                 .Select(t => new
                 {
                     t.Id,
                     t.Primer_Nombre,
                     t.Segundo_Nombre,
                     t.Primer_Apellido,
                     t.Segundo_Apellido,
                     t.Numero_Documento,
                     TipoDocumento = t.TipoDocumento.TipoDocumento,
                     Genero = t.Genero.Nombre_Genero,
                     EstadoCivil = t.Estado_Civil.EstadoCivil,
                     TipoDeSangre = t.TipoDeSangre.NombreTipo,
                     t.Telefono,
                     t.CorreoElectronico,
                     t.ContactoEmergencia,
                     t.Direccion,
                     t.FechaNacimiento,
                     Especialidades = t.Terapeutas_Especialidades
                         .Select(te => te.Especialidad.NombreEspecialidad)
                         .ToList()
                 });
        }
    }
}
