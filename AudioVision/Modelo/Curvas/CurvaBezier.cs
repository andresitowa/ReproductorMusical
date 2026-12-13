using AudioVision.Modelo.Entidades;

namespace AudioVision.Modelo.Curvas
{
    /// <summary>
    /// Curva de Bezier definida por sus puntos de control.
    /// </summary>
    public class CurvaBezier
    {
        public List<PuntoControl> LstPuntosControl { get; set; }

        public CurvaBezier(List<PuntoControl> lstPuntosControl)
        {
            LstPuntosControl = lstPuntosControl;
        }

        // Calcula el coeficiente binomial C(n, i)
        public double CalcularCoeficienteBinomial(int intN, int intI)
        {
            double dblResultado = 1;
            for (int intK = 1; intK <= intI; intK++)
            {
                dblResultado = dblResultado * (intN - intI + intK) / intK;
            }
            return dblResultado;
        }

        // Polinomio de Bernstein: C(n, i) * t^i * (1 - t)^(n - i)
        public double CalcularBernstein(int intI, int intN, double dblT)
        {
            return CalcularCoeficienteBinomial(intN, intI) * Math.Pow(dblT, intI) * Math.Pow(1 - dblT, intN - intI);
        }

        // Calcula la posicion de la curva para un valor t entre 0 y 1
        public Punto2D CalcularPunto(double dblT)
        {
            int intGrado = LstPuntosControl.Count - 1;
            double dblX = 0;
            double dblY = 0;

            for (int intI = 0; intI <= intGrado; intI++)
            {
                double dblBase = CalcularBernstein(intI, intGrado, dblT);
                dblX += dblBase * LstPuntosControl[intI].ObjPosicion.DblX;
                dblY += dblBase * LstPuntosControl[intI].ObjPosicion.DblY;
            }

            return new Punto2D(dblX, dblY);
        }

        // Recorre t de 0 a 1 y devuelve los puntos consecutivos de la curva
        public List<Punto2D> GenerarCurva(int intCantidadSegmentos)
        {
            List<Punto2D> lstPuntos = new List<Punto2D>();

            for (int intI = 0; intI <= intCantidadSegmentos; intI++)
            {
                double dblT = (double)intI / intCantidadSegmentos;
                lstPuntos.Add(CalcularPunto(dblT));
            }

            return lstPuntos;
        }
    }
}
