using Carga_OnBase.Controller;
using Carga_OnBase.View;
using System;
using System.Windows.Forms;

namespace Carga_OnBase
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (args.Length > 0 && args[0].ToLower() == "auto")
                {
                    // ⚡ MODO AUTOMÁTICO ⚡
                    var dummyForm = new MainCargaOnBase();
                    var controller = new FechaCargaOnBaseController(dummyForm);
                    controller.InicializarVista();

                    // Simulamos el botón Iniciar automáticamente
                    controller.EjecutarProcesoPrincipal();

                    // Terminar sin mostrar interfaz
                    return;
                }
                else
                {
                    // 🖱️ MODO MANUAL 🖱️
                    var mainForm = new MainCargaOnBase();
                    var controller = new FechaCargaOnBaseController(mainForm);
                    controller.InicializarVista();
                    Application.Run(mainForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error crítico al iniciar la aplicación:\n\n{ex.Message}",
                    "Error de aplicación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}