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

        // Calcula la posicion de la curva sumando cada punto de control por su funcion base
        public Punto2D CalcularPunto(double dblT)
        {
            double dblX = 0;
            double dblY = 0;

            for (int intI = 0; intI < LstPuntosControl.Count; intI++)
            {
                double dblBase = CalcularFuncionBase(intI, IntGrado, dblT);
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

        public void CambiarPuntoControl(int intIndice, double dblX, double dblY)
        {
            LstPuntosControl[intIndice].ObjPosicion = new Punto2D(dblX, dblY);
        }

        public void AgregarPuntoControl(double dblX, double dblY)
        {
            LstPuntosControl.Add(new PuntoControl(dblX, dblY));
            ArrNodos = GenerarVectorNodos();
        }

        public void EliminarPuntoControl(int intIndice)
        {
            LstPuntosControl.RemoveAt(intIndice);
            ArrNodos = GenerarVectorNodos();
        }
    }
}
