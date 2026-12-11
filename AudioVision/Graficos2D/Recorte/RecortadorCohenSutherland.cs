using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Recorte
{
    /// <summary>
    /// Implementa el algoritmo de recorte de segmentos Cohen-Sutherland contra una ventana rectangular.
    /// </summary>
    public class RecortadorCohenSutherland
    {
        public const int IntCodigoDentro = 0;     // 0000
        public const int IntCodigoIzquierda = 1;  // 0001
        public const int IntCodigoDerecha = 2;    // 0010
        public const int IntCodigoInferior = 4;   // 0100
        public const int IntCodigoSuperior = 8;   // 1000

        public int CalcularCodigoRegion(float fltX, float fltY, VentanaRecorte2D objVentana)
        {
            ArgumentNullException.ThrowIfNull(objVentana);

            int intCodigo = IntCodigoDentro;

            if (fltX < objVentana.IntXMin)
            {
                intCodigo |= IntCodigoIzquierda;
            }
            else if (fltX > objVentana.IntXMax)
            {
                intCodigo |= IntCodigoDerecha;
            }

            if (fltY < objVentana.IntYMin)
            {
                intCodigo |= IntCodigoSuperior;
            }
            else if (fltY > objVentana.IntYMax)
            {
                intCodigo |= IntCodigoInferior;
            }

            return intCodigo;
        }

        public bool RecortarSegmento(
            VentanaRecorte2D objVentana,
            ref float fltX0,
            ref float fltY0,
            ref float fltX1,
            ref float fltY1)
        {
            ArgumentNullException.ThrowIfNull(objVentana);

            int intCodigo0 = CalcularCodigoRegion(fltX0, fltY0, objVentana);
            int intCodigo1 = CalcularCodigoRegion(fltX1, fltY1, objVentana);

            for (int intIteracion = 0; intIteracion < 16; intIteracion++)
            {
                if ((intCodigo0 | intCodigo1) == 0)
                {
                    return true;
                }

                if ((intCodigo0 & intCodigo1) != 0)
                {
                    return false;
                }

                int intCodigoFuera = intCodigo0 != 0 ? intCodigo0 : intCodigo1;
                float fltXInterseccion = 0f;
                float fltYInterseccion = 0f;
                float fltDeltaX = fltX1 - fltX0;
                float fltDeltaY = fltY1 - fltY0;

                if ((intCodigoFuera & IntCodigoSuperior) != 0)
                {
                    fltXInterseccion = MathF.Abs(fltDeltaY) < 1e-6f
                        ? fltX0
                        : fltX0 + (fltDeltaX * (objVentana.IntYMin - fltY0) / fltDeltaY);
                    fltYInterseccion = objVentana.IntYMin;
                }
                else if ((intCodigoFuera & IntCodigoInferior) != 0)
                {
                    fltXInterseccion = MathF.Abs(fltDeltaY) < 1e-6f
                        ? fltX0
                        : fltX0 + (fltDeltaX * (objVentana.IntYMax - fltY0) / fltDeltaY);
                    fltYInterseccion = objVentana.IntYMax;
                }
                else if ((intCodigoFuera & IntCodigoDerecha) != 0)
                {
                    fltYInterseccion = MathF.Abs(fltDeltaX) < 1e-6f
                        ? fltY0
                        : fltY0 + (fltDeltaY * (objVentana.IntXMax - fltX0) / fltDeltaX);
                    fltXInterseccion = objVentana.IntXMax;
                }
                else if ((intCodigoFuera & IntCodigoIzquierda) != 0)
                {
                    fltYInterseccion = MathF.Abs(fltDeltaX) < 1e-6f
                        ? fltY0
                        : fltY0 + (fltDeltaY * (objVentana.IntXMin - fltX0) / fltDeltaX);
                    fltXInterseccion = objVentana.IntXMin;
                }

                if (intCodigoFuera == intCodigo0)
                {
                    fltX0 = fltXInterseccion;
                    fltY0 = fltYInterseccion;
                    intCodigo0 = CalcularCodigoRegion(fltX0, fltY0, objVentana);
                }
                else
                {
                    fltX1 = fltXInterseccion;
                    fltY1 = fltYInterseccion;
                    intCodigo1 = CalcularCodigoRegion(fltX1, fltY1, objVentana);
                }
            }

            return false;
        }

        public Linea2D? RecortarLinea(Linea2D objLinea, VentanaRecorte2D objVentana)
        {
            ArgumentNullException.ThrowIfNull(objLinea);
            ArgumentNullException.ThrowIfNull(objVentana);

            float fltX0 = objLinea.PtoInicio.FltX;
            float fltY0 = objLinea.PtoInicio.FltY;
            float fltX1 = objLinea.PtoFin.FltX;
            float fltY1 = objLinea.PtoFin.FltY;

            if (!RecortarSegmento(objVentana, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
            {
                return null;
            }

            return new Linea2D(fltX0, fltY0, fltX1, fltY1, objLinea.ClrColor);
        }
    }
}
