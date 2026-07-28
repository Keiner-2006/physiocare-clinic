using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class RecursoTerapia
    {
        public int Id { get; set; }
        public string imageUrl { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public int CantidadDisponible { get; set; }
        public int CantidadTotal { get; set; }

        [Column(TypeName = "int")]
        public TipoRecurso Tipo { get; set; }
    }
}
