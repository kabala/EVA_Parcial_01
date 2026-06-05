namespace Test.Models;

public class ReservacionDetalle
{
    public long ReservacionId { get; set; }

    public long EventoId { get; set; }

    public string EventoNombre { get; set; } = string.Empty;

    public long ClienteId { get; set; }

    public string ClienteNombreCompleto { get; set; } = string.Empty;

    public DateTime FechaReservacion { get; set; }

    public int CantidadPersonas { get; set; }
}
