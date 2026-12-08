namespace AudioVision.Graficos2D.Entidades
{
    /// <summary>
    /// Representa un segmento de línea bidimensional definido por un punto inicial, un punto final y un color.
    /// </summary>
    public class Linea2D
    {
        public Punto2D PtoInicio { get; set; }
        public Punto2D PtoFin { get; set; }
        public Color ClrColor { get; set; }

        public Linea2D(Punto2D ptoInicio, Punto2D ptoFin, Color clrColor)
        {
            PtoInicio = ptoInicio;
            PtoFin = ptoFin;
            ClrColor = clrColor;
        }

        public Linea2D(float fltX0, float fltY0, float fltX1, float fltY1, Color clrColor)
            : this(new Punto2D(fltX0, fltY0), new Punto2D(fltX1, fltY1), clrColor)
        {
        }
    }
}
