using Test.Models;

namespace Test.Data;

public class ReservaRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public ReservaRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<Evento>> ObtenerEventosAsync()
    {
        var eventos = new List<Evento>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT evento_id, nombre, descripcion, fecha, ubicacion
            FROM Eventos
            ORDER BY fecha, nombre;
            """;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            eventos.Add(new Evento
            {
                EventoId = reader.GetInt64(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.GetString(2),
                Fecha = reader.GetDateTime(3),
                Ubicacion = reader.GetString(4)
            });
        }

        return eventos;
    }

    public async Task<List<Cliente>> ObtenerClientesAsync()
    {
        var clientes = new List<Cliente>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT cliente_id, nombre, apellido, email, telefono
            FROM Clientes
            ORDER BY apellido, nombre;
            """;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            clientes.Add(new Cliente
            {
                ClienteId = reader.GetInt64(0),
                Nombre = reader.GetString(1),
                Apellido = reader.GetString(2),
                Email = reader.GetString(3),
                Telefono = reader.GetString(4)
            });
        }

        return clientes;
    }

    public async Task<List<ReservacionDetalle>> ObtenerReservacionesAsync()
    {
        var reservaciones = new List<ReservacionDetalle>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT r.reservacion_id,
                   r.evento_id,
                   e.nombre,
                   r.cliente_id,
                   c.nombre || ' ' || c.apellido,
                   r.fecha_reservacion,
                   r.cantidad_personas
            FROM Reservaciones r
            INNER JOIN Eventos e ON e.evento_id = r.evento_id
            INNER JOIN Clientes c ON c.cliente_id = r.cliente_id
            ORDER BY r.fecha_reservacion DESC, r.reservacion_id DESC;
            """;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            reservaciones.Add(new ReservacionDetalle
            {
                ReservacionId = reader.GetInt64(0),
                EventoId = reader.GetInt64(1),
                EventoNombre = reader.GetString(2),
                ClienteId = reader.GetInt64(3),
                ClienteNombreCompleto = reader.GetString(4),
                FechaReservacion = reader.GetDateTime(5),
                CantidadPersonas = reader.GetInt32(6)
            });
        }

        return reservaciones;
    }

    public async Task InsertarEventoAsync(Evento evento)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Eventos (nombre, descripcion, fecha, ubicacion)
            VALUES ($nombre, $descripcion, $fecha, $ubicacion);
            """;
        command.Parameters.AddWithValue("$nombre", evento.Nombre);
        command.Parameters.AddWithValue("$descripcion", evento.Descripcion);
        command.Parameters.AddWithValue("$fecha", evento.Fecha);
        command.Parameters.AddWithValue("$ubicacion", evento.Ubicacion);

        await command.ExecuteNonQueryAsync();
    }

    public async Task InsertarClienteAsync(Cliente cliente)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Clientes (nombre, apellido, email, telefono)
            VALUES ($nombre, $apellido, $email, $telefono);
            """;
        command.Parameters.AddWithValue("$nombre", cliente.Nombre);
        command.Parameters.AddWithValue("$apellido", cliente.Apellido);
        command.Parameters.AddWithValue("$email", cliente.Email);
        command.Parameters.AddWithValue("$telefono", cliente.Telefono);

        await command.ExecuteNonQueryAsync();
    }

    public async Task InsertarReservacionAsync(long eventoId, long clienteId, int cantidadPersonas)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Reservaciones (evento_id, cliente_id, fecha_reservacion, cantidad_personas)
            VALUES ($eventoId, $clienteId, $fechaReservacion, $cantidadPersonas);
            """;
        command.Parameters.AddWithValue("$eventoId", eventoId);
        command.Parameters.AddWithValue("$clienteId", clienteId);
        command.Parameters.AddWithValue("$fechaReservacion", DateTime.UtcNow);
        command.Parameters.AddWithValue("$cantidadPersonas", cantidadPersonas);

        await command.ExecuteNonQueryAsync();
    }
}
