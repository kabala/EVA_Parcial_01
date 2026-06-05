namespace Test.Models;

public class Evento
{
    public long EventoId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public string Ubicacion { get; set; } = string.Empty;
}
