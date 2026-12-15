using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using AudioVision.Modelo;

namespace AudioVision.Vista
{
    /// <summary>
    /// Renderiza manualmente en un búfer de píxeles un medidor VU/LED vertical segmentado
    /// con indicador de pico (peak hold) y mini espectro filtrado por rango de frecuencias.
    /// </summary>
    public sealed class RenderizadorBandasRetro : IDisposable
    {
        private const int IntTotalSegmentos = 24;
        private const int IntSeparacionPx = 2;

        private Bitmap? _objBitmap;
        private int[] _arrPixeles = Array.Empty<int>();
        private int _intAncho;
        private int _intAlto;
        private float _fltEnergiaSuavizada;
        private float _fltNivelPico;
        private double _dblTiempoRetencionPico;

        public Bitmap? ObjBitmap => _objBitmap;

        public void AsegurarTamano(int intAncho, int intAlto)
        {
            int intAnchoValido = Math.Max(24, intAncho);
            int intAltoValido = Math.Max(48, intAlto);

            if (_objBitmap is not null && _intAncho == intAnchoValido && _intAlto == intAltoValido)
            {
                return;
            }

            _objBitmap?.Dispose();
            _intAncho = intAnchoValido;
            _intAlto = intAltoValido;
            _objBitmap = new Bitmap(_intAncho, _intAlto, PixelFormat.Format32bppPArgb);
            _arrPixeles = new int[_intAncho * _intAlto];
        }

        // Dibuja los segmentos LED, la línea de pico y el mini espectro de la banda en el búfer int[]
        public Bitmap? Renderizar(
            int intAncho,
            int intAlto,
            float fltEnergia,
            float fltHzMinimo,
            float fltHzMaximo,
            DatosAudio objDatos,
            double dblTiempoDelta,
            bool blnMovimientoReducido,
            Color clrFondo,
            Color clrBase,
            Color clrAcento,
            Color clrPico)
        {
            AsegurarTamano(intAncho, intAlto);
            if (_objBitmap is null)
            {
                return null;
            }

            double dblDeltaSegura = Math.Clamp(dblTiempoDelta, 0.004, 0.1);
            float fltEnergiaAcotada = Math.Clamp(fltEnergia, 0f, 1f);
            float fltFactorSuavizado = blnMovimientoReducido ? 0.16f : 0.45f;
            _fltEnergiaSuavizada += (fltEnergiaAcotada - _fltEnergiaSuavizada) * fltFactorSuavizado;

            // Retención y caída suave de la marca de pico
            if (_fltEnergiaSuavizada >= _fltNivelPico)
            {
                _fltNivelPico = _fltEnergiaSuavizada;
                _dblTiempoRetencionPico = blnMovimientoReducido ? 0.45 : 0.28;
            }
            else if (_dblTiempoRetencionPico > 0.0)
            {
                _dblTiempoRetencionPico -= dblDeltaSegura;
            }
            else
            {
                float fltVelocidadCaida = blnMovimientoReducido ? 0.25f : 0.55f;
                _fltNivelPico = Math.Max(_fltEnergiaSuavizada, _fltNivelPico - (float)(dblDeltaSegura * fltVelocidadCaida));
            }

            Array.Fill(_arrPixeles, clrFondo.ToArgb());

            int intMargenX = Math.Max(4, _intAncho / 10);
            int intMargenSup = 6;
            int intMargenInf = 6;
            int intAltoUtil = Math.Max(32, _intAlto - intMargenSup - intMargenInf);

            int intAltoMiniEspectro = intAltoUtil >= 90 ? Math.Max(22, (int)(intAltoUtil * 0.22f)) : 0;
            int intEspacioEntreZonas = intAltoMiniEspectro > 0 ? 6 : 0;
            int intAltoColumnaLed = Math.Max(24, intAltoUtil - intAltoMiniEspectro - intEspacioEntreZonas);

            DibujarColumnaLed(
                intMargenX,
                intMargenSup,
                Math.Max(8, _intAncho - (intMargenX * 2)),
                intAltoColumnaLed,
                blnMovimientoReducido,
                clrFondo,
                clrBase,
                clrAcento,
                clrPico);

            if (intAltoMiniEspectro > 0)
            {
                int intYMini = intMargenSup + intAltoColumnaLed + intEspacioEntreZonas;
                DibujarMiniEspectro(
                    intMargenX,
                    intYMini,
                    Math.Max(8, _intAncho - (intMargenX * 2)),
                    intAltoMiniEspectro,
                    fltHzMinimo,
                    fltHzMaximo,
                    objDatos,
                    clrFondo,
                    clrBase,
                    clrAcento);
            }

            BitmapData objDatosBmp = _objBitmap.LockBits(
                new Rectangle(0, 0, _intAncho, _intAlto),
                ImageLockMode.WriteOnly,
                PixelFormat.Format32bppPArgb);
            try
            {
                Marshal.Copy(_arrPixeles, 0, objDatosBmp.Scan0, _arrPixeles.Length);
            }
            finally
            {
                _objBitmap.UnlockBits(objDatosBmp);
            }

            return _objBitmap;
        }

