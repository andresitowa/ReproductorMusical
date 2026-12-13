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

        public static Punto2D Rotar(Punto2D objPunto, double dblAnguloGrados)
        {
            double dblAnguloRadianes = dblAnguloGrados * Math.PI / 180;
            double dblCoseno = Math.Cos(dblAnguloRadianes);
            double dblSeno = Math.Sin(dblAnguloRadianes);
            double dblX = objPunto.DblX * dblCoseno - objPunto.DblY * dblSeno;
            double dblY = objPunto.DblX * dblSeno + objPunto.DblY * dblCoseno;
            return new Punto2D(dblX, dblY);
        }

        public static Punto2D RotarRespectoPunto(Punto2D objPunto, double dblAnguloGrados, Punto2D objReferencia)
        {
            Punto2D objPuntoTrasladado = Trasladar(objPunto, -objReferencia.DblX, -objReferencia.DblY);
            Punto2D objPuntoRotado = Rotar(objPuntoTrasladado, dblAnguloGrados);
            return Trasladar(objPuntoRotado, objReferencia.DblX, objReferencia.DblY);
        }

        public static List<Punto2D> RotarFigura(List<Punto2D> lstPuntos, double dblAnguloGrados, Punto2D objReferencia)
        {
            List<Punto2D> lstPuntosRotados = new List<Punto2D>();
            foreach (Punto2D objPunto in lstPuntos)
            {
                lstPuntosRotados.Add(RotarRespectoPunto(objPunto, dblAnguloGrados, objReferencia));
            }

            return lstPuntosRotados;
        }

        public static Punto2D Escalar(Punto2D objPunto, double dblSx, double dblSy)
        {
            return new Punto2D(objPunto.DblX * dblSx, objPunto.DblY * dblSy);
        }

        public static Punto2D EscalarRespectoPunto(Punto2D objPunto, double dblSx, double dblSy, Punto2D objReferencia)
        {
            Punto2D objPuntoTrasladado = Trasladar(objPunto, -objReferencia.DblX, -objReferencia.DblY);
            Punto2D objPuntoEscalado = Escalar(objPuntoTrasladado, dblSx, dblSy);
            return Trasladar(objPuntoEscalado, objReferencia.DblX, objReferencia.DblY);
        }

        public static List<Punto2D> EscalarFigura(List<Punto2D> lstPuntos, double dblSx, double dblSy, Punto2D objReferencia)
        {
            List<Punto2D> lstPuntosEscalados = new List<Punto2D>();
            foreach (Punto2D objPunto in lstPuntos)
            {
                lstPuntosEscalados.Add(EscalarRespectoPunto(objPunto, dblSx, dblSy, objReferencia));
            }

            return lstPuntosEscalados;
        }
    }
}
