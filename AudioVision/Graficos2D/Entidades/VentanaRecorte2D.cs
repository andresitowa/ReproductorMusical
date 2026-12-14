namespace AudioVision.Graficos2D.Entidades
{
    /// <summary>
    /// Representa una ventana rectangular de recorte para algoritmos bidimensionales.
    /// </summary>
    public class VentanaRecorte2D
    {
        public int IntXMin { get; }
        public int IntYMin { get; }
        public int IntXMax { get; }
        public int IntYMax { get; }

        public int IntAncho => IntXMax - IntXMin;
        public int IntAlto => IntYMax - IntYMin;

        public VentanaRecorte2D(int intXMin, int intYMin, int intXMax, int intYMax)
        {
            IntXMin = Math.Min(intXMin, intXMax);
            IntYMin = Math.Min(intYMin, intYMax);
            IntXMax = Math.Max(intXMin, intXMax);
            IntYMax = Math.Max(intYMin, intYMax);
        }

        public bool ContienePunto(float fltX, float fltY)
        {
            return fltX >= IntXMin && fltX <= IntXMax && fltY >= IntYMin && fltY <= IntYMax;
        }
    }
}
