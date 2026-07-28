namespace FisioTrackWeb.Application.DTOs.Recursos
{
    public class CreateRecursoTerapiaDto
    {
        public string NombreRecurso { get; set; }
        public string Descripcion { get; set; }
        public int CantidadTotal { get; set; }
        /// <summary>
        /// Tipo de recurso: CONSUMIBLE, EQUIPO, CAMILLA, MAQUINA, MOBILIARIO, INSTRUMENTO, OTRO
        /// </summary>
        public string Tipo { get; set; }
        public string ImageUrl { get; set; }
    }
}
