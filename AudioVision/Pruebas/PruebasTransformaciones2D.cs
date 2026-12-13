using AudioVision.Modelo.Entidades;
using AudioVision.Modelo.Graficos3D;

namespace AudioVision.Pruebas
{
    public class PruebasTransformaciones2D
    {
        private const double DblTolerancia = 0.0001;

        public List<string> EjecutarPruebas()
        {
            List<string> lstResultados = new List<string>();
            lstResultados.Add(Reportar("Trasladar desplaza un punto", ProbarTrasladar()));
            lstResultados.Add(Reportar("TrasladarFigura desplaza todos los puntos", ProbarTrasladarFigura()));
            lstResultados.Add(Reportar("Rotar un punto 90 grados", ProbarRotar90Grados()));
            lstResultados.Add(Reportar("Rotar un punto 180 grados", ProbarRotar180Grados()));
            lstResultados.Add(Reportar("Rotar un punto 45 grados", ProbarRotar45Grados()));
            lstResultados.Add(Reportar("Rotar respecto a un punto de referencia", ProbarRotarRespectoPunto()));
            lstResultados.Add(Reportar("Escalar un punto respecto al origen", ProbarEscalar()));
            lstResultados.Add(Reportar("Escalar respecto a un punto de referencia", ProbarEscalarRespectoPunto()));
            lstResultados.Add(Reportar("Rotar 360 grados conserva el punto", ProbarRotar360Grados()));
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

        private bool ProbarTrasladar()
        {
            Punto2D objResultado = Transformacion2D.Trasladar(new Punto2D(2, 3), 5, -1);
            return SonIguales(objResultado, 7, 2);
        }

        private bool ProbarTrasladarFigura()
        {
            List<Punto2D> lstPuntos = new List<Punto2D>
            {
                new Punto2D(2, 3),
                new Punto2D(-1, 4)
            };
            List<Punto2D> lstResultado = Transformacion2D.TrasladarFigura(lstPuntos, 5, -1);
            return lstResultado.Count == 2 &&
                   SonIguales(lstResultado[0], 7, 2) &&
                   SonIguales(lstResultado[1], 4, 3);
        }

        private bool ProbarRotar90Grados()
        {
            Punto2D objResultado = Transformacion2D.Rotar(new Punto2D(1, 0), 90);
            return SonIguales(objResultado, 0, 1);
        }

        private bool ProbarRotar180Grados()
        {
            Punto2D objResultado = Transformacion2D.Rotar(new Punto2D(1, 0), 180);
            return SonIguales(objResultado, -1, 0);
        }

        private bool ProbarRotar45Grados()
        {
            Punto2D objResultado = Transformacion2D.Rotar(new Punto2D(1, 1), 45);
            return SonIguales(objResultado, 0, 1.41421);
        }

        private bool ProbarRotarRespectoPunto()
        {
            Punto2D objResultado = Transformacion2D.RotarRespectoPunto(new Punto2D(2, 1), 90, new Punto2D(1, 1));
            return SonIguales(objResultado, 1, 2);
        }

        private bool ProbarEscalar()
        {
            Punto2D objResultado = Transformacion2D.Escalar(new Punto2D(2, 3), 2, 3);
            return SonIguales(objResultado, 4, 9);
        }

        private bool ProbarEscalarRespectoPunto()
        {
            Punto2D objResultado = Transformacion2D.EscalarRespectoPunto(new Punto2D(3, 3), 2, 2, new Punto2D(1, 1));
            return SonIguales(objResultado, 5, 5);
        }

        private bool ProbarRotar360Grados()
        {
            Punto2D objOriginal = new Punto2D(2.5, -3);
            Punto2D objResultado = Transformacion2D.Rotar(objOriginal, 360);
            return SonIguales(objResultado, objOriginal.DblX, objOriginal.DblY);
        }
    }
}
