using System.Text;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Punto de entrada unificado para ejecutar todas las suites de prueba del módulo 2D desde Visual Studio.
    /// </summary>
    public static class EjecutorPruebasGraficos2D
    {
        public static string EjecutarTodas()
        {
            StringBuilder objResumen = new StringBuilder();

            EjecutarSuite("PruebasDda", PruebasDda.EjecutarTodas, objResumen);
            EjecutarSuite("PruebasBresenham", PruebasBresenham.EjecutarTodas, objResumen);
            EjecutarSuite("PruebasCirculosElipses", PruebasCirculosElipses.EjecutarTodas, objResumen);
            EjecutarSuite("PruebasFloodFill", PruebasFloodFill.EjecutarTodas, objResumen);
            EjecutarSuite("PruebasCohenSutherland", PruebasCohenSutherland.EjecutarTodas, objResumen);
            EjecutarSuite("PruebasSutherlandHodgman", PruebasSutherlandHodgman.EjecutarTodas, objResumen);
            EjecutarSuite("PruebasVisualizacion2D", PruebasVisualizacion2D.EjecutarTodas, objResumen);

            return objResumen.ToString();
        }

        private static void EjecutarSuite(string strNombre, Action fnSuite, StringBuilder objResumen)
        {
            fnSuite();
            objResumen.AppendLine($"[OK] {strNombre}");
        }
    }
}
