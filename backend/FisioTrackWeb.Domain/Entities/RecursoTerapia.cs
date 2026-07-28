namespace FisioTrackWeb.Domain.Entities
{
    public class RecursoTerapia
    {
        public int Id { get; set; }
        public string imageUrl { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public int CantidadDisponible { get; set; }
        public int CantidadTotal { get; set; }

        // Tipo: 1=CONSUMIBLE, 2=EQUIPO, 3=CAMILLA, 4=MAQUINA, 5=MOBILIARIO, 6=INSTRUMENTO, 7=OTRO
        public int Tipo { get; set; }
    }
}
