using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Recorte;
using AudioVision.Graficos2D.Relleno;
using AudioVision.Modelo;

namespace AudioVision.Graficos2D.Visualizacion
{
    /// <summary>
    /// Renderiza barras dinámicas del espectro de frecuencias FFT mediante polígonos propios y Flood Fill.
    /// </summary>
    public class RenderizadorEspectro2D
    {
        private float[] _arrBarrasSuavizadas;
        private float[] _arrPicos;

        public int IntCantidadBarras { get; private set; }

        public RenderizadorEspectro2D(int intCantidadBarras = 18)
        {
            IntCantidadBarras = Math.Max(4, intCantidadBarras);
            _arrBarrasSuavizadas = new float[IntCantidadBarras];
            _arrPicos = new float[IntCantidadBarras];
        }

        public void ConfigurarCantidadBarras(int intCantidadBarras)
        {
            int intNuevaCantidad = Math.Clamp(intCantidadBarras, 4, 64);
            if (intNuevaCantidad == IntCantidadBarras)
            {
                return;
            }

            IntCantidadBarras = intNuevaCantidad;
            _arrBarrasSuavizadas = new float[IntCantidadBarras];
            _arrPicos = new float[IntCantidadBarras];
        }

        public void Actualizar(
            DatosAudio objDatosAudio,
            double dblTiempoDelta,
            float fltSensibilidad = 1.0f,
            float fltSuavizado = 0.5f)
        {
            ArgumentNullException.ThrowIfNull(objDatosAudio);

            float[] arrEspectro = objDatosAudio.ArrEspectroFrecuencia ?? Array.Empty<float>();
            float fltFactorCaida = 5.2f + ((1.6f - 5.2f) * Math.Clamp(fltSuavizado, 0f, 1f));
            float fltCaida = Math.Clamp((float)(dblTiempoDelta * fltFactorCaida), 0.015f, 0.4f);
            float fltAtaque = Math.Clamp(1.0f - (fltSuavizado * 0.35f), 0.45f, 0.95f);

            for (int intBarra = 0; intBarra < IntCantidadBarras; intBarra++)
            {
                float fltMagnitudObjetivo = Math.Clamp(CalcularMagnitudBanda(objDatosAudio, arrEspectro, intBarra) * fltSensibilidad, 0f, 1.35f);

                if (fltMagnitudObjetivo >= _arrBarrasSuavizadas[intBarra])
                {
                    _arrBarrasSuavizadas[intBarra] += (fltMagnitudObjetivo - _arrBarrasSuavizadas[intBarra]) * fltAtaque;
                }
                else
                {
                    _arrBarrasSuavizadas[intBarra] = Math.Max(0f, _arrBarrasSuavizadas[intBarra] - fltCaida);
                }

                if (_arrBarrasSuavizadas[intBarra] >= _arrPicos[intBarra])
                {
                    _arrPicos[intBarra] = _arrBarrasSuavizadas[intBarra];
                }
                else
                {
                    _arrPicos[intBarra] = Math.Max(0f, _arrPicos[intBarra] - (fltCaida * 0.42f));
                }
            }
        }

        public void Dibujar(
            LienzoBitmap objLienzo,
            VentanaRecorte2D objVentana,
            ConstructorPoligonos2D objPoligonos,
            AlgoritmoBresenham objBresenham,
            AlgoritmoFloodFill objRelleno,
            RecortadorCohenSutherland objRecortadorLineas,
            RecortadorSutherlandHodgman objRecortadorPoligonos,
            Color clrColorPrimario,
            Color clrColorSecundario,
            Color clrColorMarco,
            bool blnDibujarMarco = true,
            bool blnModoEspejo = false,
            Color? clrColorAcento = null)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objVentana);
            ArgumentNullException.ThrowIfNull(objPoligonos);
            ArgumentNullException.ThrowIfNull(objBresenham);
            ArgumentNullException.ThrowIfNull(objRelleno);
            ArgumentNullException.ThrowIfNull(objRecortadorLineas);
            ArgumentNullException.ThrowIfNull(objRecortadorPoligonos);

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

