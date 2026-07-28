namespace FisioTrackWeb.Model
{
    public class TiposTerapia
    {
        public int Id { get; set; }
        public string NombreTerapia { get; set; }
        public string Descripcion { get; set; }
        public TimeSpan Duracion_Estandar { get; set; }
        public string Materiales_Fijos { get; set; }
    }
}
