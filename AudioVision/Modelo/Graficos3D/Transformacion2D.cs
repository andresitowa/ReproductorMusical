using AudioVision.Modelo.Entidades;

namespace AudioVision.Modelo.Graficos3D
{
    public static class Transformacion2D
    {
        public static Punto2D Trasladar(Punto2D objPunto, double dblDx, double dblDy)
        {
            return new Punto2D(objPunto.DblX + dblDx, objPunto.DblY + dblDy);
        }

        public static List<Punto2D> TrasladarFigura(List<Punto2D> lstPuntos, double dblDx, double dblDy)
        {
            List<Punto2D> lstPuntosTrasladados = new List<Punto2D>();
            foreach (Punto2D objPunto in lstPuntos)
            {
                lstPuntosTrasladados.Add(Trasladar(objPunto, dblDx, dblDy));
            }

            return lstPuntosTrasladados;
        }
    }
}
