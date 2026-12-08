namespace AudioVision.Graficos2D.Entidades
{
    /// <summary>
    /// Representa una circunferencia bidimensional con centro, radio y colores de borde y relleno opcional.
    /// </summary>
    public class Circulo2D
    {
        private int _intRadio;

        public Punto2D PtoCentro { get; set; }

        public int IntRadio
        {
            get => _intRadio;
            set => _intRadio = Math.Max(0, value);
        }

        public Color ClrColorBorde { get; set; }
        public Color? ClrColorRelleno { get; set; }

        public Circulo2D(Punto2D ptoCentro, int intRadio, Color clrColorBorde, Color? clrColorRelleno = null)
        {
            PtoCentro = ptoCentro;
            _intRadio = Math.Max(0, intRadio);
            ClrColorBorde = clrColorBorde;
            ClrColorRelleno = clrColorRelleno;
        }
    }
}
