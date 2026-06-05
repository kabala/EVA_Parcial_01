using System.ComponentModel.DataAnnotations;
using Test.Models;

namespace Test.ViewModels;

public class SistemaReservacionViewModel
{
    public List<Evento> Eventos { get; set; } = [];

    public List<Cliente> Clientes { get; set; } = [];

    public List<ReservacionDetalle> Reservaciones { get; set; } = [];

    public CrearEventoInput NuevoEvento { get; set; } = new();

    public CrearClienteInput NuevoCliente { get; set; } = new();

    public CrearReservacionInput NuevaReservacion { get; set; } = new();

    public string? MensajeExito { get; set; }

    public string? MensajeError { get; set; }
}

public class CrearEventoInput
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime? Fecha { get; set; }

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    public string Ubicacion { get; set; } = string.Empty;
}

public class CrearClienteInput
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    public string Telefono { get; set; } = string.Empty;
}

public class CrearReservacionInput
{
    [Range(1, long.MaxValue, ErrorMessage = "Selecciona un evento.")]
    public long EventoId { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Selecciona un cliente.")]
    public long ClienteId { get; set; }

    [Range(1, 100, ErrorMessage = "La cantidad debe ser entre 1 y 100.")]
    public int CantidadPersonas { get; set; } = 1;
}
