using Npgsql;

namespace Presupuestos.Data;

/// <summary>
/// Abre conexiones a PostgreSQL (Neon). No es Singleton: no guarda estado compartido (sólo la cadena),
/// y Program crea una sola instancia y se la pasa a cada repositorio Pg. Nunca muestra ni registra la cadena.
/// </summary>
public sealed class ConexionDb
{
    private readonly string cadenaConexion;

    /// <summary>
    /// Acepta "Host=...;Database=..." o "postgresql://usuario:clave@host/base". Siempre exige SSL.
    /// </summary>
    public ConexionDb(string cadena)
    {
        if (string.IsNullOrWhiteSpace(cadena))
        {
            throw new ArgumentException("La cadena de conexión es obligatoria.", nameof(cadena));
        }

        NpgsqlConnectionStringBuilder builder = EsUri(cadena)
            ? DesdeUri(cadena.Trim())
            : new NpgsqlConnectionStringBuilder(cadena.Trim());

        builder.SslMode = SslMode.Require;
        cadenaConexion = builder.ConnectionString;
    }

    /// <summary>
    /// Devuelve una conexión NUEVA y abierta. El que la usa la cierra con using; Npgsql reutiliza
    /// las conexiones por dentro (pool), así que abrir una por operación es barato.
    /// </summary>
    public NpgsqlConnection Abrir()
    {
        NpgsqlConnection conexion = new NpgsqlConnection(cadenaConexion);
        conexion.Open();
        return conexion;
    }

    /// <summary>True si la base responde a un SELECT 1. Nunca tira excepción.</summary>
    public bool ProbarConexion()
    {
        try
        {
            using NpgsqlConnection conexion = Abrir();
            using NpgsqlCommand comando = new NpgsqlCommand("SELECT 1", conexion);
            comando.ExecuteScalar();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool EsUri(string cadena)
    {
        string limpia = cadena.Trim();
        return limpia.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
            || limpia.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Convierte postgresql://usuario:clave@host:puerto/base?... al formato de Npgsql.</summary>
    private static NpgsqlConnectionStringBuilder DesdeUri(string cadena)
    {
        Uri uri = new Uri(cadena);
        NpgsqlConnectionStringBuilder builder = new NpgsqlConnectionStringBuilder();

        builder.Host = uri.Host;
        if (uri.Port > 0)
        {
            builder.Port = uri.Port;
        }

        builder.Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));

        string[] credenciales = uri.UserInfo.Split(':', 2);
        builder.Username = Uri.UnescapeDataString(credenciales[0]);
        if (credenciales.Length > 1)
        {
            builder.Password = Uri.UnescapeDataString(credenciales[1]);
        }

        return builder;
    }
}
