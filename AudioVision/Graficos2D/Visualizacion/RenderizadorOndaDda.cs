using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Modelo;

namespace AudioVision.Graficos2D.Visualizacion
{
    /// <summary>
    /// Renderiza la forma de onda del audio conectando muestras de amplitud en el tiempo mediante DDA.
    /// </summary>
    public class RenderizadorOndaDda
    {
        public void Dibujar(
            LienzoBitmap objLienzo,
            VentanaRecorte2D objVentana,
            DatosAudio objDatosAudio,
            AlgoritmoDda objDda,
            ConstructorPoligonos2D objPoligonos,
            Color clrColorOnda,
            Color clrColorMarco)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objVentana);
            ArgumentNullException.ThrowIfNull(objDatosAudio);
            ArgumentNullException.ThrowIfNull(objDda);
            ArgumentNullException.ThrowIfNull(objPoligonos);

            // Marco del área de onda
            Poligono2D objMarco = ConstructorPoligonos2D.CrearRectangulo(
                objVentana.IntXMin,
                objVentana.IntYMin,
                objVentana.IntAncho + 1,
                objVentana.IntAlto + 1,
                clrColorMarco);
            objPoligonos.DibujarPoligono(objLienzo, objMarco);

            int intCentroY = objVentana.IntYMin + (objVentana.IntAlto / 2);
            int intInicioX = objVentana.IntXMin + 1;
            int intFinX = objVentana.IntXMax - 1;

            if (intFinX <= intInicioX || objVentana.IntAlto < 6)
            {
                return;
            }

            // Línea de referencia central (amplitud 0)
            Color clrEjeBase = Color.FromArgb(46, 74, 96);
            objDda.DibujarLinea(objLienzo, intInicioX, intCentroY, intFinX, intCentroY, clrEjeBase);

            float[] arrMuestras = objDatosAudio.ArrMuestrasOnda;
            if (arrMuestras is null || arrMuestras.Length < 2)
            {
                objDda.DibujarLinea(objLienzo, intInicioX, intCentroY, intFinX, intCentroY, clrColorOnda);
                return;
            }

            int intAnchoInterior = intFinX - intInicioX;
            float fltAmplitudMaxima = Math.Max(4f, (objVentana.IntAlto / 2f) - 4f);
            int intCantidadPuntos = Math.Min(arrMuestras.Length, Math.Max(2, intAnchoInterior));
            float fltPasoMuestra = (float)(arrMuestras.Length - 1) / (intCantidadPuntos - 1);

            float fltXAnterior = intInicioX;
            float fltYAnterior = intCentroY - (arrMuestras[0] * fltAmplitudMaxima);

            for (int intIndice = 1; intIndice < intCantidadPuntos; intIndice++)
            {
                int intIndiceMuestra = Math.Min(arrMuestras.Length - 1, (int)MathF.Round(intIndice * fltPasoMuestra));
                float fltProgreso = (float)intIndice / (intCantidadPuntos - 1);
                float fltXActual = intInicioX + (fltProgreso * intAnchoInterior);
                float fltYActual = intCentroY - (arrMuestras[intIndiceMuestra] * fltAmplitudMaxima);

                objDda.DibujarLinea(objLienzo, fltXAnterior, fltYAnterior, fltXActual, fltYActual, clrColorOnda);

                fltXAnterior = fltXActual;
                fltYAnterior = fltYActual;
            }
        }
    }
}
