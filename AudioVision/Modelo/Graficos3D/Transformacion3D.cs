using AudioVision.Modelo;

namespace AudioVision.Modelo.Graficos3D
{
    public static class Transformacion3D
    {
        public static Vector3D Trasladar(Vector3D objVertice, float fltDx, float fltDy, float fltDz)
        {
            return new Vector3D(
                objVertice.FltX + fltDx,
                objVertice.FltY + fltDy,
                objVertice.FltZ + fltDz);
        }

        public static void TrasladarModelo(Modelo3D objModelo, float fltDx, float fltDy, float fltDz)
        {
            for (int intI = 0; intI < objModelo.LstVertices.Count; intI++)
            {
                objModelo.LstVertices[intI] = Trasladar(objModelo.LstVertices[intI], fltDx, fltDy, fltDz);
            }
        }
    }
}
