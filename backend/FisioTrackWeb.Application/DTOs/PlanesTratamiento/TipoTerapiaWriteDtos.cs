using System;

namespace FisioTrackWeb.Application.DTOs.PlanesTratamiento
{
    public class CreateTipoTerapiaDto
    {
        public string NombreTerapia { get; set; }
        public string Descripcion { get; set; }
        public TimeSpan Duracion_Estandar { get; set; }
        public string Materiales_Fijos { get; set; }
    }

    public class UpdateTipoTerapiaDto : CreateTipoTerapiaDto
    {
        public int Id { get; set; }
    }
}
