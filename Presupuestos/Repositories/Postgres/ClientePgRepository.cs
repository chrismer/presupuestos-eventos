using Npgsql;
using Presupuestos.Data;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Postgres;

public sealed class ClientePgRepository : PgRepository<Cliente>
{
    public ClientePgRepository(ConexionDb conexion)
        : base(conexion)
    {
    }

    protected override List<Cliente> LeerTodas()
    {
        List<Cliente> clientes = new List<Cliente>();

        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT id, nombre, apellido, email, telefono FROM cliente ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            clientes.Add(MapearCliente(lector));
        }

        return clientes;
    }

    protected override int Insertar(Cliente c)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO cliente (nombre, apellido, email, telefono) " +
            "VALUES (@nombre, @apellido, @email, @telefono) RETURNING id", con);
        CargarParametros(comando, c);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    protected override void ActualizarFila(Cliente c)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "UPDATE cliente SET nombre = @nombre, apellido = @apellido, email = @email, telefono = @telefono " +
            "WHERE id = @id", con);
        CargarParametros(comando, c);
        comando.Parameters.AddWithValue("id", c.Id);

        comando.ExecuteNonQuery();
    }

    private static void CargarParametros(NpgsqlCommand comando, Cliente c)
    {
        comando.Parameters.AddWithValue("nombre", c.Nombre);
        comando.Parameters.AddWithValue("apellido", c.Apellido);
        comando.Parameters.AddWithValue("email", c.Email);
        // Un teléfono vacío se guarda como "" (la columna es NOT NULL DEFAULT '').
        comando.Parameters.AddWithValue("telefono", c.Telefono ?? string.Empty);
    }

    private static Cliente MapearCliente(NpgsqlDataReader lector)
    {
        Cliente cliente = new Cliente(lector.GetString(1), lector.GetString(2), lector.GetString(3), lector.GetString(4));
        cliente.AsignarId(lector.GetInt32(0));
        return cliente;
    }
}
