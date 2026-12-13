namespace AudioVision.Modelo.Entidades
{
    /// <summary>
    /// Representa un punto en el plano bidimensional.
    /// </summary>
    public struct Punto2D
    {
        public double DblX { get; set; }
        public double DblY { get; set; }

        public Punto2D(double dblX, double dblY)
        {
            DblX = dblX;
            DblY = dblY;
        }
    }
}
