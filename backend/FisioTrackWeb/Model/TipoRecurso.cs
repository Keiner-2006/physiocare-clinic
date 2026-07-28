namespace FisioTrackWeb.Model
{
    public enum TipoRecurso
    {
        CONSUMIBLE = 1,      // Materiales de un solo uso (guantes, gel, vendas)
        EQUIPO = 2,          // Equipos genéricos
        CAMILLA = 3,         // Camillas de tratamiento
        MAQUINA = 4,         // Equipos electrónicos (láseres, electroterapia, ultrasonido)
        MOBILIARIO = 5,      // Sillas, mesas, separadores
        INSTRUMENTO = 6,     // Instrumentos pequeños (bandas, pelotas, pesas)
        OTRO = 7             // Para recursos que no encajen en las categorías anteriores
    }
}
