namespace FisioTrackWeb.Application.DTOs.Citas
{
    public class RecursoPlanificadoDto
    {
        public int Id { get; set; }
        public int RecursoTerapiaId { get; set; }
        public string? NombreRecurso { get; set; }
        public int CantidadPlanificada { get; set; }
        public bool Usado { get; set; }
    }

    public class CreateRecursoPlanificadoDto
    {
        public int RecursoTerapiaId { get; set; }
        public int CantidadPlanificada { get; set; }
    }

    public class UpdateRecursoPlanificadoDto
    {
        public int CantidadPlanificada { get; set; }
        public bool Usado { get; set; }
    }
}
