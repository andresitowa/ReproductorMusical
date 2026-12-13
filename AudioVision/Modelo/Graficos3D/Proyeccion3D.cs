using AudioVision.Modelo;
using AudioVision.Modelo.Entidades;

namespace AudioVision.Modelo.Graficos3D
{
    public class Proyeccion3D
    {
        private const double DblProfundidadMinima = 0.0001;

        public double DblDistancia { get; set; }
        public double DblCentroX { get; set; }
        public double DblCentroY { get; set; }

        public Proyeccion3D(double dblDistancia, double dblCentroX, double dblCentroY)
        {
            DblDistancia = dblDistancia;
            DblCentroX = dblCentroX;
            DblCentroY = dblCentroY;
        }

        public bool EsVisible(Vector3D objVertice)
        {
            return objVertice.FltZ + DblDistancia > DblProfundidadMinima;
        }

        // Proyecta un vertice visible sobre el plano de imagen.
        public bool Proyectar(Vector3D objVertice, out Punto2D objPunto)
        {
            if (!EsVisible(objVertice))
            {
                objPunto = new Punto2D(0, 0);
                return false;
            }

            double dblProfundidad = objVertice.FltZ + DblDistancia;
            double dblX = objVertice.FltX * DblDistancia / dblProfundidad + DblCentroX;
            double dblY = objVertice.FltY * DblDistancia / dblProfundidad + DblCentroY;
            objPunto = new Punto2D(dblX, dblY);
            return true;
        }
    }
}
