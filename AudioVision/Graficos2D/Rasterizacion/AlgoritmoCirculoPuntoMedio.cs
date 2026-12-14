using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Rasterizacion
{
    /// <summary>
    /// Implementa el algoritmo de punto medio para rasterizar circunferencias mediante simetría de ocho puntos.
    /// </summary>
    public class AlgoritmoCirculoPuntoMedio
    {
        public void DibujarCirculo(LienzoBitmap objLienzo, int intCentroX, int intCentroY, int intRadio, Color clrColor)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);

            if (intRadio < 0)
            {
                return;
            }

            if (intRadio == 0)
            {
                objLienzo.EstablecerPixel(intCentroX, intCentroY, clrColor);
                return;
            }

            int intX = 0;
            int intY = intRadio;
            int intDecision = 1 - intRadio;

            TrazarSimetriaOchoPuntos(objLienzo, intCentroX, intCentroY, intX, intY, clrColor);

            while (intX < intY)
            {
                intX++;

                if (intDecision < 0)
                {
                    intDecision += (2 * intX) + 1;
                }
                else
                {
                    intY--;
                    intDecision += (2 * (intX - intY)) + 1;
                }

                TrazarSimetriaOchoPuntos(objLienzo, intCentroX, intCentroY, intX, intY, clrColor);
            }
        }

        public void DibujarCirculo(LienzoBitmap objLienzo, Circulo2D objCirculo)
        {
            ArgumentNullException.ThrowIfNull(objCirculo);

            DibujarCirculo(
                objLienzo,
                objCirculo.PtoCentro.IntXRedondeado,
                objCirculo.PtoCentro.IntYRedondeado,
                objCirculo.IntRadio,
                objCirculo.ClrColorBorde);
        }

        private static void TrazarSimetriaOchoPuntos(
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

            objLienzo.EstablecerPixel(intCentroX + intY, intCentroY + intX, clrColor);
            objLienzo.EstablecerPixel(intCentroX - intY, intCentroY + intX, clrColor);
            objLienzo.EstablecerPixel(intCentroX + intY, intCentroY - intX, clrColor);
            objLienzo.EstablecerPixel(intCentroX - intY, intCentroY - intX, clrColor);
        }
    }
}