        private void DibujarColumnaLed(
            int intX,
            int intY,
            int intAncho,
            int intAlto,
            bool blnMovimientoReducido,
            Color clrFondo,
            Color clrBase,
            Color clrAcento,
            Color clrPico)
        {
            int intEspacioTotal = (IntTotalSegmentos - 1) * IntSeparacionPx;
            int intAltoSegmento = Math.Max(2, (intAlto - intEspacioTotal) / IntTotalSegmentos);
            int intAltoReal = (IntTotalSegmentos * intAltoSegmento) + intEspacioTotal;
            int intBaseY = intY + intAltoReal;

            int intEncendidos = (int)MathF.Round(_fltEnergiaSuavizada * IntTotalSegmentos);
            int intIndicePico = Math.Clamp((int)MathF.Round(_fltNivelPico * (IntTotalSegmentos - 1)), 0, IntTotalSegmentos - 1);

            for (int intSeg = 0; intSeg < IntTotalSegmentos; intSeg++)
            {
                int intSegY = intBaseY - ((intSeg + 1) * intAltoSegmento) - (intSeg * IntSeparacionPx);
                bool blnEsZonaRoja = intSeg >= IntTotalSegmentos - 3;

                Color clrActivo;
                if (blnEsZonaRoja)
                {
                    clrActivo = clrPico;
                }
                else
                {
                    float fltProgreso = (float)intSeg / (IntTotalSegmentos - 4);
                    clrActivo = MezclarColor(clrBase, clrAcento, fltProgreso);
                }

                bool blnEncendido = intSeg < intEncendidos;
                Color clrSegmento = blnEncendido
                    ? clrActivo
                    : MezclarColor(clrFondo, clrActivo, 0.16f);

                RellenarRectangulo(intX, intSegY, intAncho, intAltoSegmento, clrSegmento);

                if (blnEncendido && !blnMovimientoReducido && intAltoSegmento >= 3)
                {
                    RellenarRectangulo(intX + 1, intSegY, Math.Max(1, intAncho - 2), 1, MezclarColor(clrSegmento, Color.White, 0.35f));
                }
            }

            if (_fltNivelPico > 0.02f)
            {
                int intPicoY = intBaseY - ((intIndicePico + 1) * intAltoSegmento) - (intIndicePico * IntSeparacionPx);
                Color clrMarcaPico = intIndicePico >= IntTotalSegmentos - 3
                    ? clrPico
                    : MezclarColor(clrAcento, Color.White, blnMovimientoReducido ? 0.25f : 0.55f);
                RellenarRectangulo(intX, intPicoY, intAncho, Math.Min(2, intAltoSegmento), clrMarcaPico);
            }
        }

