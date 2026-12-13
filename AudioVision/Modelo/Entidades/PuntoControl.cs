namespace AudioVision.Modelo.Entidades
{
    /// <summary>
    /// Representa un punto de control editable de una curva paramétrica.
    /// </summary>
    public class PuntoControl
    {
        public Punto2D ObjPosicion { get; set; }
        public bool BlnSeleccionado { get; set; }

        public PuntoControl(double dblX, double dblY)
        {
            ObjPosicion = new Punto2D(dblX, dblY);
            BlnSeleccionado = false;
        }
    }
}
