using AudioVision.Modelo;
using AudioVision.Modelo.Entidades;

namespace AudioVision.Modelo.Graficos3D
{
    public class Modelo3D
    {
        public List<Vector3D> LstVertices { get; set; }
        public List<Arista> LstAristas { get; set; }

        public Modelo3D()
        {
            LstVertices = new List<Vector3D>();
            LstAristas = new List<Arista>();
        }

        public int AgregarVertice(float fltX, float fltY, float fltZ)
        {
            int intIndice = LstVertices.Count;
            LstVertices.Add(new Vector3D(fltX, fltY, fltZ));
            return intIndice;
        }

        public void AgregarArista(int intInicio, int intFin)
        {
            LstAristas.Add(new Arista(intInicio, intFin));
        }

        public static Modelo3D CrearCubo(float fltTamano)
        {
            float fltMitad = fltTamano / 2;
            Modelo3D objModelo = new Modelo3D();

            objModelo.AgregarVertice(-fltMitad, -fltMitad, -fltMitad);
            objModelo.AgregarVertice(fltMitad, -fltMitad, -fltMitad);
            objModelo.AgregarVertice(fltMitad, fltMitad, -fltMitad);
            objModelo.AgregarVertice(-fltMitad, fltMitad, -fltMitad);
            objModelo.AgregarVertice(-fltMitad, -fltMitad, fltMitad);
            objModelo.AgregarVertice(fltMitad, -fltMitad, fltMitad);
            objModelo.AgregarVertice(fltMitad, fltMitad, fltMitad);
            objModelo.AgregarVertice(-fltMitad, fltMitad, fltMitad);

            objModelo.AgregarArista(0, 1);
            objModelo.AgregarArista(1, 2);
            objModelo.AgregarArista(2, 3);
            objModelo.AgregarArista(3, 0);
            objModelo.AgregarArista(4, 5);
            objModelo.AgregarArista(5, 6);
            objModelo.AgregarArista(6, 7);
            objModelo.AgregarArista(7, 4);
            objModelo.AgregarArista(0, 4);
            objModelo.AgregarArista(1, 5);
            objModelo.AgregarArista(2, 6);
            objModelo.AgregarArista(3, 7);

            return objModelo;
        }

        public static Modelo3D CrearPiramide(float fltTamano)
        {
            float fltMitad = fltTamano / 2;
            Modelo3D objModelo = new Modelo3D();

            objModelo.AgregarVertice(-fltMitad, fltMitad, -fltMitad);
            objModelo.AgregarVertice(fltMitad, fltMitad, -fltMitad);
            objModelo.AgregarVertice(fltMitad, fltMitad, fltMitad);
            objModelo.AgregarVertice(-fltMitad, fltMitad, fltMitad);
            objModelo.AgregarVertice(0, -fltMitad, 0);

            objModelo.AgregarArista(0, 1);
            objModelo.AgregarArista(1, 2);
            objModelo.AgregarArista(2, 3);
            objModelo.AgregarArista(3, 0);
            objModelo.AgregarArista(0, 4);
            objModelo.AgregarArista(1, 4);
            objModelo.AgregarArista(2, 4);
            objModelo.AgregarArista(3, 4);

            return objModelo;
        }
    }
}
