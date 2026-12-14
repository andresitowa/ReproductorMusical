using AudioVision.Graficos2D.Entidades;

namespace AudioVision.Graficos2D.Rasterizacion
{
    /// <summary>
    /// Construye y rasteriza contornos de polígonos bidimensionales mediante algoritmos de línea propios.
    /// </summary>
    public class ConstructorPoligonos2D
    {
        private readonly AlgoritmoBresenham _objBresenham;
        private readonly AlgoritmoDda _objDda;

        public ConstructorPoligonos2D()
            : this(new AlgoritmoBresenham(), new AlgoritmoDda())
        {
        }

        public ConstructorPoligonos2D(AlgoritmoBresenham objBresenham, AlgoritmoDda objDda)
        {
            _objBresenham = objBresenham ?? throw new ArgumentNullException(nameof(objBresenham));
            _objDda = objDda ?? throw new ArgumentNullException(nameof(objDda));
        }

        public int DibujarPoligono(LienzoBitmap objLienzo, Poligono2D objPoligono)
        {
            return DibujarPoligonoInterno(objLienzo, objPoligono, blnUsarDda: false);
        }

        public int DibujarPoligonoDda(LienzoBitmap objLienzo, Poligono2D objPoligono)
        {
            return DibujarPoligonoInterno(objLienzo, objPoligono, blnUsarDda: true);
        }

        private int DibujarPoligonoInterno(LienzoBitmap objLienzo, Poligono2D objPoligono, bool blnUsarDda)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objPoligono);

            IReadOnlyList<Punto2D> lstVertices = objPoligono.LstVertices;
            if (lstVertices.Count == 0)
            {
                return 0;
            }

            if (lstVertices.Count == 1)
            {
                return objLienzo.EstablecerPixel(
                    lstVertices[0].IntXRedondeado,
                    lstVertices[0].IntYRedondeado,
                    objPoligono.ClrColorBorde) ? 1 : 0;
            }

            int intTotalPixeles = 0;

            for (int intIndice = 0; intIndice < lstVertices.Count - 1; intIndice++)
            {
                intTotalPixeles += TrazarArista(
                    objLienzo,
                    lstVertices[intIndice],
                    lstVertices[intIndice + 1],
                    objPoligono.ClrColorBorde,
                    blnUsarDda);
            }

            if (objPoligono.BlnCerrado && lstVertices.Count >= 3)
            {
                intTotalPixeles += TrazarArista(
                    objLienzo,
                    lstVertices[lstVertices.Count - 1],
                    lstVertices[0],
                    objPoligono.ClrColorBorde,
                    blnUsarDda);
            }

            return intTotalPixeles;
        }

        private int TrazarArista(
            LienzoBitmap objLienzo,
            Punto2D ptoInicio,
            Punto2D ptoFin,
            Color clrColor,
            bool blnUsarDda)
        {
            int intX0 = ptoInicio.IntXRedondeado;
            int intY0 = ptoInicio.IntYRedondeado;
            int intX1 = ptoFin.IntXRedondeado;
            int intY1 = ptoFin.IntYRedondeado;

            return blnUsarDda
                ? _objDda.DibujarLinea(objLienzo, intX0, intY0, intX1, intY1, clrColor)
                : _objBresenham.DibujarLinea(objLienzo, intX0, intY0, intX1, intY1, clrColor);
        }

        public static Poligono2D CrearRectangulo(
            int intX,
            int intY,
            int intAncho,
            int intAlto,
            Color clrBorde,
            Color? clrRelleno = null)
        {
            int intXFin = intX + Math.Max(0, intAncho - 1);
            int intYFin = intY + Math.Max(0, intAlto - 1);

            List<Punto2D> lstVertices = new List<Punto2D>(4)
            {
                new Punto2D(intX, intY),
                new Punto2D(intXFin, intY),
                new Punto2D(intXFin, intYFin),
                new Punto2D(intX, intYFin)
            };

            return new Poligono2D(lstVertices, clrBorde, clrRelleno, blnCerrado: true);
        }

        public static Poligono2D CrearPoligonoRegular(
            Punto2D ptoCentro,
            float fltRadio,
            int intCantidadLados,
            float fltAnguloRadianes,
            Color clrBorde,
            Color? clrRelleno = null)
        {
            int intLadosSeguros = Math.Max(3, intCantidadLados);
            float fltRadioSeguro = Math.Max(0f, fltRadio);
            List<Punto2D> lstVertices = new List<Punto2D>(intLadosSeguros);
            float fltPasoAngular = (2f * MathF.PI) / intLadosSeguros;

            for (int intIndice = 0; intIndice < intLadosSeguros; intIndice++)
            {
                float fltAngulo = fltAnguloRadianes + (intIndice * fltPasoAngular);
                float fltX = ptoCentro.FltX + (fltRadioSeguro * MathF.Cos(fltAngulo));
                float fltY = ptoCentro.FltY + (fltRadioSeguro * MathF.Sin(fltAngulo));
                lstVertices.Add(new Punto2D(fltX, fltY));
            }

            return new Poligono2D(lstVertices, clrBorde, clrRelleno, blnCerrado: true);
        }
    }
}
