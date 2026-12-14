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
