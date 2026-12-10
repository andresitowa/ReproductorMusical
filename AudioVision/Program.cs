using AudioVision.Vista;

namespace AudioVision
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación AudioVision.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmPrincipal());
        }
    }
}
