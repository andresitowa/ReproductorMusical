using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Recorte
{
    /// <summary>
    /// Implementa el algoritmo Sutherland-Hodgman para recortar polígonos contra una ventana rectangular.
    /// </summary>
    public class RecortadorSutherlandHodgman
    {
        private enum BordeRecorte
        {
            Izquierdo,
            Derecho,
            Superior,
            Inferior
        }

        public List<Punto2D> RecortarVertices(IReadOnlyList<Punto2D> lstVertices, VentanaRecorte2D objVentana)
        {
            ArgumentNullException.ThrowIfNull(lstVertices);
            ArgumentNullException.ThrowIfNull(objVentana);

            List<Punto2D> lstSalida = new List<Punto2D>(lstVertices);
            BordeRecorte[] arrBordes =
            {
                BordeRecorte.Izquierdo,
                BordeRecorte.Derecho,
                BordeRecorte.Superior,
                BordeRecorte.Inferior
            };

            for (int intIndiceBorde = 0; intIndiceBorde < arrBordes.Length; intIndiceBorde++)
            {
                lstSalida = RecortarContraBorde(lstSalida, objVentana, arrBordes[intIndiceBorde]);
                if (lstSalida.Count == 0)
                {
                    break;
                }
            }

            return lstSalida;
        }

        public Poligono2D RecortarPoligono(Poligono2D objPoligono, VentanaRecorte2D objVentana)
        {
            ArgumentNullException.ThrowIfNull(objPoligono);
            ArgumentNullException.ThrowIfNull(objVentana);

            List<Punto2D> lstVerticesRecortados = RecortarVertices(objPoligono.LstVertices, objVentana);
            return new Poligono2D(
                lstVerticesRecortados,
                objPoligono.ClrColorBorde,
                objPoligono.ClrColorRelleno,
                objPoligono.BlnCerrado);
        }

        private static List<Punto2D> RecortarContraBorde(
            IReadOnlyList<Punto2D> lstEntrada,
            VentanaRecorte2D objVentana,
            BordeRecorte objBorde)
        {
            List<Punto2D> lstResultado = new List<Punto2D>();
            if (lstEntrada.Count == 0)
            {
                return lstResultado;
            }

            Punto2D ptoAnterior = lstEntrada[lstEntrada.Count - 1];
            bool blnAnteriorDentro = EstaDentroBorde(ptoAnterior, objVentana, objBorde);

            for (int intIndice = 0; intIndice < lstEntrada.Count; intIndice++)
            {
                Punto2D ptoActual = lstEntrada[intIndice];
                bool blnActualDentro = EstaDentroBorde(ptoActual, objVentana, objBorde);

                if (blnActualDentro)
                {
                    if (!blnAnteriorDentro)
                    {
                        lstResultado.Add(CalcularInterseccion(ptoAnterior, ptoActual, objBorde, objVentana));
                    }

                    lstResultado.Add(ptoActual);
                }
                else if (blnAnteriorDentro)
                {
                    lstResultado.Add(CalcularInterseccion(ptoAnterior, ptoActual, objBorde, objVentana));
                }

                ptoAnterior = ptoActual;
                blnAnteriorDentro = blnActualDentro;
            }

            return lstResultado;
        }

        private static bool EstaDentroBorde(Punto2D ptoPunto, VentanaRecorte2D objVentana, BordeRecorte objBorde)
        {
            return objBorde switch
            {
                BordeRecorte.Izquierdo => ptoPunto.FltX >= objVentana.IntXMin,
                BordeRecorte.Derecho => ptoPunto.FltX <= objVentana.IntXMax,
                BordeRecorte.Superior => ptoPunto.FltY >= objVentana.IntYMin,
                BordeRecorte.Inferior => ptoPunto.FltY <= objVentana.IntYMax,
                _ => false
            };
        }

        private static Punto2D CalcularInterseccion(
            Punto2D ptoAnterior,
            Punto2D ptoActual,
            BordeRecorte objBorde,
            VentanaRecorte2D objVentana)
        {
            float fltDeltaX = ptoActual.FltX - ptoAnterior.FltX;
            float fltDeltaY = ptoActual.FltY - ptoAnterior.FltY;

            switch (objBorde)
            {
                case BordeRecorte.Izquierdo:
                {
                    float fltT = MathF.Abs(fltDeltaX) < 1e-6f ? 0f : (objVentana.IntXMin - ptoAnterior.FltX) / fltDeltaX;
                    return new Punto2D(objVentana.IntXMin, ptoAnterior.FltY + (fltT * fltDeltaY));
                }
                case BordeRecorte.Derecho:
                {
                    float fltT = MathF.Abs(fltDeltaX) < 1e-6f ? 0f : (objVentana.IntXMax - ptoAnterior.FltX) / fltDeltaX;
                    return new Punto2D(objVentana.IntXMax, ptoAnterior.FltY + (fltT * fltDeltaY));
                }
                case BordeRecorte.Superior:
                {
                    float fltT = MathF.Abs(fltDeltaY) < 1e-6f ? 0f : (objVentana.IntYMin - ptoAnterior.FltY) / fltDeltaY;
                    return new Punto2D(ptoAnterior.FltX + (fltT * fltDeltaX), objVentana.IntYMin);
                }
                case BordeRecorte.Inferior:
                {
                    float fltT = MathF.Abs(fltDeltaY) < 1e-6f ? 0f : (objVentana.IntYMax - ptoAnterior.FltY) / fltDeltaY;
                    return new Punto2D(ptoAnterior.FltX + (fltT * fltDeltaX), objVentana.IntYMax);
                }
                default:
                    return ptoActual;
            }
        }
    }
}
