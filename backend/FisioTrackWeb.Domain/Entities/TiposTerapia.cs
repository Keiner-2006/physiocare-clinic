using System;
using FisioTrackWeb.Domain.Common;

namespace FisioTrackWeb.Domain.Entities
{
    public class TiposTerapia : AuditableEntity
    {
        public int Id { get; set; }
        public string NombreTerapia { get; set; }
        public string Descripcion { get; set; }
        public TimeSpan Duracion_Estandar { get; set; }
        public string Materiales_Fijos { get; set; }
        public decimal CostoBase { get; set; }
    }
}
