using AudioVision.Modelo.Entidades;

namespace AudioVision.Modelo.Curvas
{
    /// <summary>
    /// Curva B-Spline definida por sus puntos de control, su grado y un vector de nodos.
    /// </summary>
    public class CurvaBSpline
    {
        public List<PuntoControl> LstPuntosControl { get; set; }
        public int IntGrado { get; set; }
        public double[] ArrNodos { get; set; }

        public CurvaBSpline(List<PuntoControl> lstPuntosControl, int intGrado)
        {
            LstPuntosControl = lstPuntosControl;
            IntGrado = intGrado;
            ArrNodos = GenerarVectorNodos();
        }

        // Genera un vector de nodos uniforme abierto: grado + 1 ceros al inicio y grado + 1 unos al final
        public double[] GenerarVectorNodos()
        {
            int intCantidadPuntos = LstPuntosControl.Count;
            int intCantidadNodos = intCantidadPuntos + IntGrado + 1;
            int intTramos = intCantidadPuntos - IntGrado;
            double[] arrNodos = new double[intCantidadNodos];

            for (int intI = 0; intI < intCantidadNodos; intI++)
            {
                if (intI <= IntGrado)
                {
                    arrNodos[intI] = 0;
                }
                else if (intI >= intCantidadPuntos)
                {
                    arrNodos[intI] = 1;
                }
                else
                {
                    arrNodos[intI] = (double)(intI - IntGrado) / intTramos;
                }
            }

            return arrNodos;
        }

        // Funcion base N(i, k) de Cox-de Boor; si un denominador es cero ese termino vale cero
        public double CalcularFuncionBase(int intI, int intK, double dblT)
        {
            if (intK == 0)
            {
                if (dblT >= ArrNodos[intI] && dblT < ArrNodos[intI + 1])
                {
                    return 1;
                }
                if (dblT == ArrNodos[ArrNodos.Length - 1] && intI == LstPuntosControl.Count - 1)
                {
                    return 1;
                }
                return 0;
            }

            double dblIzquierda = 0;
            double dblDerecha = 0;
            double dblDenominadorIzquierdo = ArrNodos[intI + intK] - ArrNodos[intI];
            double dblDenominadorDerecho = ArrNodos[intI + intK + 1] - ArrNodos[intI + 1];

            if (dblDenominadorIzquierdo != 0)
            {
                dblIzquierda = (dblT - ArrNodos[intI]) / dblDenominadorIzquierdo * CalcularFuncionBase(intI, intK - 1, dblT);
            }
            if (dblDenominadorDerecho != 0)
            {
                dblDerecha = (ArrNodos[intI + intK + 1] - dblT) / dblDenominadorDerecho * CalcularFuncionBase(intI + 1, intK - 1, dblT);
            }

            return dblIzquierda + dblDerecha;
        }
    }
}
