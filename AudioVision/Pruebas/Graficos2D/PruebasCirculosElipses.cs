using AudioVision.Graficos2D.Rasterizacion;

namespace AudioVision.Pruebas.Graficos2D
{
    /// <summary>
    /// Pruebas unitarias de simetría, radios variables y continuidad para círculos y elipses de punto medio.
    /// </summary>
    public static class PruebasCirculosElipses
    {
        public static void EjecutarTodas()
        {
            ProbarCirculoRadioCeroYUno();
            ProbarCirculosSimetriaYContinuidad();
            ProbarElipsesSimetriaYContinuidad();
            ProbarElipsesDegeneradas();
        }

        private static void ProbarCirculoRadioCeroYUno()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(40, 40);
            AlgoritmoCirculoPuntoMedio objCirculo = new AlgoritmoCirculoPuntoMedio();
            Color clrBorde = Color.Cyan;

            objLienzo.Limpiar(Color.Black);
            objCirculo.DibujarCirculo(objLienzo, 20, 20, 0, clrBorde);
            AsercionesGraficos2D.VerificarIgual(1, objLienzo.ContarPixelesDeColor(clrBorde), "Círculo radio 0 debe dibujar 1 píxel");
            AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(20, 20), "Centro radio 0");

            objLienzo.Limpiar(Color.Black);
            objCirculo.DibujarCirculo(objLienzo, 20, 20, 1, clrBorde);
            AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(21, 20), "Radio 1 derecha");
            AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(19, 20), "Radio 1 izquierda");
            AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(20, 21), "Radio 1 abajo");
            AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(20, 19), "Radio 1 arriba");
        }

        private static void ProbarCirculosSimetriaYContinuidad()
        {
            int[] arrRadios = { 8, 15, 40 };
            AlgoritmoCirculoPuntoMedio objCirculo = new AlgoritmoCirculoPuntoMedio();
            Color clrBorde = Color.Lime;

            foreach (int intRadio in arrRadios)
            {
                using LienzoBitmap objLienzo = new LienzoBitmap(120, 120);
                objLienzo.Limpiar(Color.Black);
                const int intCx = 60;
                const int intCy = 60;

                objCirculo.DibujarCirculo(objLienzo, intCx, intCy, intRadio, clrBorde);

                // Puntos cardinales exactos
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx + intRadio, intCy), $"Cardinal +X radio {intRadio}");
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx - intRadio, intCy), $"Cardinal -X radio {intRadio}");
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx, intCy + intRadio), $"Cardinal +Y radio {intRadio}");
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx, intCy - intRadio), $"Cardinal -Y radio {intRadio}");

                // Verificar simetría de 8 puntos y continuidad 8-conexa
                int intColorArgb = clrBorde.ToArgb();
                for (int intY = 0; intY < objLienzo.IntAlto; intY++)
                {
                    for (int intX = 0; intX < objLienzo.IntAncho; intX++)
                    {
                        if (objLienzo.ObtenerColorArgb(intX, intY) != intColorArgb)
                        {
                            continue;
                        }

                        int intDx = intX - intCx;
                        int intDy = intY - intCy;

                        // Simetría en los 8 octantes
                        AsercionesGraficos2D.VerificarIgual(intColorArgb, objLienzo.ObtenerColorArgb(intCx - intDx, intCy + intDy), $"Simetría (-x, y) r={intRadio}");
                        AsercionesGraficos2D.VerificarIgual(intColorArgb, objLienzo.ObtenerColorArgb(intCx + intDx, intCy - intDy), $"Simetría (x, -y) r={intRadio}");
                        AsercionesGraficos2D.VerificarIgual(intColorArgb, objLienzo.ObtenerColorArgb(intCx + intDy, intCy + intDx), $"Simetría (y, x) r={intRadio}");

                        // Continuidad: cada píxel del contorno tiene al menos 2 vecinos 8-conexos
                        int intVecinos = ContarVecinos8Conexos(objLienzo, intX, intY, intColorArgb);
                        AsercionesGraficos2D.VerificarVerdadero(intVecinos >= 2, $"Continuidad de círculo r={intRadio} en ({intX}, {intY})");
                    }
                }
            }
        }

        private static void ProbarElipsesSimetriaYContinuidad()
        {
            (int IntRx, int IntRy)[] arrSemiejes = { (30, 15), (12, 28), (22, 22) };
            AlgoritmoElipsePuntoMedio objElipse = new AlgoritmoElipsePuntoMedio();
            Color clrBorde = Color.Magenta;

            foreach ((int intRx, int intRy) in arrSemiejes)
            {
                using LienzoBitmap objLienzo = new LienzoBitmap(120, 120);
                objLienzo.Limpiar(Color.Black);
                const int intCx = 60;
                const int intCy = 60;

                objElipse.DibujarElipse(objLienzo, intCx, intCy, intRx, intRy, clrBorde);

                // Puntos extremos en los cuatro semiejes
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx + intRx, intCy), $"Extremo +Rx ({intRx},{intRy})");
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx - intRx, intCy), $"Extremo -Rx ({intRx},{intRy})");
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx, intCy + intRy), $"Extremo +Ry ({intRx},{intRy})");
                AsercionesGraficos2D.VerificarIgual(clrBorde.ToArgb(), objLienzo.ObtenerColorArgb(intCx, intCy - intRy), $"Extremo -Ry ({intRx},{intRy})");

                // Simetría de 4 cuadrantes y continuidad sin huecos entre Región 1 y Región 2
                int intColorArgb = clrBorde.ToArgb();
                for (int intY = 0; intY < objLienzo.IntAlto; intY++)
                {
                    for (int intX = 0; intX < objLienzo.IntAncho; intX++)
                    {
                        if (objLienzo.ObtenerColorArgb(intX, intY) != intColorArgb)
                        {
                            continue;
                        }

                        int intDx = intX - intCx;
                        int intDy = intY - intCy;

                        AsercionesGraficos2D.VerificarIgual(intColorArgb, objLienzo.ObtenerColorArgb(intCx - intDx, intCy + intDy), $"Simetría cuadrante II ({intRx},{intRy})");
                        AsercionesGraficos2D.VerificarIgual(intColorArgb, objLienzo.ObtenerColorArgb(intCx + intDx, intCy - intDy), $"Simetría cuadrante IV ({intRx},{intRy})");
                        AsercionesGraficos2D.VerificarIgual(intColorArgb, objLienzo.ObtenerColorArgb(intCx - intDx, intCy - intDy), $"Simetría cuadrante III ({intRx},{intRy})");

                        int intVecinos = ContarVecinos8Conexos(objLienzo, intX, intY, intColorArgb);
                        AsercionesGraficos2D.VerificarVerdadero(intVecinos >= 2, $"Continuidad de elipse ({intRx},{intRy}) en ({intX}, {intY})");
                    }
                }
            }
        }

        private static void ProbarElipsesDegeneradas()
        {
            using LienzoBitmap objLienzo = new LienzoBitmap(40, 40);
            AlgoritmoElipsePuntoMedio objElipse = new AlgoritmoElipsePuntoMedio();
            Color clrBorde = Color.Yellow;

            objLienzo.Limpiar(Color.Black);
            objElipse.DibujarElipse(objLienzo, 20, 20, 0, 0, clrBorde);
            AsercionesGraficos2D.VerificarIgual(1, objLienzo.ContarPixelesDeColor(clrBorde), "Elipse (0,0) debe dibujar 1 píxel");

            objLienzo.Limpiar(Color.Black);
            objElipse.DibujarElipse(objLienzo, 20, 20, 5, 0, clrBorde);
            AsercionesGraficos2D.VerificarIgual(11, objLienzo.ContarPixelesDeColor(clrBorde), "Elipse (5,0) debe dibujar segmento horizontal de 11 píxeles");
        }

        private static int ContarVecinos8Conexos(LienzoBitmap objLienzo, int intX, int intY, int intColorArgb)
        {
            int intVecinos = 0;

            for (int intDy = -1; intDy <= 1; intDy++)
            {
                for (int intDx = -1; intDx <= 1; intDx++)
                {
                    if (intDx == 0 && intDy == 0)
                    {
                        continue;
                    }

                    if (objLienzo.ObtenerColorArgb(intX + intDx, intY + intDy) == intColorArgb)
                    {
                        intVecinos++;
                    }
                }
            }

            return intVecinos;
        }
    }
}
