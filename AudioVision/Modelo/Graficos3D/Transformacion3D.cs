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

        public static Vector3D RotarX(Vector3D objVertice, double dblAnguloGrados)
        {
            double dblAnguloRadianes = dblAnguloGrados * Math.PI / 180;
            double dblCoseno = Math.Cos(dblAnguloRadianes);
            double dblSeno = Math.Sin(dblAnguloRadianes);
            float fltY = (float)(objVertice.FltY * dblCoseno - objVertice.FltZ * dblSeno);
            float fltZ = (float)(objVertice.FltY * dblSeno + objVertice.FltZ * dblCoseno);
            return new Vector3D(objVertice.FltX, fltY, fltZ);
        }

        public static void RotarModeloX(Modelo3D objModelo, double dblAnguloGrados)
        {
            for (int intI = 0; intI < objModelo.LstVertices.Count; intI++)
            {
                objModelo.LstVertices[intI] = RotarX(objModelo.LstVertices[intI], dblAnguloGrados);
            }
        }

        public static Vector3D RotarY(Vector3D objVertice, double dblAnguloGrados)
        {
            double dblAnguloRadianes = dblAnguloGrados * Math.PI / 180;
            double dblCoseno = Math.Cos(dblAnguloRadianes);
            double dblSeno = Math.Sin(dblAnguloRadianes);
            float fltX = (float)(objVertice.FltX * dblCoseno + objVertice.FltZ * dblSeno);
            float fltZ = (float)(-objVertice.FltX * dblSeno + objVertice.FltZ * dblCoseno);
            return new Vector3D(fltX, objVertice.FltY, fltZ);
        }

        public static void RotarModeloY(Modelo3D objModelo, double dblAnguloGrados)
        {
            for (int intI = 0; intI < objModelo.LstVertices.Count; intI++)
            {
                objModelo.LstVertices[intI] = RotarY(objModelo.LstVertices[intI], dblAnguloGrados);
            }
        }

        public static Vector3D RotarZ(Vector3D objVertice, double dblAnguloGrados)
        {
            double dblAnguloRadianes = dblAnguloGrados * Math.PI / 180;
            double dblCoseno = Math.Cos(dblAnguloRadianes);
            double dblSeno = Math.Sin(dblAnguloRadianes);
            float fltX = (float)(objVertice.FltX * dblCoseno - objVertice.FltY * dblSeno);
            float fltY = (float)(objVertice.FltX * dblSeno + objVertice.FltY * dblCoseno);
            return new Vector3D(fltX, fltY, objVertice.FltZ);
        }

        public static void RotarModeloZ(Modelo3D objModelo, double dblAnguloGrados)
        {
            for (int intI = 0; intI < objModelo.LstVertices.Count; intI++)
            {
                objModelo.LstVertices[intI] = RotarZ(objModelo.LstVertices[intI], dblAnguloGrados);
            }
        }

        public static Vector3D Escalar(Vector3D objVertice, float fltSx, float fltSy, float fltSz)
        {
            return new Vector3D(
                objVertice.FltX * fltSx,
                objVertice.FltY * fltSy,
                objVertice.FltZ * fltSz);
        }

        public static void EscalarModelo(Modelo3D objModelo, float fltSx, float fltSy, float fltSz)
        {
            for (int intI = 0; intI < objModelo.LstVertices.Count; intI++)
            {
                objModelo.LstVertices[intI] = Escalar(objModelo.LstVertices[intI], fltSx, fltSy, fltSz);
            }
        }
    }
}
