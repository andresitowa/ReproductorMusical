using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas unitarias de rasterización entera para el algoritmo de Bresenham.
    /// </summary>
    public static class PruebasBresenham
    {
        public static void EjecutarTodas()
        {
            ProbarHorizontalesYVerticales();
            ProbarDiagonalesCuarentaYCincoGrados();
            ProbarTodosLosOchoOctantes();
            ProbarPendientesNegativas();
            ProbarAristasMalla3D();
        }

        private static void ProbarHorizontalesYVerticales()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(60, 60);
            AlgoritmoBresenham objBresenham = new AlgoritmoBresenham();
            Color clrLinea = Color.Cyan;

            // Horizontal izquierda-derecha y derecha-izquierda
            objLienzo.Limpiar(Color.Black);
            int intHorizPos = objBresenham.DibujarLinea(objLienzo, 5, 10, 25, 10, clrLinea);
            AsercionesGraficos2D.VerificarIgual(21, intHorizPos, "Horizontal positiva Bresenham");

            objLienzo.Limpiar(Color.Black);
            int intHorizNeg = objBresenham.DibujarLinea(objLienzo, 25, 10, 5, 10, clrLinea);
            AsercionesGraficos2D.VerificarIgual(21, intHorizNeg, "Horizontal inversa Bresenham");

            // Vertical arriba-abajo y abajo-arriba
            objLienzo.Limpiar(Color.Black);
            int intVertPos = objBresenham.DibujarLinea(objLienzo, 12, 8, 12, 32, clrLinea);
            AsercionesGraficos2D.VerificarIgual(25, intVertPos, "Vertical positiva Bresenham");

            objLienzo.Limpiar(Color.Black);
            int intVertNeg = objBresenham.DibujarLinea(objLienzo, 12, 32, 12, 8, clrLinea);
            AsercionesGraficos2D.VerificarIgual(25, intVertNeg, "Vertical inversa Bresenham");
        }

        private static void ProbarDiagonalesCuarentaYCincoGrados()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(60, 60);
            AlgoritmoBresenham objBresenham = new AlgoritmoBresenham();
            Color clrDiag = Color.Lime;

            objLienzo.Limpiar(Color.Black);
            int intPixeles = objBresenham.DibujarLinea(objLienzo, 10, 10, 25, 25, clrDiag);
            AsercionesGraficos2D.VerificarIgual(16, intPixeles, "Diagonal 45° Bresenham");

            for (int intOffset = 0; intOffset <= 15; intOffset++)
            {
                AsercionesGraficos2D.VerificarIgual(
                    clrDiag.ToArgb(),
                    objLienzo.ObtenerColorArgb(10 + intOffset, 10 + intOffset),
                    $"Píxel diagonal ({10 + intOffset}, {10 + intOffset})");
            }
        }

        private static void ProbarTodosLosOchoOctantes()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(120, 120);
            AlgoritmoBresenham objBresenham = new AlgoritmoBresenham();
            Color clrOctante = Color.Yellow;

            (int IntDx, int IntDy)[] arrDestinos =
            {
                (30, 12),   // Octante 1: dx > dy > 0
                (12, 30),   // Octante 2: dy > dx > 0
                (-12, 30),  // Octante 3: dy > |dx|, dx < 0
                (-30, 12),  // Octante 4: |dx| > dy, dx < 0
                (-30, -12), // Octante 5: |dx| > |dy|, dx < 0, dy < 0
                (-12, -30), // Octante 6: |dy| > |dx|, dx < 0, dy < 0
                (12, -30),  // Octante 7: |dy| > dx, dy < 0
                (30, -12)   // Octante 8: dx > |dy|, dy < 0
            };

            const int intCentroX = 60;
            const int intCentroY = 60;

            for (int intIndice = 0; intIndice < arrDestinos.Length; intIndice++)
            {
                objLienzo.Limpiar(Color.Black);
                (int intDx, int intDy) = arrDestinos[intIndice];
                int intX1 = intCentroX + intDx;
                int intY1 = intCentroY + intDy;

                int intDibujados = objBresenham.DibujarLinea(objLienzo, intCentroX, intCentroY, intX1, intY1, clrOctante);
                int intEsperados = Math.Max(Math.Abs(intDx), Math.Abs(intDy)) + 1;

                AsercionesGraficos2D.VerificarIgual(intEsperados, intDibujados, $"Cantidad de píxeles octante {intIndice + 1}");
                AsercionesGraficos2D.VerificarIgual(clrOctante.ToArgb(), objLienzo.ObtenerColorArgb(intCentroX, intCentroY), $"Origen octante {intIndice + 1}");
                AsercionesGraficos2D.VerificarIgual(clrOctante.ToArgb(), objLienzo.ObtenerColorArgb(intX1, intY1), $"Extremo octante {intIndice + 1}");
            }
        }

        private static void ProbarPendientesNegativas()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(80, 80);
            AlgoritmoBresenham objBresenham = new AlgoritmoBresenham();
            Color clrNeg = Color.HotPink;

            objLienzo.Limpiar(Color.Black);
            int intDibujados = objBresenham.DibujarLinea(objLienzo, 10, 50, 50, 20, clrNeg);
            AsercionesGraficos2D.VerificarIgual(41, intDibujados, "Pendiente negativa (-3/4)");
            AsercionesGraficos2D.VerificarIgual(clrNeg.ToArgb(), objLienzo.ObtenerColorArgb(10, 50), "Inicio pendiente negativa");
            AsercionesGraficos2D.VerificarIgual(clrNeg.ToArgb(), objLienzo.ObtenerColorArgb(50, 20), "Fin pendiente negativa");
        }

        private static void ProbarAristasMalla3D()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(100, 100);
            objLienzo.Limpiar(Color.Black);
            AlgoritmoBresenham objBresenham = new AlgoritmoBresenham();
            Color clrMalla = Color.DeepSkyBlue;

            List<Punto2D> lstVertices = new List<Punto2D>
            {
                new Punto2D(20, 20),
                new Punto2D(60, 20),
                new Punto2D(60, 60),
                new Punto2D(20, 60)
            };

            List<(int, int)> lstAristas = new List<(int, int)>
            {
                (0, 1), (1, 2), (2, 3), (3, 0),
                (99, 0) // Índice inválido debe ignorarse sin lanzar excepción
            };

            int intDibujados = objBresenham.DibujarAristasMalla(objLienzo, lstVertices, lstAristas, clrMalla);
            AsercionesGraficos2D.VerificarVerdadero(intDibujados > 100, "Dibujo de aristas de malla proyectada");
            AsercionesGraficos2D.VerificarIgual(clrMalla.ToArgb(), objLienzo.ObtenerColorArgb(20, 20), "Vértice 0 de malla");
            AsercionesGraficos2D.VerificarIgual(clrMalla.ToArgb(), objLienzo.ObtenerColorArgb(60, 60), "Vértice 2 de malla");
        }
    }
}