        private void DibujarMiniEspectro(
            int intX,
            int intY,
            int intAncho,
            int intAlto,
            float fltHzMinimo,
            float fltHzMaximo,
            DatosAudio objDatos,
            Color clrFondo,
            Color clrBase,
            Color clrAcento)
        {
            float[] arrEspectro = objDatos.ArrEspectroFrecuencia;
            float[] arrFrecuencias = objDatos.ArrFrecuenciasBinsHz;
            int intLongitud = Math.Min(arrEspectro.Length, arrFrecuencias.Length);
            if (intLongitud == 0)
            {
                return;
            }

            int intBinInicio = -1;
            int intBinFin = -1;
            for (int intI = 0; intI < intLongitud; intI++)
            {
                float fltHz = arrFrecuencias[intI];
                if (fltHz >= fltHzMinimo && fltHz <= fltHzMaximo)
                {
                    if (intBinInicio < 0)
                    {
                        intBinInicio = intI;
                    }
                    intBinFin = intI;
                }
            }

            if (intBinInicio < 0 || intBinFin < intBinInicio)
            {
                return;
            }

            // Línea divisoria tenue
            RellenarRectangulo(intX, intY, intAncho, 1, MezclarColor(clrFondo, clrBase, 0.32f));

            int intBarras = Math.Clamp(intAncho / 6, 4, 12);
            int intEspacio = 2;
            int intAnchoBarra = Math.Max(2, (intAncho - ((intBarras - 1) * intEspacio)) / intBarras);
            int intBinsRango = (intBinFin - intBinInicio) + 1;
            int intAltoUtil = Math.Max(4, intAlto - 3);

            for (int intB = 0; intB < intBarras; intB++)
            {
                int intDesde = intBinInicio + ((intB * intBinsRango) / intBarras);
                int intHasta = Math.Max(intDesde, intBinInicio + (((intB + 1) * intBinsRango) / intBarras) - 1);
                intHasta = Math.Min(intBinFin, intHasta);

                float fltMaxMag = 0f;
                for (int intK = intDesde; intK <= intHasta; intK++)
                {
                    if (arrEspectro[intK] > fltMaxMag)
                    {
                        fltMaxMag = arrEspectro[intK];
                    }
                }

                float fltNorm = Math.Clamp(fltMaxMag, 0f, 1f);
                int intAltoBarra = Math.Max(1, (int)MathF.Round(fltNorm * intAltoUtil));
                int intBarraX = intX + (intB * (intAnchoBarra + intEspacio));
                int intBarraY = (intY + intAlto) - intAltoBarra;

                Color clrBarra = MezclarColor(clrBase, clrAcento, (float)intB / Math.Max(1, intBarras - 1));
                RellenarRectangulo(intBarraX, intBarraY, intAnchoBarra, intAltoBarra, clrBarra);
            }
        }

        private void RellenarRectangulo(int intX, int intY, int intAncho, int intAlto, Color clrColor)
        {
            int intX0 = Math.Max(0, intX);
            int intY0 = Math.Max(0, intY);
            int intX1 = Math.Min(_intAncho, intX + intAncho);
            int intY1 = Math.Min(_intAlto, intY + intAlto);
            if (intX0 >= intX1 || intY0 >= intY1)
            {
                return;
            }

            int intArgb = clrColor.ToArgb();
            for (int intPy = intY0; intPy < intY1; intPy++)
            {
                int intFila = intPy * _intAncho;
                for (int intPx = intX0; intPx < intX1; intPx++)
                {
                    _arrPixeles[intFila + intPx] = intArgb;
                }
            }
        }

        private static Color MezclarColor(Color clrA, Color clrB, float fltT)
        {
            float fltFactor = Math.Clamp(fltT, 0f, 1f);
            int intR = (int)(clrA.R + ((clrB.R - clrA.R) * fltFactor));
            int intG = (int)(clrA.G + ((clrB.G - clrA.G) * fltFactor));
            int intB = (int)(clrA.B + ((clrB.B - clrA.B) * fltFactor));
            return Color.FromArgb(255, intR, intG, intB);
        }

        public void Dispose()
        {
            _objBitmap?.Dispose();
            _objBitmap = null;
            _arrPixeles = Array.Empty<int>();
        }
    }
}
