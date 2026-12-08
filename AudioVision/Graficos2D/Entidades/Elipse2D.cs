namespace AudioVision.Graficos2D.Entidades
{
    /// <summary>
    /// Representa una elipse bidimensional con centro, semiejes horizontal y vertical, borde y relleno opcional.
    /// </summary>
    public class Elipse2D
    {
        private int _intRadioX;
        private int _intRadioY;

        public Punto2D PtoCentro { get; set; }

        public int IntRadioX
        {
            get => _intRadioX;
            set => _intRadioX = Math.Max(0, value);
        }

        public int IntRadioY
        {
            get => _intRadioY;
            set => _intRadioY = Math.Max(0, value);
        }

        public Color ClrColorBorde { get; set; }
        public Color? ClrColorRelleno { get; set; }

        public Elipse2D(Punto2D ptoCentro, int intRadioX, int intRadioY, Color clrColorBorde, Color? clrColorRelleno = null)
        {
            PtoCentro = ptoCentro;
            _intRadioX = Math.Max(0, intRadioX);
            _intRadioY = Math.Max(0, intRadioY);
            ClrColorBorde = clrColorBorde;
            ClrColorRelleno = clrColorRelleno;
        }
    }
}
