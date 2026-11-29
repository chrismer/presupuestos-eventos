using Npgsql;
using Presupuestos.Data;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Postgres;

public sealed class TipoMenuBasePgRepository : PgRepository<TipoMenuBase>
{
    public TipoMenuBasePgRepository(ConexionDb conexion)
        : base(conexion)
    {
    }

    protected override List<TipoMenuBase> LeerTodas()
    {
        List<TipoMenuBase> menus = new List<TipoMenuBase>();

        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT id, nombre, costo_adulto, costo_nino, ultima_actualizacion FROM tipo_menu_base ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            menus.Add(MapearMenuBase(lector));
        }

        return menus;
    }

    protected override int Insertar(TipoMenuBase m)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO tipo_menu_base (nombre, costo_adulto, costo_nino, ultima_actualizacion) " +
            "VALUES (@nombre, @costo_adulto, @costo_nino, @ultima_actualizacion) RETURNING id", con);
        CargarParametros(comando, m);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    protected override void ActualizarFila(TipoMenuBase m)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "UPDATE tipo_menu_base SET nombre = @nombre, costo_adulto = @costo_adulto, costo_nino = @costo_nino, " +
            "ultima_actualizacion = @ultima_actualizacion WHERE id = @id", con);
        CargarParametros(comando, m);
        comando.Parameters.AddWithValue("id", m.Id);

        comando.ExecuteNonQuery();
    }

    private static void CargarParametros(NpgsqlCommand comando, TipoMenuBase m)
    {
        comando.Parameters.AddWithValue("nombre", m.Nombre);
        comando.Parameters.AddWithValue("costo_adulto", m.CostoUnitarioAdulto);
        comando.Parameters.AddWithValue("costo_nino", m.CostoUnitarioNino);
        comando.Parameters.AddWithValue("ultima_actualizacion", m.UltimaFechaActualizacion);
    }

    private static TipoMenuBase MapearMenuBase(NpgsqlDataReader lector)
    {
        return TipoMenuBase.Reconstruir(
            lector.GetInt32(0),
            lector.GetString(1),
            lector.GetDecimal(2),
            lector.GetDecimal(3),
            lector.GetFieldValue<DateOnly>(4));
    }
}
