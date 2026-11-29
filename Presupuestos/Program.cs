using Presupuestos.Controllers;
using Presupuestos.Models;
using Presupuestos.Repositories;
using Presupuestos.Repositories.Memoria;
using Presupuestos.Services;
using Presupuestos.Views;

namespace Presupuestos;

static class Program
{
    // Nombre que aparece en el encabezado del PDF.
    private const string NombreEmpresa = "Salones & Eventos";

    [STAThread]
    static void Main()
    {
        // Errores inesperados (bugs): mensaje genérico. Los de negocio los atrapa cada vista.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += MostrarErrorInesperado;

        ApplicationConfiguration.Initialize();

        // Composition root: único lugar donde se eligen las implementaciones concretas.
        // Repositorios en memoria: un Singleton de MemoriaRepository<T> por entidad.
        IRepository<Presupuesto> presupuestoRepo = MemoriaRepository<Presupuesto>.ObtenerInstancia();
        IRepository<Cliente> clienteRepo = MemoriaRepository<Cliente>.ObtenerInstancia();
        IRepository<Salon> salonRepo = MemoriaRepository<Salon>.ObtenerInstancia();
        IRepository<TipoMenuBase> menuBaseRepo = MemoriaRepository<TipoMenuBase>.ObtenerInstancia();
        IRepository<TipoMenuEspecial> menuEspecialRepo = MemoriaRepository<TipoMenuEspecial>.ObtenerInstancia();

        // Catálogo de ejemplo, una sola vez.
        DatosIniciales.Cargar(salonRepo, menuBaseRepo, menuEspecialRepo);

        // Services: cada uno recibe sus dependencias por constructor.
        ICatalogoService catalogoService = new CatalogoService(salonRepo, menuBaseRepo, menuEspecialRepo);
        string carpetaPdf = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Presupuestos");
        IPdfService pdfService = new PdfService(carpetaPdf, NombreEmpresa);
        IPresupuestoService presupuestoService = new PresupuestoService(
            presupuestoRepo, clienteRepo, salonRepo, menuBaseRepo, menuEspecialRepo, pdfService);

        // Controller: lo único que conoce la vista.
        PresupuestoController controller = new PresupuestoController(presupuestoService, catalogoService);

        // Ventana principal.
        Application.Run(new FrmPresupuesto(controller));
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
