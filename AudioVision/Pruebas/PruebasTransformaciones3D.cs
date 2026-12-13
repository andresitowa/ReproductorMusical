using AudioVision.Modelo;
using AudioVision.Modelo.Graficos3D;

namespace AudioVision.Pruebas
{
    public class PruebasTransformaciones3D
    {
        private const double DblTolerancia = 0.001;

        public List<string> EjecutarPruebas()
        {
            List<string> lstResultados = new List<string>();
            lstResultados.Add(Reportar("Cubo con ocho vertices y doce aristas", ProbarCrearCubo()));
            lstResultados.Add(Reportar("Trasladar mueve un vertice", ProbarTrasladar()));
            lstResultados.Add(Reportar("TrasladarModelo mueve todos los vertices", ProbarTrasladarModelo()));
            lstResultados.Add(Reportar("RotarX 90 grados", ProbarRotarX()));
            lstResultados.Add(Reportar("RotarY 90 grados", ProbarRotarY()));
            lstResultados.Add(Reportar("RotarZ 90 grados", ProbarRotarZ()));
            lstResultados.Add(Reportar("RotarX 360 grados conserva el vertice", ProbarRotarX360()));
            lstResultados.Add(Reportar("RotarY 360 grados conserva el vertice", ProbarRotarY360()));
            lstResultados.Add(Reportar("RotarZ 360 grados conserva el vertice", ProbarRotarZ360()));
            lstResultados.Add(Reportar("Escalar duplica las coordenadas", ProbarEscalarAumenta()));
            lstResultados.Add(Reportar("Escalar reduce las coordenadas a la mitad", ProbarEscalarReduce()));
            lstResultados.Add(Reportar("EscalarModelo duplica las coordenadas del cubo", ProbarEscalarModelo()));
            lstResultados.Add(Reportar("RotarModelo aplica las rotaciones en los tres ejes", ProbarRotarModelo()));
            return lstResultados;
        }

        private string Reportar(string strNombre, bool blnResultado)
        {
            return (blnResultado ? "[OK] " : "[FALLO] ") + strNombre;
        }

        private bool SonIguales(Vector3D objVertice, double dblX, double dblY, double dblZ)
        {
            return Math.Abs(objVertice.FltX - dblX) < DblTolerancia &&
                   Math.Abs(objVertice.FltY - dblY) < DblTolerancia &&
                   Math.Abs(objVertice.FltZ - dblZ) < DblTolerancia;
        }

        private bool ProbarCrearCubo()
        {
            Modelo3D objModelo = Modelo3D.CrearCubo(2);
            return objModelo.LstVertices.Count == 8 && objModelo.LstAristas.Count == 12;
        }

        private bool ProbarTrasladar()
        {
            Vector3D objResultado = Transformacion3D.Trasladar(new Vector3D(1, 2, 3), 4, -2, 1);
            return SonIguales(objResultado, 5, 0, 4);
        }

        private bool ProbarTrasladarModelo()
        {
            Modelo3D objModelo = new Modelo3D();
            objModelo.AgregarVertice(1, 2, 3);
            objModelo.AgregarVertice(-1, 0, 2);
            Transformacion3D.TrasladarModelo(objModelo, 4, -2, 1);
            return objModelo.LstVertices.Count == 2 &&
                   SonIguales(objModelo.LstVertices[0], 5, 0, 4) &&
                   SonIguales(objModelo.LstVertices[1], 3, -2, 3);
        }

        private bool ProbarRotarX()
        {
            Vector3D objResultado = Transformacion3D.RotarX(new Vector3D(0, 1, 0), 90);
            return SonIguales(objResultado, 0, 0, 1);
        }

        private bool ProbarRotarY()
        {
            Vector3D objResultado = Transformacion3D.RotarY(new Vector3D(0, 0, 1), 90);
            return SonIguales(objResultado, 1, 0, 0);
        }

        private bool ProbarRotarZ()
        {
            Vector3D objResultado = Transformacion3D.RotarZ(new Vector3D(1, 0, 0), 90);
            return SonIguales(objResultado, 0, 1, 0);
        }

        private bool ProbarRotarX360()
        {
            Vector3D objVertice = new Vector3D(1, -2, 3);
            return SonIguales(Transformacion3D.RotarX(objVertice, 360), 1, -2, 3);
        }

        private bool ProbarRotarY360()
        {
            Vector3D objVertice = new Vector3D(1, -2, 3);
            return SonIguales(Transformacion3D.RotarY(objVertice, 360), 1, -2, 3);
        }

        private bool ProbarRotarZ360()
        {
            Vector3D objVertice = new Vector3D(1, -2, 3);
            return SonIguales(Transformacion3D.RotarZ(objVertice, 360), 1, -2, 3);
        }

        private bool ProbarEscalarAumenta()
        {
            Vector3D objResultado = Transformacion3D.Escalar(new Vector3D(1, 2, 3), 2, 2, 2);
            return SonIguales(objResultado, 2, 4, 6);
        }

        private bool ProbarEscalarReduce()
        {
            Vector3D objResultado = Transformacion3D.Escalar(new Vector3D(1, 2, 3), 0.5f, 0.5f, 0.5f);
            return SonIguales(objResultado, 0.5, 1, 1.5);
        }

        private bool ProbarEscalarModelo()
        {
            Modelo3D objModelo = Modelo3D.CrearCubo(2);
            List<Vector3D> lstVerticesOriginales = new List<Vector3D>(objModelo.LstVertices);
            Transformacion3D.EscalarModelo(objModelo, 2, 2, 2);

            if (objModelo.LstVertices.Count != lstVerticesOriginales.Count)
            {
                return false;
            }

            for (int intI = 0; intI < lstVerticesOriginales.Count; intI++)
            {
                Vector3D objOriginal = lstVerticesOriginales[intI];
                if (!SonIguales(objModelo.LstVertices[intI], objOriginal.FltX * 2, objOriginal.FltY * 2, objOriginal.FltZ * 2))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ProbarRotarModelo()
        {
            Modelo3D objModeloX = new Modelo3D();
            objModeloX.AgregarVertice(0, 1, 0);
            Transformacion3D.RotarModeloX(objModeloX, 90);

            Modelo3D objModeloY = new Modelo3D();
            objModeloY.AgregarVertice(0, 0, 1);
            Transformacion3D.RotarModeloY(objModeloY, 90);

            Modelo3D objModeloZ = new Modelo3D();
            objModeloZ.AgregarVertice(1, 0, 0);
            Transformacion3D.RotarModeloZ(objModeloZ, 90);

            return SonIguales(objModeloX.LstVertices[0], 0, 0, 1) &&
                   SonIguales(objModeloY.LstVertices[0], 1, 0, 0) &&
                   SonIguales(objModeloZ.LstVertices[0], 0, 1, 0);
        }
    }
}
