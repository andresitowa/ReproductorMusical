namespace AudioVision.Graficos2D.Entidades
{
    /// <summary>
    /// Representa un polígono bidimensional definido por una lista ordenada de vértices.
    /// </summary>
    public class Poligono2D
    {
        public List<Punto2D> LstVertices { get; set; }
        public bool BlnCerrado { get; set; }
        public Color ClrColorBorde { get; set; }
        public Color? ClrColorRelleno { get; set; }

        public Poligono2D(Color clrColorBorde, Color? clrColorRelleno = null, bool blnCerrado = true)
        {
            LstVertices = new List<Punto2D>();
            ClrColorBorde = clrColorBorde;
            ClrColorRelleno = clrColorRelleno;
            BlnCerrado = blnCerrado;
        }

        public Poligono2D(IEnumerable<Punto2D> lstVertices, Color clrColorBorde, Color? clrColorRelleno = null, bool blnCerrado = true)
        {
            LstVertices = new List<Punto2D>(lstVertices ?? throw new ArgumentNullException(nameof(lstVertices)));
            ClrColorBorde = clrColorBorde;
            ClrColorRelleno = clrColorRelleno;
            BlnCerrado = blnCerrado;
        }

        public void AgregarVertice(float fltX, float fltY)
        {
            LstVertices.Add(new Punto2D(fltX, fltY));
        }

        public void AgregarVertice(Punto2D ptoVertice)
        {
            LstVertices.Add(ptoVertice);
        }

        public Punto2D CalcularCentroide()
        {
            if (LstVertices.Count == 0)
            {
                return new Punto2D(0f, 0f);
            }

            float fltSumaX = 0f;
            float fltSumaY = 0f;

            for (int intIndice = 0; intIndice < LstVertices.Count; intIndice++)
            {
                fltSumaX += LstVertices[intIndice].FltX;
                fltSumaY += LstVertices[intIndice].FltY;
            }

            return new Punto2D(fltSumaX / LstVertices.Count, fltSumaY / LstVertices.Count);
        }
    }
}
