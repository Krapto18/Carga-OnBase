using Carga_OnBase.Controller;
using Carga_OnBase.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Carga_OnBase
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Crear la vista
                var mainForm = new MainCargaOnBase();

                // Crear el controlador
                var controller = new FechaCargaOnBaseController(mainForm);

                // Inicializar la vista
                controller.InicializarVista();

                // Ejecutar la aplicación
                Application.Run(mainForm);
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