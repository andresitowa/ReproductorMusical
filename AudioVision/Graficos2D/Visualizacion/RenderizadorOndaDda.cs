using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Recorte;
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
            RecortadorCohenSutherland objRecortadorLineas,
            Color clrColorOnda,
            Color clrColorMarco)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objVentana);
            ArgumentNullException.ThrowIfNull(objDatosAudio);
            ArgumentNullException.ThrowIfNull(objDda);
            ArgumentNullException.ThrowIfNull(objPoligonos);
            ArgumentNullException.ThrowIfNull(objRecortadorLineas);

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

            VentanaRecorte2D objVentanaInterna = new VentanaRecorte2D(
                objVentana.IntXMin + 1,
                objVentana.IntYMin + 1,
                objVentana.IntXMax - 1,
                objVentana.IntYMax - 1);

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

                float fltSegX0 = fltXAnterior;
                float fltSegY0 = fltYAnterior;
                float fltSegX1 = fltXActual;
                float fltSegY1 = fltYActual;

                if (objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltSegX0, ref fltSegY0, ref fltSegX1, ref fltSegY1))
                {
                    objDda.DibujarLinea(objLienzo, fltSegX0, fltSegY0, fltSegX1, fltSegY1, clrColorOnda);
                }

                fltXAnterior = fltXActual;
                fltYAnterior = fltYActual;
            }
        }
    }
}
