using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Rasterizacion
{
    /// <summary>
    /// Implementa el algoritmo de punto medio para elipses en sus dos regiones con simetría de cuatro puntos.
    /// </summary>
    public class AlgoritmoElipsePuntoMedio
    {
        public void DibujarElipse(
            LienzoBitmap objLienzo,
            int intCentroX,
            int intCentroY,
            int intRadioX,
            int intRadioY,
            Color clrColor)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);

            if (intRadioX < 0 || intRadioY < 0)
            {
                return;
            }

            if (intRadioX == 0 && intRadioY == 0)
            {
                objLienzo.EstablecerPixel(intCentroX, intCentroY, clrColor);
                return;
            }

            if (intRadioX == 0)
            {
                for (int intOffsetY = -intRadioY; intOffsetY <= intRadioY; intOffsetY++)
                {
                    objLienzo.EstablecerPixel(intCentroX, intCentroY + intOffsetY, clrColor);
                }
                return;
            }

            if (intRadioY == 0)
            {
                for (int intOffsetX = -intRadioX; intOffsetX <= intRadioX; intOffsetX++)
                {
                    objLienzo.EstablecerPixel(intCentroX + intOffsetX, intCentroY, clrColor);
                }
                return;
            }

            double dblRxCuadrado = (double)intRadioX * intRadioX;
            double dblRyCuadrado = (double)intRadioY * intRadioY;
            double dblDosRxCuadrado = 2.0 * dblRxCuadrado;
            double dblDosRyCuadrado = 2.0 * dblRyCuadrado;

            int intX = 0;
            int intY = intRadioY;
            double dblDx = 0.0;
            double dblDy = dblDosRxCuadrado * intY;

            // Región 1: pendiente > -1
            double dblDecision1 = dblRyCuadrado - (dblRxCuadrado * intRadioY) + (0.25 * dblRxCuadrado);

            while (dblDx < dblDy)
            {
                TrazarSimetriaCuatroPuntos(objLienzo, intCentroX, intCentroY, intX, intY, clrColor);

                intX++;
                dblDx += dblDosRyCuadrado;

                if (dblDecision1 < 0.0)
                {
                    dblDecision1 += dblDx + dblRyCuadrado;
                }
                else
                {
                    intY--;
                    dblDy -= dblDosRxCuadrado;
                    dblDecision1 += dblDx - dblDy + dblRyCuadrado;
                }
            }

            // Región 2: pendiente <= -1
            double dblDecision2 =
                (dblRyCuadrado * (intX + 0.5) * (intX + 0.5))
                + (dblRxCuadrado * (intY - 1.0) * (intY - 1.0))
                - (dblRxCuadrado * dblRyCuadrado);

            while (intY >= 0)
            {
                TrazarSimetriaCuatroPuntos(objLienzo, intCentroX, intCentroY, intX, intY, clrColor);

                intY--;
                dblDy -= dblDosRxCuadrado;

                if (dblDecision2 > 0.0)
                {
                    dblDecision2 += dblRxCuadrado - dblDy;
                }
                else
                {
                    intX++;
                    dblDx += dblDosRyCuadrado;
                    dblDecision2 += dblDx - dblDy + dblRxCuadrado;
                }
            }
        }

        public void DibujarElipse(LienzoBitmap objLienzo, Elipse2D objElipse)
        {
            ArgumentNullException.ThrowIfNull(objElipse);

            DibujarElipse(
                objLienzo,
                objElipse.PtoCentro.IntXRedondeado,
                objElipse.PtoCentro.IntYRedondeado,
                objElipse.IntRadioX,
                objElipse.IntRadioY,
                objElipse.ClrColorBorde);
        }

        private static void TrazarSimetriaCuatroPuntos(
            LienzoBitmap objLienzo,
            int intCentroX,
            int intCentroY,
            int intX,
            int intY,
            Color clrColor)
        {
            objLienzo.EstablecerPixel(intCentroX + intX, intCentroY + intY, clrColor);
            objLienzo.EstablecerPixel(intCentroX - intX, intCentroY + intY, clrColor);
            objLienzo.EstablecerPixel(intCentroX + intX, intCentroY - intY, clrColor);
            objLienzo.EstablecerPixel(intCentroX - intX, intCentroY - intY, clrColor);
        }
    }
}
