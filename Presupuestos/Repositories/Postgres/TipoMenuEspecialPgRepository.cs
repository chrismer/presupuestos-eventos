using Npgsql;
using Presupuestos.Data;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Postgres;

public sealed class TipoMenuEspecialPgRepository : PgRepository<TipoMenuEspecial>
{
    public TipoMenuEspecialPgRepository(ConexionDb conexion)
        : base(conexion)
    {
    }

    protected override List<TipoMenuEspecial> LeerTodas()
    {
        List<TipoMenuEspecial> menus = new List<TipoMenuEspecial>();

        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT id, nombre, costo_adulto, costo_nino FROM tipo_menu_especial ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            menus.Add(MapearMenuEspecial(lector));
        }

        return menus;
    }

    protected override int Insertar(TipoMenuEspecial m)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO tipo_menu_especial (nombre, costo_adulto, costo_nino) " +
            "VALUES (@nombre, @costo_adulto, @costo_nino) RETURNING id", con);
        CargarParametros(comando, m);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    protected override void ActualizarFila(TipoMenuEspecial m)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "UPDATE tipo_menu_especial SET nombre = @nombre, costo_adulto = @costo_adulto, costo_nino = @costo_nino " +
            "WHERE id = @id", con);
        CargarParametros(comando, m);
        comando.Parameters.AddWithValue("id", m.Id);

        comando.ExecuteNonQuery();
    }

    private static void CargarParametros(NpgsqlCommand comando, TipoMenuEspecial m)
    {
        comando.Parameters.AddWithValue("nombre", m.Nombre);
        comando.Parameters.AddWithValue("costo_adulto", m.CostoUnitarioAdulto);
        comando.Parameters.AddWithValue("costo_nino", m.CostoUnitarioNino);
    }

    private static TipoMenuEspecial MapearMenuEspecial(NpgsqlDataReader lector)
    {
        TipoMenuEspecial menu = new TipoMenuEspecial(lector.GetString(1), lector.GetDecimal(2), lector.GetDecimal(3));
        menu.AsignarId(lector.GetInt32(0));
        return menu;
    }
}
