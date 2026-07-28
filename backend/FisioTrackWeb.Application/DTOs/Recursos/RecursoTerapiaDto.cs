namespace FisioTrackWeb.Application.DTOs.Recursos
{
    public class RecursoTerapiaDto
    {
        public int Id { get; set; }
        public string NombreRecurso { get; set; }
        public string Descripcion { get; set; }
        public int StockActual { get; set; }
        public string Tipo { get; set; }
        public int? CantidadDisponible { get; set; }
        public int? CantidadTotal { get; set; }
        public string ImageUrl { get; set; }
    }
}
