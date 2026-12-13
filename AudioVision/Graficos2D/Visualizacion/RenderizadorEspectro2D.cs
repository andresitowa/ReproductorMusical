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
        private readonly float[] _arrBarrasSuavizadas;
        private readonly float[] _arrPicos;

        public int IntCantidadBarras { get; }

        public RenderizadorEspectro2D(int intCantidadBarras = 18)
        {
            IntCantidadBarras = Math.Max(4, intCantidadBarras);
            _arrBarrasSuavizadas = new float[IntCantidadBarras];
            _arrPicos = new float[IntCantidadBarras];
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            ArgumentNullException.ThrowIfNull(objDatosAudio);

            float[] arrEspectro = objDatosAudio.ArrEspectroFrecuencia ?? Array.Empty<float>();
            float fltCaida = Math.Clamp((float)(dblTiempoDelta * 3.5), 0.02f, 0.4f);

            for (int intBarra = 0; intBarra < IntCantidadBarras; intBarra++)
            {
                float fltMagnitudObjetivo = CalcularMagnitudBanda(arrEspectro, intBarra);

                if (fltMagnitudObjetivo >= _arrBarrasSuavizadas[intBarra])
                {
                    _arrBarrasSuavizadas[intBarra] = fltMagnitudObjetivo;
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
                    _arrPicos[intBarra] = Math.Max(0f, _arrPicos[intBarra] - (fltCaida * 0.45f));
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
            Color clrColorMarco)
        {
            ArgumentNullException.ThrowIfNull(objLienzo);
            ArgumentNullException.ThrowIfNull(objVentana);
            ArgumentNullException.ThrowIfNull(objPoligonos);
            ArgumentNullException.ThrowIfNull(objBresenham);
            ArgumentNullException.ThrowIfNull(objRelleno);
            ArgumentNullException.ThrowIfNull(objRecortadorLineas);
            ArgumentNullException.ThrowIfNull(objRecortadorPoligonos);

            Poligono2D objMarco = ConstructorPoligonos2D.CrearRectangulo(
                objVentana.IntXMin,
                objVentana.IntYMin,
                objVentana.IntAncho + 1,
                objVentana.IntAlto + 1,
                clrColorMarco);
            objPoligonos.DibujarPoligono(objLienzo, objMarco);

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

            for (int intBarra = 0; intBarra < IntCantidadBarras; intBarra++)
            {
                float fltValor = _arrBarrasSuavizadas[intBarra];
                int intAltoBarra = Math.Max(2, (int)MathF.Round(fltValor * intAltoMaximo));
                int intBarraX = intXInicio + (intBarra * (intAnchoBarra + intEspacio));
                int intBarraY = intBaseY - intAltoBarra + 1;

                float fltT = (float)intBarra / Math.Max(1, IntCantidadBarras - 1);
                Color clrBarra = InterpolarColor(clrColorPrimario, clrColorSecundario, fltT);

                Poligono2D objBarra = ConstructorPoligonos2D.CrearRectangulo(
                    intBarraX,
                    intBarraY,
                    intAnchoBarra,
                    intAltoBarra,
                    clrColorPrimario,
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
                            clrColorPrimario);
                    }
                }

                // Indicador de pico recortado con Cohen-Sutherland y dibujado con Bresenham
                float fltPicoX0 = intBarraX;
                float fltPicoY0 = intBaseY - Math.Max(2, (int)MathF.Round(_arrPicos[intBarra] * intAltoMaximo)) - 2;
                float fltPicoX1 = intBarraX + intAnchoBarra - 1;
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

        private float CalcularMagnitudBanda(float[] arrEspectro, int intBarra)
        {
            if (arrEspectro.Length == 0)
            {
                return 0f;
            }

            int intInicio = (intBarra * arrEspectro.Length) / IntCantidadBarras;
            int intFin = Math.Max(intInicio + 1, ((intBarra + 1) * arrEspectro.Length) / IntCantidadBarras);
            intFin = Math.Min(intFin, arrEspectro.Length);

            float fltSuma = 0f;
            int intConteo = 0;

            for (int intIndice = intInicio; intIndice < intFin; intIndice++)
            {
                fltSuma += MathF.Abs(arrEspectro[intIndice]);
                intConteo++;
            }

            return intConteo > 0 ? Math.Max(0f, fltSuma / intConteo) : 0f;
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
