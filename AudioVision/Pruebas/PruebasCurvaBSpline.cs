using AudioVision.Modelo.Curvas;
using AudioVision.Modelo.Entidades;

namespace AudioVision.Pruebas
{
    /// <summary>
    /// Pruebas de la curva B-Spline comparando con valores calculados a mano.
    /// </summary>
    public class PruebasCurvaBSpline
    {
        private const double DblTolerancia = 0.0001;

        public List<string> EjecutarPruebas()
        {
            List<string> lstResultados = new List<string>();
            lstResultados.Add(Reportar("Punto inicial igual al primer punto de control", ProbarPuntoInicial()));
            lstResultados.Add(Reportar("Punto final igual al ultimo punto de control", ProbarPuntoFinal()));
            lstResultados.Add(Reportar("Vector de nodos para cuatro puntos y grado dos", ProbarVectorNodos()));
            lstResultados.Add(Reportar("Suma de funciones base igual a uno", ProbarSumaFuncionesBase()));
            lstResultados.Add(Reportar("Valor de la curva cuadratica en t = 0.5", ProbarCurvaCuadratica()));
            lstResultados.Add(Reportar("Segmentos rectos con grado uno", ProbarCurvaLineal()));
            lstResultados.Add(Reportar("Continuidad de puntos consecutivos", ProbarContinuidad()));
            lstResultados.Add(Reportar("Cambiar punto de control modifica la curva", ProbarCambiarPuntoControl()));
            lstResultados.Add(Reportar("Agregar punto de control regenera los nodos", ProbarAgregarPuntoControl()));
            return lstResultados;
        }

        private string Reportar(string strNombre, bool blnResultado)
        {
            return (blnResultado ? "[OK] " : "[FALLO] ") + strNombre;
        }

        private bool SonIguales(Punto2D objPunto, double dblX, double dblY)
        {
            return Math.Abs(objPunto.DblX - dblX) < DblTolerancia &&
                   Math.Abs(objPunto.DblY - dblY) < DblTolerancia;
        }

        private bool SonIguales(double dblValor, double dblEsperado)
        {
            return Math.Abs(dblValor - dblEsperado) < DblTolerancia;
        }

        private CurvaBSpline CrearCurvaCuadratica()
        {
            List<PuntoControl> lstPuntos = new List<PuntoControl>
            {
                new PuntoControl(0, 0),
                new PuntoControl(1, 2),
                new PuntoControl(3, 3),
                new PuntoControl(4, 0)
            };
            return new CurvaBSpline(lstPuntos, 2);
        }

        private bool ProbarPuntoInicial()
        {
            return SonIguales(CrearCurvaCuadratica().CalcularPunto(0), 0, 0);
        }

        private bool ProbarPuntoFinal()
        {
            return SonIguales(CrearCurvaCuadratica().CalcularPunto(1), 4, 0);
        }

        private bool ProbarVectorNodos()
        {
            double[] arrEsperados = { 0, 0, 0, 0.5, 1, 1, 1 };
            double[] arrNodos = CrearCurvaCuadratica().ArrNodos;
            if (arrNodos.Length != arrEsperados.Length)
            {
                return false;
            }

            for (int intI = 0; intI < arrEsperados.Length; intI++)
            {
                if (!SonIguales(arrNodos[intI], arrEsperados[intI]))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ProbarSumaFuncionesBase()
        {
            CurvaBSpline objCurva = CrearCurvaCuadratica();
            double[] arrValoresT = { 0, 0.3, 0.5, 0.8, 1 };

            foreach (double dblT in arrValoresT)
            {
                double dblSuma = 0;
                for (int intI = 0; intI < objCurva.LstPuntosControl.Count; intI++)
                {
                    dblSuma += objCurva.CalcularFuncionBase(intI, objCurva.IntGrado, dblT);
                }

                if (!SonIguales(dblSuma, 1))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ProbarCurvaCuadratica()
        {
            return SonIguales(CrearCurvaCuadratica().CalcularPunto(0.5), 2, 2.5);
        }

        private bool ProbarCurvaLineal()
        {
            List<PuntoControl> lstPuntos = new List<PuntoControl>
            {
                new PuntoControl(0, 0),
                new PuntoControl(2, 2),
                new PuntoControl(4, 0)
            };
            CurvaBSpline objCurva = new CurvaBSpline(lstPuntos, 1);
            return SonIguales(objCurva.CalcularPunto(0.25), 1, 1);
        }

        private bool ProbarContinuidad()
        {
            List<Punto2D> lstPuntos = CrearCurvaCuadratica().GenerarCurva(100);
            if (lstPuntos.Count != 101)
            {
                return false;
            }

            for (int intI = 1; intI < lstPuntos.Count; intI++)
            {
                double dblDistancia = Math.Sqrt(
                    Math.Pow(lstPuntos[intI].DblX - lstPuntos[intI - 1].DblX, 2) +
                    Math.Pow(lstPuntos[intI].DblY - lstPuntos[intI - 1].DblY, 2));
                if (dblDistancia >= 0.5)
                {
                    return false;
                }
            }

            return true;
        }

        private bool ProbarCambiarPuntoControl()
        {
            CurvaBSpline objCurva = CrearCurvaCuadratica();
            Punto2D objAntes = objCurva.CalcularPunto(0.5);
            objCurva.CambiarPuntoControl(1, 10, 10);
            Punto2D objDespues = objCurva.CalcularPunto(0.5);
            return !SonIguales(objDespues, objAntes.DblX, objAntes.DblY);
        }

        private bool ProbarAgregarPuntoControl()
        {
            CurvaBSpline objCurva = CrearCurvaCuadratica();
            objCurva.AgregarPuntoControl(5, 2);
            return objCurva.ArrNodos.Length == objCurva.LstPuntosControl.Count + objCurva.IntGrado + 1;
        }
    }
}
