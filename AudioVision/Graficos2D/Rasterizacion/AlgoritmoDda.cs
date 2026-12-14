using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Rasterizacion
{
    /// <summary>
    /// Implementa el algoritmo DDA (Analizador Diferencial Digital) para rasterizar segmentos de línea.
    /// </summary>
    public class AlgoritmoDda
    {
        public int DibujarLinea(LienzoBitmap objLienzo, int intX0, int intY0, int intX1, int intY1, Color clrColor)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);

            int intDeltaX = intX1 - intX0;
            int intDeltaY = intY1 - intY0;
            int intPasos = Math.Max(Math.Abs(intDeltaX), Math.Abs(intDeltaY));

            if (intPasos == 0)
            {
                return objLienzo.EstablecerPixel(intX0, intY0, clrColor) ? 1 : 0;
            }

            float fltIncrementoX = (float)intDeltaX / intPasos;
            float fltIncrementoY = (float)intDeltaY / intPasos;
            float fltX = intX0;
            float fltY = intY0;
            int intPixelesDibujados = 0;

            for (int intPaso = 0; intPaso <= intPasos; intPaso++)
            {
                int intPixelX = (int)MathF.Round(fltX);
                int intPixelY = (int)MathF.Round(fltY);

                if (objLienzo.EstablecerPixel(intPixelX, intPixelY, clrColor))
                {
                    intPixelesDibujados++;
                }

                fltX += fltIncrementoX;
                fltY += fltIncrementoY;
            }

            return intPixelesDibujados;
        }

        public int DibujarLinea(LienzoBitmap objLienzo, float fltX0, float fltY0, float fltX1, float fltY1, Color clrColor)
        {
            return DibujarLinea(
                objLienzo,
                (int)MathF.Round(fltX0),
                (int)MathF.Round(fltY0),
                (int)MathF.Round(fltX1),
                (int)MathF.Round(fltY1),
                clrColor);
        }

        public int DibujarLinea(LienzoBitmap objLienzo, Linea2D objLinea)
        {
            ArgumentNullException.ThrowIfNull(objLinea);

            return DibujarLinea(
                objLienzo,
                objLinea.PtoInicio.IntXRedondeado,
                objLinea.PtoInicio.IntYRedondeado,
                objLinea.PtoFin.IntXRedondeado,
                objLinea.PtoFin.IntYRedondeado,
                objLinea.ClrColor);
        }

        public int DibujarPolilinea(LienzoBitmap objLienzo, IReadOnlyList<Punto2D> lstPuntos, Color clrColor)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(lstPuntos);

            if (lstPuntos.Count == 0)
            {
                return 0;
            }

            if (lstPuntos.Count == 1)
            {
                return objLienzo.EstablecerPixel(lstPuntos[0].IntXRedondeado, lstPuntos[0].IntYRedondeado, clrColor) ? 1 : 0;
            }

            int intTotalPixeles = 0;
            for (int intIndice = 0; intIndice < lstPuntos.Count - 1; intIndice++)
            {
                Punto2D ptoActual = lstPuntos[intIndice];
                Punto2D ptoSiguiente = lstPuntos[intIndice + 1];
                intTotalPixeles += DibujarLinea(
                    objLienzo,
                    ptoActual.IntXRedondeado,
                    ptoActual.IntYRedondeado,
                    ptoSiguiente.IntXRedondeado,
                    ptoSiguiente.IntYRedondeado,
                    clrColor);
            }

            return intTotalPixeles;
        }
    }
}
