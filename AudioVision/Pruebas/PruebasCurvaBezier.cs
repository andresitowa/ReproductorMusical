using AudioVision.Modelo.Curvas;
using AudioVision.Modelo.Entidades;

namespace AudioVision.Pruebas
{
    /// <summary>
    /// Pruebas de la curva de Bezier comparando con valores calculados a mano.
    /// </summary>
    public class PruebasCurvaBezier
    {
        private const double DblTolerancia = 0.0001;

        // Ejecuta todas las pruebas y devuelve el resultado de cada una
        public List<string> EjecutarPruebas()
        {
            List<string> lstResultados = new List<string>();
            lstResultados.Add(Reportar("Punto inicial igual al primer punto de control", ProbarPuntoInicial()));
            lstResultados.Add(Reportar("Punto final igual al ultimo punto de control", ProbarPuntoFinal()));
            lstResultados.Add(Reportar("Curva lineal en t = 0.5", ProbarCurvaLineal()));
            lstResultados.Add(Reportar("Curva cuadratica en t = 0.5", ProbarCurvaCuadratica()));
            lstResultados.Add(Reportar("Curva cubica en t = 0.5", ProbarCurvaCubica()));
            lstResultados.Add(Reportar("Suma de bases de Bernstein igual a 1", ProbarSumaBernstein()));
            lstResultados.Add(Reportar("Generacion de puntos consecutivos", ProbarGenerarCurva()));
            return lstResultados;
        }

        private string Reportar(string strNombre, bool blnResultado)
        {
            return (blnResultado ? "[OK] " : "[FALLO] ") + strNombre;
        }

        private bool SonIguales(Punto2D objPunto, double dblX, double dblY)
        {
            return Math.Abs(objPunto.DblX - dblX) < DblTolerancia && Math.Abs(objPunto.DblY - dblY) < DblTolerancia;
        }

        private CurvaBezier CrearCurvaCubica()
        {
            List<PuntoControl> lstPuntos = new List<PuntoControl>
            {
                new PuntoControl(0, 0),
                new PuntoControl(1, 2),
                new PuntoControl(3, 3),
                new PuntoControl(4, 0)
            };
            return new CurvaBezier(lstPuntos);
        }

        private bool ProbarPuntoInicial()
        {
            return SonIguales(CrearCurvaCubica().CalcularPunto(0), 0, 0);
        }

        private bool ProbarPuntoFinal()
        {
            return SonIguales(CrearCurvaCubica().CalcularPunto(1), 4, 0);
        }

        private bool ProbarCurvaLineal()
        {
            CurvaBezier objCurva = new CurvaBezier(new List<PuntoControl> { new PuntoControl(0, 0), new PuntoControl(10, 10) });
            return SonIguales(objCurva.CalcularPunto(0.5), 5, 5);
        }

        private bool ProbarCurvaCuadratica()
        {
            CurvaBezier objCurva = new CurvaBezier(new List<PuntoControl> { new PuntoControl(0, 0), new PuntoControl(1, 2), new PuntoControl(2, 0) });
            return SonIguales(objCurva.CalcularPunto(0.5), 1, 1);
        }

        private bool ProbarCurvaCubica()
        {
            return SonIguales(CrearCurvaCubica().CalcularPunto(0.5), 2, 1.875);
        }

        private bool ProbarSumaBernstein()
        {
            CurvaBezier objCurva = CrearCurvaCubica();
            double dblSuma = 0;
            for (int intI = 0; intI <= 3; intI++)
            {
                dblSuma += objCurva.CalcularBernstein(intI, 3, 0.3);
            }
            return Math.Abs(dblSuma - 1) < DblTolerancia;
        }

        private bool ProbarGenerarCurva()
        {
            List<Punto2D> lstPuntos = CrearCurvaCubica().GenerarCurva(10);
            return lstPuntos.Count == 11 && SonIguales(lstPuntos[0], 0, 0) && SonIguales(lstPuntos[10], 4, 0);
        }
    }
}
