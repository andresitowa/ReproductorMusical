using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Relleno;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas unitarias para el algoritmo iterativo Flood Fill sobre figuras cerradas y límites del lienzo.
    /// </summary>
    public static class PruebasFloodFill
    {
        public static void EjecutarTodas()
        {
            ProbarRellenoRectanguloCerrado();
            ProbarRellenoCirculoYElipse();
            ProbarRellenoPoligonoHexagonal();
            ProbarLimitesLienzoYSemillaInvalida();
            ProbarIdempotenciaColorIgual();
        }

        private static void ProbarRellenoRectanguloCerrado()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(40, 40);
            objLienzo.Limpiar(Color.Black);

            ConstructorPoligonos2D objPoligonos = new ConstructorPoligonos2D();
            AlgoritmoFloodFill objRelleno = new AlgoritmoFloodFill();

            Color clrBorde = Color.White;
            Color clrInterior = Color.RoyalBlue;

            Poligono2D objRect = ConstructorPoligonos2D.CrearRectangulo(10, 10, 12, 12, clrBorde, clrInterior);
            objPoligonos.DibujarPoligono(objLienzo, objRect);

            int intPixelesRellenados = objRelleno.RellenarFiguraCerrada(objLienzo, 15, 15, clrInterior, clrBorde);

            // Interior de un rectángulo de 12x12 con borde de 1px es 10x10 = 100 píxeles
            AsercionesGraficos2D.VerificarIgual(100, intPixelesRellenados, "Píxeles interiores rellenados en rectángulo 12x12");
            AsercionesGraficos2D.VerificarIgual(clrInterior.ToArgb(), objLienzo.ObtenerColorArgb(15, 15), "Centro del rectángulo rellenado");
            AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(10, 10), "Borde preservado");
            AsercionesGraficos2D.VerificarIgual(Color.Black.ToArgb(), objLienzo.ObtenerColorArgb(0, 0), "Exterior sin fuga de relleno");
        }

        private static void ProbarRellenoCirculoYElipse()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(100, 100);
            objLienzo.Limpiar(Color.Black);

            AlgoritmoCirculoPuntoMedio objCirculos = new AlgoritmoCirculoPuntoMedio();
            AlgoritmoElipsePuntoMedio objElipses = new AlgoritmoElipsePuntoMedio();
            AlgoritmoFloodFill objRelleno = new AlgoritmoFloodFill();

            Color clrBorde = Color.Cyan;
            Color clrRellenoCirculo = Color.DarkCyan;
            Color clrRellenoElipse = Color.MediumVioletRed;

            objCirculos.DibujarCirculo(objLienzo, 30, 50, 15, clrBorde);
            int intRellenadosCirculo = objRelleno.RellenarFiguraCerrada(objLienzo, 30, 50, clrRellenoCirculo, clrBorde);

            AsercionesGraficos2D.VerificarVerdadero(intRellenadosCirculo > 500, "Círculo r=15 debe rellenarse internamente");
            AsercionesGraficos2D.VerificarIgual(Color.Black.ToArgb(), objLienzo.ObtenerColorArgb(0, 0), "Exterior intacto tras rellenar círculo");

            objElipses.DibujarElipse(objLienzo, 75, 50, 16, 10, clrBorde);
            int intRellenadosElipse = objRelleno.RellenarFiguraCerrada(objLienzo, 75, 50, clrRellenoElipse, clrBorde);

            AsercionesGraficos2D.VerificarVerdadero(intRellenadosElipse > 350, "Elipse (16,10) debe rellenarse internamente");
            AsercionesGraficos2D.VerificarIgual(Color.Black.ToArgb(), objLienzo.ObtenerColorArgb(99, 99), "Exterior intacto tras rellenar elipse");
        }

        private static void ProbarRellenoPoligonoHexagonal()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(80, 80);
            objLienzo.Limpiar(Color.Black);

            ConstructorPoligonos2D objPoligonos = new ConstructorPoligonos2D();
            AlgoritmoFloodFill objRelleno = new AlgoritmoFloodFill();
            Color clrBorde = Color.Yellow;
            Color clrInterior = Color.DarkOrange;

            Poligono2D objHexagono = ConstructorPoligonos2D.CrearPoligonoRegular(
                new Punto2D(40, 40),
                20f,
                6,
                0f,
                clrBorde,
                clrInterior);

            objPoligonos.DibujarPoligono(objLienzo, objHexagono);
            int intPixeles = objRelleno.RellenarFiguraCerrada(objLienzo, 40, 40, clrInterior, clrBorde);

            AsercionesGraficos2D.VerificarVerdadero(intPixeles > 800, "Hexágono cerrado debe rellenarse sin fugas");
            AsercionesGraficos2D.VerificarIgual(Color.Black.ToArgb(), objLienzo.ObtenerColorArgb(5, 5), "Esquina exterior sin fuga");
        }

        private static void ProbarLimitesLienzoYSemillaInvalida()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(20, 20);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoFloodFill objRelleno = new AlgoritmoFloodFill();

            int intFuera = objRelleno.Rellenar(objLienzo, -1, 5, Color.Red);
            AsercionesGraficos2D.VerificarIgual(0, intFuera, "Semilla fuera del lienzo debe retornar 0");

            // Rellenar todo el lienzo vacío debe detenerse exactamente en 20x20 = 400 píxeles
            int intTotal = objRelleno.Rellenar(objLienzo, 10, 10, Color.Green);
            AsercionesGraficos2D.VerificarIgual(400, intTotal, "Flood Fill debe respetar los límites exactos del lienzo");
        }

        private static void ProbarIdempotenciaColorIgual()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(15, 15);
            objLienzo.Limpiar(Color.Navy);
            AlgoritmoFloodFill objRelleno = new AlgoritmoFloodFill();

            int intSegundaVez = objRelleno.Rellenar(objLienzo, 7, 7, Color.Navy);
            AsercionesGraficos2D.VerificarIgual(0, intSegundaVez, "Rellenar con el mismo color objetivo debe retornar 0");
        }
    }
}
