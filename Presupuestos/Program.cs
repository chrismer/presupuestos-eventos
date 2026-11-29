using Presupuestos.Controllers;
using Presupuestos.Data;
using Presupuestos.Models;
using Presupuestos.Repositories;
using Presupuestos.Repositories.Memoria;
using Presupuestos.Repositories.Postgres;
using Presupuestos.Services;
using Presupuestos.Views;

namespace Presupuestos;

static class Program
{
    // Nombre que aparece en el encabezado del PDF.
    private const string NombreEmpresa = "Salones & Eventos";

    // Variable de entorno con la cadena de conexión de Neon. Nunca va en el código.
    private const string VariableConexion = "NEON_CONNECTION_STRING";

    [STAThread]
    static void Main()
    {
        // Errores inesperados (bugs): mensaje genérico. Los de negocio los atrapa cada vista.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += MostrarErrorInesperado;

        ApplicationConfiguration.Initialize();

        // Composition root: único lugar donde se eligen las implementaciones concretas.
        // Neon si hay cadena y la base responde; si no, memoria.
        ConexionDb? conexion = ConectarNeon();

        IRepository<Presupuesto> presupuestoRepo;
        IRepository<Cliente> clienteRepo;
        IRepository<Salon> salonRepo;
        IRepository<TipoMenuBase> menuBaseRepo;
        IRepository<TipoMenuEspecial> menuEspecialRepo;
        string origenDatos;

        if (conexion != null)
        {
            // Repositorios PostgreSQL: todos con la MISMA ConexionDb. El catálogo ya está en la base (schema.sql).
            clienteRepo = new ClientePgRepository(conexion);
            salonRepo = new SalonPgRepository(conexion);
            menuBaseRepo = new TipoMenuBasePgRepository(conexion);
            menuEspecialRepo = new TipoMenuEspecialPgRepository(conexion);
            presupuestoRepo = new PresupuestoPgRepository(
                conexion, clienteRepo, salonRepo, menuBaseRepo, menuEspecialRepo);
            origenDatos = "Neon";
        }
        else
        {
            // Repositorios en memoria: un Singleton de MemoriaRepository<T> por entidad.
            presupuestoRepo = MemoriaRepository<Presupuesto>.ObtenerInstancia();
            clienteRepo = MemoriaRepository<Cliente>.ObtenerInstancia();
            salonRepo = MemoriaRepository<Salon>.ObtenerInstancia();
            menuBaseRepo = MemoriaRepository<TipoMenuBase>.ObtenerInstancia();
            menuEspecialRepo = MemoriaRepository<TipoMenuEspecial>.ObtenerInstancia();

            // Catálogo de ejemplo, una sola vez.
            DatosIniciales.Cargar(salonRepo, menuBaseRepo, menuEspecialRepo);
            origenDatos = "Memoria";
        }

        // Services: cada uno recibe sus dependencias por constructor.
        ICatalogoService catalogoService = new CatalogoService(salonRepo, menuBaseRepo, menuEspecialRepo);
        string carpetaPdf = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Presupuestos");
        IPdfService pdfService = new PdfService(carpetaPdf, NombreEmpresa);
        IPresupuestoService presupuestoService = new PresupuestoService(
            presupuestoRepo, clienteRepo, salonRepo, menuBaseRepo, menuEspecialRepo, pdfService);

        // Controller: lo único que conoce la vista.
        PresupuestoController controller = new PresupuestoController(presupuestoService, catalogoService);

        // Ventana principal, con el origen de los datos en el título.
        FrmPresupuesto ventana = new FrmPresupuesto(controller);
        ventana.Text += " · " + origenDatos;
        Application.Run(ventana);
    }

    /// <summary>
    /// Devuelve la conexión a Neon si NEON_CONNECTION_STRING tiene valor y la base responde; si no, null.
    /// La cadena nunca se muestra ni se registra: una cadena mal formada puede fallar con un mensaje que
    /// incluye la clave, por eso cualquier fallo muestra sólo un aviso genérico.
    /// </summary>
    private static ConexionDb? ConectarNeon()
    {
        string? cadena = Environment.GetEnvironmentVariable(VariableConexion);
        if (string.IsNullOrWhiteSpace(cadena))
        {
            return null;
        }

        try
        {
            ConexionDb conexion = new ConexionDb(cadena);
            if (conexion.ProbarConexion())
            {
                return conexion;
            }
        }
        catch (Exception)
        {
            // Sin ex.Message a propósito (ver arriba).
        }

        MessageBox.Show(
            "No se pudo conectar a Neon. La aplicación va a usar los datos en memoria.",
            "Base de datos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        return null;
    }

    private static void MostrarErrorInesperado(object sender, ThreadExceptionEventArgs e)
    {
        MessageBox.Show(
            "Ocurrió un error inesperado. Si se repite, reiniciá la aplicación.",
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
