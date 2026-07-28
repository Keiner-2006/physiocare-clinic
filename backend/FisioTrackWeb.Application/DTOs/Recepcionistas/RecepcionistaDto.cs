using System;
using FisioTrackWeb.Application.DTOs.Catalogos;

namespace FisioTrackWeb.Application.DTOs.Recepcionistas
{
    public class RecepcionistaDto
    {
        public int Id { get; set; }
        public string Numero_Documento { get; set; }
        public string Primer_Nombre { get; set; }
        public string? Segundo_Nombre { get; set; }
        public string Primer_Apellido { get; set; }
        public string? Segundo_Apellido { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Direccion { get; set; }
        public CatalogoDto? Genero { get; set; }
    }
}
