using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace AudioVision.Graficos2D.Rasterizacion
{
    /// <summary>
    /// Administra un lienzo de dibujo basado en manipulación directa de píxeles sobre un Bitmap.
    /// </summary>
    public class LienzoBitmap : IDisposable
    {
        private Bitmap _objBitmap;
        private int[] _arrPixeles;
        private bool _blnSincronizado;

        public int IntAncho { get; private set; }
        public int IntAlto { get; private set; }
        public Bitmap ObjBitmap => ObtenerBitmapActualizado();

        public LienzoBitmap(int intAncho, int intAlto)
        {
            IntAncho = Math.Max(1, intAncho);
            IntAlto = Math.Max(1, intAlto);
            _objBitmap = new Bitmap(IntAncho, IntAlto, PixelFormat.Format32bppArgb);
            _arrPixeles = new int[IntAncho * IntAlto];
            _blnSincronizado = false;
        }

        public void Redimensionar(int intNuevoAncho, int intNuevoAlto)
        {
            int intAnchoSeguro = Math.Max(1, intNuevoAncho);
            int intAltoSeguro = Math.Max(1, intNuevoAlto);

            if (intAnchoSeguro == IntAncho && intAltoSeguro == IntAlto)
            {
                return;
            }

            _objBitmap.Dispose();
            IntAncho = intAnchoSeguro;
            IntAlto = intAltoSeguro;
            _objBitmap = new Bitmap(IntAncho, IntAlto, PixelFormat.Format32bppArgb);
            _arrPixeles = new int[IntAncho * IntAlto];
            _blnSincronizado = false;
        }

        public bool EstaDentroLimites(int intX, int intY)
        {
            return intX >= 0 && intX < IntAncho && intY >= 0 && intY < IntAlto;
        }

        public bool EstablecerPixel(int intX, int intY, Color clrColor)
        {
            return EstablecerColorArgb(intX, intY, clrColor.ToArgb());
        }

        public bool EstablecerColorArgb(int intX, int intY, int intColorArgb)
        {
            if (!EstaDentroLimites(intX, intY))
            {
                return false;
            }

            _arrPixeles[(intY * IntAncho) + intX] = intColorArgb;
            _blnSincronizado = false;
            return true;
        }

        public Color ObtenerPixel(int intX, int intY)
        {
            if (!EstaDentroLimites(intX, intY))
            {
                return Color.Empty;
            }

            return Color.FromArgb(_arrPixeles[(intY * IntAncho) + intX]);
        }

        public int ObtenerColorArgb(int intX, int intY)
        {
            if (!EstaDentroLimites(intX, intY))
            {
                return 0;
            }

            return _arrPixeles[(intY * IntAncho) + intX];
        }

        public void Limpiar(Color clrColorFondo)
        {
            Array.Fill(_arrPixeles, clrColorFondo.ToArgb());
            _blnSincronizado = false;
        }

        /// <summary>
        /// Atenúa progresivamente los píxeles del lienzo hacia el color de fondo para lograr estelas luminosas fluidas.
        /// </summary>
        public void AtenuarHaciaFondo(Color clrColorFondo, float fltFactor)
        {
            float fltMezcla = Math.Clamp(fltFactor, 0.05f, 1.0f);
            if (fltMezcla >= 0.99f)
            {
                Limpiar(clrColorFondo);
                return;
            }

            int intFondoR = clrColorFondo.R;
            int intFondoG = clrColorFondo.G;
            int intFondoB = clrColorFondo.B;
            int intFondoArgb = clrColorFondo.ToArgb();
            int intMezcla256 = (int)MathF.Round(fltMezcla * 256f);
            int intInverso256 = 256 - intMezcla256;

            for (int intIndice = 0; intIndice < _arrPixeles.Length; intIndice++)
            {
                int intActual = _arrPixeles[intIndice];
                if (intActual == intFondoArgb)
                {
                    continue;
                }

                int intR = (((intActual >> 16) & 0xFF) * intInverso256 + (intFondoR * intMezcla256)) >> 8;
                int intG = (((intActual >> 8) & 0xFF) * intInverso256 + (intFondoG * intMezcla256)) >> 8;
                int intB = ((intActual & 0xFF) * intInverso256 + (intFondoB * intMezcla256)) >> 8;

                if (Math.Abs(intR - intFondoR) <= 2 && Math.Abs(intG - intFondoG) <= 2 && Math.Abs(intB - intFondoB) <= 2)
                {
                    _arrPixeles[intIndice] = intFondoArgb;
                }
                else
                {
                    _arrPixeles[intIndice] = (255 << 24) | (intR << 16) | (intG << 8) | intB;
                }
            }

            _blnSincronizado = false;
        }

        public Bitmap ObtenerBitmapActualizado()
        {
            if (!_blnSincronizado)
            {
                Rectangle objArea = new Rectangle(0, 0, IntAncho, IntAlto);
                BitmapData objDatosBitmap = _objBitmap.LockBits(objArea, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

                try
                {
                    Marshal.Copy(_arrPixeles, 0, objDatosBitmap.Scan0, _arrPixeles.Length);
                }
                finally
                {
                    _objBitmap.UnlockBits(objDatosBitmap);
                }

                _blnSincronizado = true;
            }

            return _objBitmap;
        }

        public int ContarPixelesDeColor(Color clrBuscado)
        {
            int intObjetivoArgb = clrBuscado.ToArgb();
            int intContador = 0;

            for (int intIndice = 0; intIndice < _arrPixeles.Length; intIndice++)
            {
                if (_arrPixeles[intIndice] == intObjetivoArgb)
                {
                    intContador++;
                }
            }

            return intContador;
        }

        public void Dispose()
        {
            _objBitmap.Dispose();
        }
    }
}
