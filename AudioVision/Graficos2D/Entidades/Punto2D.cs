namespace AudioVision.Graficos2D.Entidades
{
    /// <summary>
    /// Representa un punto bidimensional con coordenadas en punto flotante y utilidades de redondeo a píxel.
    /// </summary>
    public readonly struct Punto2D
    {
        public float FltX { get; }
        public float FltY { get; }

        public int IntXRedondeado => (int)MathF.Round(FltX);
        public int IntYRedondeado => (int)MathF.Round(FltY);

        public Punto2D(float fltX, float fltY)
        {
            FltX = fltX;
            FltY = fltY;
        }

        public Punto2D(int intX, int intY)
        {
            FltX = intX;
            FltY = intY;
        }

        public Point APoint()
        {
            return new Point(IntXRedondeado, IntYRedondeado);
        }

        public PointF APointF()
        {
            return new PointF(FltX, FltY);
        }

        public static Punto2D DesdePoint(Point ptoPunto)
        {
            return new Punto2D(ptoPunto.X, ptoPunto.Y);
        }

        public static Punto2D DesdePointF(PointF ptoPunto)
        {
            return new Punto2D(ptoPunto.X, ptoPunto.Y);
        }
    }
}
