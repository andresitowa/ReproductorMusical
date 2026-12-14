using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Rasterizacion
{
    /// <summary>
    /// Implementa el algoritmo de Bresenham con aritmética entera para los ocho octantes.
    /// </summary>
    public class AlgoritmoBresenham
    {
        public int DibujarLinea(LienzoBitmap objLienzo, int intX0, int intY0, int intX1, int intY1, Color clrColor)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);

            int intDeltaX = Math.Abs(intX1 - intX0);
            int intDeltaY = Math.Abs(intY1 - intY0);
            int intPasoX = intX0 < intX1 ? 1 : -1;
            int intPasoY = intY0 < intY1 ? 1 : -1;
            int intError = intDeltaX - intDeltaY;

            int intXActual = intX0;
            int intYActual = intY0;
            int intPixelesDibujados = 0;

            while (true)
            {
                if (objLienzo.EstablecerPixel(intXActual, intYActual, clrColor))
                {
                    intPixelesDibujados++;
                }

                if (intXActual == intX1 && intYActual == intY1)
                {
                    break;
                }

                int intDobleError = 2 * intError;

                if (intDobleError > -intDeltaY)
                {
                    intError -= intDeltaY;
                    intXActual += intPasoX;
                }

                if (intDobleError < intDeltaX)
                {
                    intError += intDeltaX;
                    intYActual += intPasoY;
                }
            }

            return intPixelesDibujados;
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

        public int DibujarAristasMalla(
            LienzoBitmap objLienzo,
            IReadOnlyList<Punto2D> lstVerticesProyectados,
            IReadOnlyList<(int IntIndiceInicio, int IntIndiceFin)> lstAristas,
            Color clrColor)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(lstVerticesProyectados);
            ArgumentNullException.ThrowIfNull(lstAristas);

            int intTotalPixeles = 0;

            for (int intIndice = 0; intIndice < lstAristas.Count; intIndice++)
            {
                (int intInicio, int intFin) = lstAristas[intIndice];

                if (intInicio < 0 || intInicio >= lstVerticesProyectados.Count
                    || intFin < 0 || intFin >= lstVerticesProyectados.Count)
                {
                    continue;
                }

                Punto2D ptoInicio = lstVerticesProyectados[intInicio];
                Punto2D ptoFin = lstVerticesProyectados[intFin];

                intTotalPixeles += DibujarLinea(
                    objLienzo,
                    ptoInicio.IntXRedondeado,
                    ptoInicio.IntYRedondeado,
                    ptoFin.IntXRedondeado,
                    ptoFin.IntYRedondeado,
                    clrColor);
            }

            return intTotalPixeles;
        }
    }
}
