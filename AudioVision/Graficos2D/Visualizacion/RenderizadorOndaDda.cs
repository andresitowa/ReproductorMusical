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
        private float[] _arrOndaGraves = Array.Empty<float>();
        private float[] _arrOndaMedios = Array.Empty<float>();
        private float[] _arrOndaAgudos = Array.Empty<float>();

        public void Dibujar(
            LienzoBitmap objLienzo,
            VentanaRecorte2D objVentana,
            DatosAudio objDatosAudio,
            AlgoritmoDda objDda,
            ConstructorPoligonos2D objPoligonos,
            RecortadorCohenSutherland objRecortadorLineas,
            Color clrColorOnda,
            Color clrColorMarco,
            bool blnDibujarMarco = true,
            float fltSensibilidad = 1.0f,
            float fltSuavizado = 0.0f,
            Color? clrEco = null,
            Color? clrMedios = null,
            Color? clrAgudos = null)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objVentana);
            ArgumentNullException.ThrowIfNull(objDatosAudio);
            ArgumentNullException.ThrowIfNull(objDda);
            ArgumentNullException.ThrowIfNull(objPoligonos);
            ArgumentNullException.ThrowIfNull(objRecortadorLineas);

            if (blnDibujarMarco)
            {
                Poligono2D objMarco = ConstructorPoligonos2D.CrearRectangulo(
                    objVentana.IntXMin,
                    objVentana.IntYMin,
                    objVentana.IntAncho + 1,
                    objVentana.IntAlto + 1,
                    clrColorMarco);
                objPoligonos.DibujarPoligono(objLienzo, objMarco);
            }

            int intCentroY = objVentana.IntYMin + (objVentana.IntAlto / 2);
            int intInicioX = objVentana.IntXMin + 1;
            int intFinX = objVentana.IntXMax - 1;

            if (intFinX <= intInicioX || objVentana.IntAlto < 6)
            {
                return;
            }

            // Línea de referencia central (amplitud 0)
            Color clrEjeBase = clrColorMarco;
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
            int intInicioTrigger = BuscarCruceCeroAscendente(arrMuestras);
            int intMuestrasDisponibles = Math.Max(2, arrMuestras.Length - intInicioTrigger);
            int intCantidadPuntos = Math.Min(intMuestrasDisponibles, Math.Max(2, intAnchoInterior));
            float fltAmplitudMaxima = Math.Max(4f, (objVentana.IntAlto / 2f) - 4f);
            float fltPasoMuestra = (float)(intMuestrasDisponibles - 1) / (intCantidadPuntos - 1);

            if (_arrOndaGraves.Length != intCantidadPuntos)
            {
                _arrOndaGraves = new float[intCantidadPuntos];
                _arrOndaMedios = new float[intCantidadPuntos];
                _arrOndaAgudos = new float[intCantidadPuntos];
            }

            float fltFactorLerp = fltSuavizado > 0f
                ? Math.Clamp(1.0f - (fltSuavizado * 0.68f), 0.22f, 1.0f)
                : 1.0f;
            float fltGananciaGraves = 0.72f + (objDatosAudio.FltEnergiaGraves * 0.85f);
            float fltGananciaMedios = 0.75f + (objDatosAudio.FltEnergiaMedios * 0.65f);
            float fltGananciaAgudos = 0.55f + (objDatosAudio.FltEnergiaAgudos * 1.35f);

            for (int intIndice = 0; intIndice < intCantidadPuntos; intIndice++)
            {
                int intIdxBase = Math.Min(arrMuestras.Length - 1, intInicioTrigger + (int)MathF.Round(intIndice * fltPasoMuestra));

                float fltSumaGraves = 0f;
                int intConteoGraves = 0;
                for (int intK = -4; intK <= 4; intK++)
                {
                    int intIdx = Math.Clamp(intIdxBase + intK, 0, arrMuestras.Length - 1);
                    fltSumaGraves += arrMuestras[intIdx];
                    intConteoGraves++;
                }

                float fltPasoBajo = fltSumaGraves / intConteoGraves;
                float fltMuestraMedia = (arrMuestras[Math.Max(0, intIdxBase - 1)] + arrMuestras[intIdxBase] + arrMuestras[Math.Min(arrMuestras.Length - 1, intIdxBase + 1)]) / 3f;
                float fltPasoAlto = arrMuestras[intIdxBase] - fltPasoBajo;

                _arrOndaGraves[intIndice] += ((fltPasoBajo * fltSensibilidad * fltGananciaGraves) - _arrOndaGraves[intIndice]) * fltFactorLerp;
                _arrOndaMedios[intIndice] += ((fltMuestraMedia * fltSensibilidad * fltGananciaMedios) - _arrOndaMedios[intIndice]) * fltFactorLerp;
                _arrOndaAgudos[intIndice] += ((fltPasoAlto * fltSensibilidad * fltGananciaAgudos) - _arrOndaAgudos[intIndice]) * Math.Min(1f, fltFactorLerp * 1.25f);
            }

            if (clrEco.HasValue)
            {
                DibujarTrazoOnda(objLienzo, objVentanaInterna, objDda, objRecortadorLineas, _arrOndaGraves, intInicioX, intAnchoInterior, intCentroY + 2, fltAmplitudMaxima, intCantidadPuntos, clrEco.Value);
            }

            // 3 trazos por banda: Agudos (detalle superior), Medios (cuerpo) y Graves (envolvente profunda)
            if (clrAgudos.HasValue)
            {
                DibujarTrazoOnda(objLienzo, objVentanaInterna, objDda, objRecortadorLineas, _arrOndaAgudos, intInicioX, intAnchoInterior, intCentroY, fltAmplitudMaxima * 0.85f, intCantidadPuntos, clrAgudos.Value);
            }

            if (clrMedios.HasValue)
            {
                DibujarTrazoOnda(objLienzo, objVentanaInterna, objDda, objRecortadorLineas, _arrOndaMedios, intInicioX, intAnchoInterior, intCentroY, fltAmplitudMaxima, intCantidadPuntos, clrMedios.Value);
            }

            DibujarTrazoOnda(objLienzo, objVentanaInterna, objDda, objRecortadorLineas, _arrOndaGraves, intInicioX, intAnchoInterior, intCentroY, fltAmplitudMaxima, intCantidadPuntos, clrColorOnda);
        }

        private static int BuscarCruceCeroAscendente(float[] arrMuestras)
        {
            int intLimite = Math.Max(1, arrMuestras.Length / 2);
            for (int intI = 1; intI < intLimite; intI++)
            {
                if (arrMuestras[intI - 1] <= 0f && arrMuestras[intI] > 0.004f)
                {
                    return intI;
                }
            }

            return 0;
        }

        private static void DibujarTrazoOnda(
            LienzoBitmap objLienzo,
            VentanaRecorte2D objVentanaInterna,
            AlgoritmoDda objDda,
            RecortadorCohenSutherland objRecortadorLineas,
            float[] arrValores,
            int intInicioX,
            int intAnchoInterior,
            int intCentroY,
            float fltAmplitudMaxima,
            int intCantidadPuntos,
            Color clrTrazo)
        {
            float fltXAnterior = intInicioX;
            float fltYAnterior = intCentroY - (arrValores[0] * fltAmplitudMaxima);

            for (int intIndice = 1; intIndice < intCantidadPuntos; intIndice++)
            {
                float fltProgreso = (float)intIndice / (intCantidadPuntos - 1);
                float fltXActual = intInicioX + (fltProgreso * intAnchoInterior);
                float fltYActual = intCentroY - (arrValores[intIndice] * fltAmplitudMaxima);

                float fltSegX0 = fltXAnterior;
                float fltSegY0 = fltYAnterior;
                float fltSegX1 = fltXActual;
                float fltSegY1 = fltYActual;

                if (objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltSegX0, ref fltSegY0, ref fltSegX1, ref fltSegY1))
                {
                    objDda.DibujarLinea(objLienzo, fltSegX0, fltSegY0, fltSegX1, fltSegY1, clrTrazo);
                }

                fltXAnterior = fltXActual;
                fltYAnterior = fltYActual;
            }
        }
    }
}