            int intMargenInterior = 8;
            int intXInicio = objVentana.IntXMin + intMargenInterior;
            int intAnchoDisponible = objVentana.IntAncho - (2 * intMargenInterior);
            int intBaseY = objVentana.IntYMax - 6;
            int intAltoMaximo = Math.Max(10, objVentana.IntAlto - 16);

            if (intAnchoDisponible < IntCantidadBarras * 4)
            {
                return;
            }

            VentanaRecorte2D objVentanaInterna = new VentanaRecorte2D(
                objVentana.IntXMin + 1,
                objVentana.IntYMin + 1,
                objVentana.IntXMax - 1,
                objVentana.IntYMax - 1);

            int intEspacio = 4;
            int intAnchoBarra = Math.Max(3, (intAnchoDisponible - ((IntCantidadBarras - 1) * intEspacio)) / IntCantidadBarras);
            int intCentroY = (objVentana.IntYMin + objVentana.IntYMax) / 2;
            Color clrAcentoBanda = clrColorAcento ?? InterpolarColor(clrColorPrimario, clrColorSecundario, 0.5f);

            if (blnModoEspejo)
            {
                objBresenham.DibujarLinea(objLienzo, intXInicio, intCentroY, intXInicio + intAnchoDisponible, intCentroY, clrColorMarco);
            }

            // Marcas sutiles separando Graves | Medios | Agudos
            int intBarraCorte1 = Math.Max(1, IntCantidadBarras / 3);
            int intBarraCorte2 = Math.Max(intBarraCorte1 + 1, (IntCantidadBarras * 2) / 3);
            DibujarMarcaDivisionBanda(objLienzo, objVentanaInterna, objBresenham, objRecortadorLineas, intXInicio + (intBarraCorte1 * (intAnchoBarra + intEspacio)) - 2, clrColorMarco);
            DibujarMarcaDivisionBanda(objLienzo, objVentanaInterna, objBresenham, objRecortadorLineas, intXInicio + (intBarraCorte2 * (intAnchoBarra + intEspacio)) - 2, clrColorMarco);

