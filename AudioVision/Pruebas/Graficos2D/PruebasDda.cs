using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas unitarias de rasterización para el algoritmo DDA.
    /// </summary>
    public static class PruebasDda
    {
        public static void EjecutarTodas()
        {
            ProbarLineaHorizontal();
            ProbarLineaVertical();
            ProbarPendientesPositivasYNegativas();
            ProbarSegmentoDegenerado();
            ProbarLimitesFueraDeLienzo();
            ProbarPolilinea();
        }

        private static void ProbarLineaHorizontal()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(50, 50);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoDda objDda = new AlgoritmoDda();
            Color clrLinea = Color.Cyan;

            int intDibujados = objDda.DibujarLinea(objLienzo, 10, 20, 30, 20, clrLinea);

            AsercionesGraficos2D.VerificarIgual(21, intDibujados, "Cantidad de píxeles en línea horizontal DDA");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(10, 20), "Punto inicial horizontal");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(20, 20), "Punto medio horizontal");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(30, 20), "Punto final horizontal");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObjBitmap.GetPixel(15, 20).ToArgb(), "Sincronización con Bitmap en DDA");
        }

        private static void ProbarLineaVertical()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(50, 50);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoDda objDda = new AlgoritmoDda();
            Color clrLinea = Color.Magenta;

            int intDibujados = objDda.DibujarLinea(objLienzo, 15, 5, 15, 25, clrLinea);

            AsercionesGraficos2D.VerificarIgual(21, intDibujados, "Cantidad de píxeles en línea vertical DDA");
            for (int intY = 5; intY <= 25; intY++)
            {
                AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(15, intY), $"Píxel vertical (15, {intY})");
            }
        }

        private static void ProbarPendientesPositivasYNegativas()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(80, 80);
            AlgoritmoDda objDda = new AlgoritmoDda();
            Color clrLinea = Color.Lime;

            // Pendiente positiva suave (0 < m < 1)
            objLienzo.Limpiar(Color.Black);
            int intSuave = objDda.DibujarLinea(objLienzo, 5, 5, 25, 15, clrLinea);
            AsercionesGraficos2D.VerificarIgual(21, intSuave, "Pendiente positiva suave DDA");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(5, 5), "Inicio pendiente suave");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(25, 15), "Fin pendiente suave");

            // Pendiente positiva pronunciada (m > 1)
            objLienzo.Limpiar(Color.Black);
            int intPronunciada = objDda.DibujarLinea(objLienzo, 10, 10, 20, 40, clrLinea);
            AsercionesGraficos2D.VerificarIgual(31, intPronunciada, "Pendiente positiva pronunciada DDA");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(10, 10), "Inicio pendiente pronunciada");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(20, 40), "Fin pendiente pronunciada");

            // Pendiente negativa inversa (x1 < x0)
            objLienzo.Limpiar(Color.Black);
            int intNegativa = objDda.DibujarLinea(objLienzo, 40, 10, 10, 25, clrLinea);
            AsercionesGraficos2D.VerificarIgual(31, intNegativa, "Pendiente negativa inversa DDA");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(40, 10), "Inicio pendiente negativa");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(10, 25), "Fin pendiente negativa");
        }

        private static void ProbarSegmentoDegenerado()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(30, 30);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoDda objDda = new AlgoritmoDda();
            Color clrPunto = Color.Yellow;

            int intDibujados = objDda.DibujarLinea(objLienzo, 12, 12, 12, 12, clrPunto);

            AsercionesGraficos2D.VerificarIgual(1, intDibujados, "Segmento degenerado debe dibujar 1 píxel");
            AsercionesGraficos2D.VerificarIgual(clrPunto.ToArgb(), objLienzo.ObtenerColorArgb(12, 12), "Color del píxel degenerado");
        }

        private static void ProbarLimitesFueraDeLienzo()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(20, 20);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoDda objDda = new AlgoritmoDda();
            Color clrLinea = Color.White;

            int intDibujados = objDda.DibujarLinea(objLienzo, -5, 10, 5, 10, clrLinea);

            AsercionesGraficos2D.VerificarIgual(6, intDibujados, "Línea parcialmente fuera de lienzo debe dibujar solo 6 píxeles visibles (0..5)");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(0, 10), "Borde izquierdo del lienzo");
            AsercionesGraficos2D.VerificarIgual(clrLinea.ToArgb(), objLienzo.ObtenerColorArgb(5, 10), "Fin visible");
        }

        private static void ProbarPolilinea()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(40, 40);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoDda objDda = new AlgoritmoDda();
            Color clrTrazo = Color.Orange;

            List<Punto2D> lstPuntos = new List<Punto2D>
            {
                new Punto2D(2, 20),
                new Punto2D(12, 10),
                new Punto2D(22, 30)
            };

            int intDibujados = objDda.DibujarPolilinea(objLienzo, lstPuntos, clrTrazo);
            AsercionesGraficos2D.VerificarVerdadero(intDibujados >= 25, "Polilínea DDA debe rasterizar todos los segmentos");
            AsercionesGraficos2D.VerificarIgual(clrTrazo.ToArgb(), objLienzo.ObtenerColorArgb(2, 20), "Vértice 0 de polilínea");
            AsercionesGraficos2D.VerificarIgual(clrTrazo.ToArgb(), objLienzo.ObtenerColorArgb(12, 10), "Vértice 1 de polilínea");
            AsercionesGraficos2D.VerificarIgual(clrTrazo.ToArgb(), objLienzo.ObtenerColorArgb(22, 30), "Vértice 2 de polilínea");
        }
    }
}
