namespace FisioTrackWeb.Domain.Entities;

public class Sala
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Tipo { get; set; } = null!; // Ejemplo: Terapia Física, Psicología
    public string Estado { get; set; } = "Disponible"; // Disponible, Mantenimiento, etc.
    public string? Ubicacion { get; set; }
    public int Capacidad { get; set; } = 1; // Capacidad máxima de personas

    public ICollection<Sesion>? Sesiones { get; set; }
}