            for (int intBarra = 0; intBarra < IntCantidadBarras; intBarra++)
            {
                float fltValor = _arrBarrasSuavizadas[intBarra];
                int intBarraX = intXInicio + (intBarra * (intAnchoBarra + intEspacio));
                int intAltoBarra = blnModoEspejo
                    ? Math.Max(4, (int)MathF.Round(fltValor * Math.Max(10, intAltoMaximo * 0.88f)))
                    : Math.Max(2, (int)MathF.Round(fltValor * intAltoMaximo));
                int intBarraY = blnModoEspejo
                    ? intCentroY - (intAltoBarra / 2)
                    : intBaseY - intAltoBarra + 1;

                float fltT = (float)intBarra / Math.Max(1, IntCantidadBarras - 1);
                Color clrBarra = fltT < 0.33f
                    ? InterpolarColor(clrColorPrimario, clrAcentoBanda, fltT / 0.33f * 0.35f)
                    : fltT < 0.66f
                        ? InterpolarColor(clrAcentoBanda, clrColorSecundario, ((fltT - 0.33f) / 0.33f) * 0.45f)
                        : InterpolarColor(clrAcentoBanda, clrColorSecundario, 0.55f + (((fltT - 0.66f) / 0.34f) * 0.45f));
                Color clrBordeBarra = fltT < 0.33f
                    ? clrColorPrimario
                    : fltT < 0.66f
                        ? clrAcentoBanda
                        : clrColorSecundario;

                Poligono2D objBarra = ConstructorPoligonos2D.CrearRectangulo(
                    intBarraX,
                    intBarraY,
                    intAnchoBarra,
                    intAltoBarra,
                    clrBordeBarra,
                    clrBarra);

                Poligono2D objBarraRecortada = objRecortadorPoligonos.RecortarPoligono(objBarra, objVentanaInterna);
                if (objBarraRecortada.LstVertices.Count >= 3)
                {
                    objPoligonos.DibujarPoligono(objLienzo, objBarraRecortada);

                    int intAltoRecortado = CalcularAltoEnvolvente(objBarraRecortada.LstVertices);
                    if (intAnchoBarra >= 3 && intAltoRecortado >= 3)
                    {
                        Punto2D ptoCentroide = objBarraRecortada.CalcularCentroide();
                        objRelleno.RellenarFiguraCerrada(
                            objLienzo,
                            ptoCentroide.IntXRedondeado,
                            ptoCentroide.IntYRedondeado,
                            clrBarra,
                            clrBordeBarra);
                    }
                }

                // Indicador de pico recortado con Cohen-Sutherland y dibujado con Bresenham
                float fltPicoX0 = intBarraX;
                float fltPicoX1 = intBarraX + intAnchoBarra - 1;
                if (blnModoEspejo)
                {
                    int intSemiPico = Math.Max(2, (int)MathF.Round(_arrPicos[intBarra] * (intAltoMaximo * 0.44f)));
                    float fltSupY = intCentroY - intSemiPico - 2;
                    float fltInfY = intCentroY + intSemiPico + 2;
                    float fltX0 = fltPicoX0;
                    float fltX1 = fltPicoX1;
                    if (objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltX0, ref fltSupY, ref fltX1, ref fltSupY))
                    {
                        objBresenham.DibujarLinea(objLienzo, (int)MathF.Round(fltX0), (int)MathF.Round(fltSupY), (int)MathF.Round(fltX1), (int)MathF.Round(fltSupY), clrColorSecundario);
                    }

                    fltX0 = fltPicoX0;
                    fltX1 = fltPicoX1;
                    if (objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltX0, ref fltInfY, ref fltX1, ref fltInfY))
                    {
                        objBresenham.DibujarLinea(objLienzo, (int)MathF.Round(fltX0), (int)MathF.Round(fltInfY), (int)MathF.Round(fltX1), (int)MathF.Round(fltInfY), clrColorSecundario);
                    }
                }
                else
                {
                    float fltPicoY0 = intBaseY - Math.Max(2, (int)MathF.Round(_arrPicos[intBarra] * intAltoMaximo)) - 2;
                    float fltPicoY1 = fltPicoY0;

                    if (objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltPicoX0, ref fltPicoY0, ref fltPicoX1, ref fltPicoY1))
                    {
                        objBresenham.DibujarLinea(
                            objLienzo,
                            (int)MathF.Round(fltPicoX0),
                            (int)MathF.Round(fltPicoY0),
                            (int)MathF.Round(fltPicoX1),
                            (int)MathF.Round(fltPicoY1),
                            clrColorSecundario);
                    }
                }
            }
        }

        private static int CalcularAltoEnvolvente(IReadOnlyList<Punto2D> lstVertices)
        {
            if (lstVertices.Count == 0)
            {
                return 0;
            }

            float fltMinY = lstVertices[0].FltY;
            float fltMaxY = lstVertices[0].FltY;

            for (int intIndice = 1; intIndice < lstVertices.Count; intIndice++)
            {
                fltMinY = Math.Min(fltMinY, lstVertices[intIndice].FltY);
                fltMaxY = Math.Max(fltMaxY, lstVertices[intIndice].FltY);
            }

            return (int)MathF.Round(fltMaxY - fltMinY) + 1;
        }

        private static void DibujarMarcaDivisionBanda(
            LienzoBitmap objLienzo,
            VentanaRecorte2D objVentanaInterna,
            AlgoritmoBresenham objBresenham,
            RecortadorCohenSutherland objRecortadorLineas,
            int intX,
            Color clrMarca)
        {
            float fltX0 = intX;
            float fltY0 = objVentanaInterna.IntYMin + 4;
            float fltX1 = intX;
            float fltY1 = objVentanaInterna.IntYMax - 4;
            if (objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
            {
                int intYInicio = (int)MathF.Round(fltY0);
                int intYFin = (int)MathF.Round(fltY1);
                for (int intY = intYInicio; intY < intYFin; intY += 10)
                {
                    int intSegFin = Math.Min(intY + 3, intYFin);
                    objBresenham.DibujarLinea(objLienzo, (int)MathF.Round(fltX0), intY, (int)MathF.Round(fltX1), intSegFin, clrMarca);
                }
            }
        }

        private float CalcularMagnitudBanda(DatosAudio objDatosAudio, float[] arrEspectro, int intBarra)
        {
            if (arrEspectro.Length == 0)
            {
                return 0f;
            }

            const float fltFreqMin = 35f;
            const float fltFreqMax = 16000f;
            float fltT0 = (float)intBarra / IntCantidadBarras;
            float fltT1 = (float)(intBarra + 1) / IntCantidadBarras;
            float fltTCentro = (fltT0 + fltT1) * 0.5f;

            float[] arrFrecuencias = objDatosAudio.ArrFrecuenciasBinsHz;
            float fltValor = 0f;

            if (arrFrecuencias is not null && arrFrecuencias.Length >= arrEspectro.Length)
            {
                float fltF0 = fltFreqMin * MathF.Pow(fltFreqMax / fltFreqMin, fltT0);
                float fltF1 = fltFreqMin * MathF.Pow(fltFreqMax / fltFreqMin, fltT1);
                float fltFCentro = MathF.Sqrt(fltF0 * fltF1);

                float fltSuma = 0f;
                float fltMaximo = 0f;
                int intConteo = 0;
                int intBinMasCercano = 1;
                float fltDifMinima = float.MaxValue;

                for (int intIndice = 1; intIndice < arrEspectro.Length; intIndice++)
                {
                    float fltFreq = arrFrecuencias[intIndice];
                    float fltDif = MathF.Abs(fltFreq - fltFCentro);
                    if (fltDif < fltDifMinima)
                    {
                        fltDifMinima = fltDif;
                        intBinMasCercano = intIndice;
                    }

                    if (fltFreq >= fltF0 && fltFreq <= fltF1)
                    {
                        float fltMag = MathF.Abs(arrEspectro[intIndice]);
                        fltSuma += fltMag;
                        if (fltMag > fltMaximo)
                        {
                            fltMaximo = fltMag;
                        }

                        intConteo++;
                    }
                }

                if (intConteo > 0)
                {
                    float fltPromedio = fltSuma / intConteo;
                    fltValor = (0.65f * fltMaximo) + (0.35f * fltPromedio);
                }
                else
                {
                    fltValor = MathF.Abs(arrEspectro[Math.Clamp(intBinMasCercano, 0, arrEspectro.Length - 1)]);
                }
            }
            else
            {
                int intInicio = (int)MathF.Floor(MathF.Pow(fltT0, 1.8f) * arrEspectro.Length);
                int intFin = Math.Max(intInicio + 1, (int)MathF.Ceiling(MathF.Pow(fltT1, 1.8f) * arrEspectro.Length));
                intInicio = Math.Clamp(intInicio, 0, arrEspectro.Length - 1);
                intFin = Math.Clamp(intFin, intInicio + 1, arrEspectro.Length);

                float fltSuma = 0f;
                int intConteo = 0;
                for (int intIndice = intInicio; intIndice < intFin; intIndice++)
                {
                    fltSuma += MathF.Abs(arrEspectro[intIndice]);
                    intConteo++;
                }

                fltValor = intConteo > 0 ? fltSuma / intConteo : 0f;
            }

            // Realce perceptual suave en medios/agudos y puerta de ruido para contraste nítido
            float fltCompensacion = 1.0f + (0.55f * fltTCentro);
            float fltResultado = Math.Max(0f, fltValor * fltCompensacion);
            return fltResultado < 0.022f ? 0f : fltResultado;
        }

        private static Color InterpolarColor(Color clrInicio, Color clrFin, float fltFactor)
        {
            float fltT = Math.Clamp(fltFactor, 0f, 1f);
            int intR = (int)MathF.Round(clrInicio.R + ((clrFin.R - clrInicio.R) * fltT));
            int intG = (int)MathF.Round(clrInicio.G + ((clrFin.G - clrInicio.G) * fltT));
            int intB = (int)MathF.Round(clrInicio.B + ((clrFin.B - clrInicio.B) * fltT));
            return Color.FromArgb(255, intR, intG, intB);
        }
    }
}
