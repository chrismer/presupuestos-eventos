using Npgsql;
using Presupuestos.Data;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Postgres;

public sealed class SalonPgRepository : PgRepository<Salon>
{
    public SalonPgRepository(ConexionDb conexion)
        : base(conexion)
    {
    }

    protected override List<Salon> LeerTodas()
    {
        List<Salon> salones = new List<Salon>();

        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT id, nombre, costo_base, capacidad_maxima FROM salon ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            salones.Add(MapearSalon(lector));
        }

        return salones;
    }

    protected override int Insertar(Salon s)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO salon (nombre, costo_base, capacidad_maxima) " +
            "VALUES (@nombre, @costo_base, @capacidad_maxima) RETURNING id", con);
        CargarParametros(comando, s);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    protected override void ActualizarFila(Salon s)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "UPDATE salon SET nombre = @nombre, costo_base = @costo_base, capacidad_maxima = @capacidad_maxima " +
            "WHERE id = @id", con);
        CargarParametros(comando, s);
        comando.Parameters.AddWithValue("id", s.Id);

        comando.ExecuteNonQuery();
    }

    private static void CargarParametros(NpgsqlCommand comando, Salon s)
    {
        comando.Parameters.AddWithValue("nombre", s.Nombre);
        comando.Parameters.AddWithValue("costo_base", s.CostoBase);
        comando.Parameters.AddWithValue("capacidad_maxima", s.CapacidadMaxima);
    }

    private static Salon MapearSalon(NpgsqlDataReader lector)
    {
        Salon salon = new Salon(lector.GetString(1), lector.GetDecimal(2), lector.GetInt32(3));
        salon.AsignarId(lector.GetInt32(0));
        return salon;
    }
}
