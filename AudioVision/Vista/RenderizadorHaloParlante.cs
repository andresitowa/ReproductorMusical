using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using AudioVision.Modelo;

namespace AudioVision.Vista
{
    /// <summary>
    /// Renderiza manualmente sobre un búfer de píxeles (sin Graphics.DrawLine/DrawEllipse)
    /// un halo radial reactivo con picos espectrales, anillos pulsantes y ondas fluidas
    /// para los paneles de los parlantes laterales.
    /// </summary>
    public sealed class RenderizadorHaloParlante : IDisposable
    {
        private Bitmap? _objBitmap;
        private int[] _arrPixeles = Array.Empty<int>();
        private int _intAncho;
        private int _intAlto;
        private double _dblFase;
        private float _fltEnergiaSuavizada;

        public Bitmap? ObjBitmap => _objBitmap;

        public void AsegurarTamano(int intAncho, int intAlto)
        {
            int intAnchoValido = Math.Max(32, intAncho);
            int intAltoValido = Math.Max(32, intAlto);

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

        public Bitmap? Renderizar(
            int intAncho,
            int intAlto,
            DatosAudio objDatos,
            double dblTiempoDelta,
            bool blnEsGraves,
            bool blnMovimientoReducido,
            Color clrFondo,
            Color clrPrimario,
            Color clrSecundario,
            Color clrAcento)
        {
            AsegurarTamano(intAncho, intAlto);
            if (_objBitmap is null)
            {
                return null;
            }

            float fltEnergiaObjetivo = blnEsGraves
                ? objDatos.FltEnergiaGraves
                : (objDatos.FltEnergiaMedios * 0.5f) + (objDatos.FltEnergiaAgudos * 0.5f);

            float fltVelocidad = blnMovimientoReducido ? 0.16f : 0.42f;
            _fltEnergiaSuavizada += (Math.Clamp(fltEnergiaObjetivo, 0f, 1f) - _fltEnergiaSuavizada) * fltVelocidad;

            double dblVelocidadFase = blnMovimientoReducido ? 1.1 : (2.6 + (_fltEnergiaSuavizada * 3.5));
            _dblFase += Math.Clamp(dblTiempoDelta, 0.004, 0.08) * dblVelocidadFase;

            // 1. Limpiar fondo
            int intColorFondo = clrFondo.ToArgb();
            Array.Fill(_arrPixeles, intColorFondo);

            int intCentroX = _intAncho / 2;
            int intCentroY = _intAlto / 2;
            float fltRadioBase = Math.Min(_intAncho, _intAlto) * 0.24f;
            float fltPulso = fltRadioBase * (1.0f + (_fltEnergiaSuavizada * (blnMovimientoReducido ? 0.16f : 0.34f)));

            // 2. Ondas fluidas horizontales atravesando el parlante (estilo onda musical)
            DibujarCintasOnda(intCentroY, objDatos, blnEsGraves, blnMovimientoReducido, clrPrimario, clrSecundario, clrAcento);

            // 3. Rayos radiales reactivos al espectro FFT alrededor del núcleo
            DibujarRayosRadiales(intCentroX, intCentroY, fltPulso, objDatos, blnEsGraves, blnMovimientoReducido, clrPrimario, clrSecundario, clrAcento);

            // 4. Anillos concéntricos y núcleo central pulsante
            DibujarCirculoRelleno(intCentroX, intCentroY, (int)(fltPulso * 0.88f), MezclarColor(clrFondo, clrAcento, 0.18f));
            DibujarAnillo(intCentroX, intCentroY, fltPulso * 0.90f, 2.2f, clrPrimario);
            DibujarAnillo(intCentroX, intCentroY, fltPulso * (1.08f + (_fltEnergiaSuavizada * 0.18f)), 1.6f, clrSecundario);
            DibujarAnillo(intCentroX, intCentroY, fltPulso * (1.28f + (_fltEnergiaSuavizada * 0.28f)), 1.2f, MezclarColor(clrPrimario, clrAcento, 0.5f));

            // 5. Volcar píxeles al Bitmap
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

        private void DibujarCintasOnda(
            int intCentroY,
            DatosAudio objDatos,
            bool blnEsGraves,
            bool blnMovimientoReducido,
            Color clrPrimario,
            Color clrSecundario,
            Color clrAcento)
        {
            float[] arrMuestras = objDatos.ArrMuestrasOnda;
            int intCapas = blnMovimientoReducido ? 3 : 6;
            float fltAmplitudBase = (_intAlto * 0.14f) * (0.35f + (_fltEnergiaSuavizada * 1.15f));

            for (int intCapa = 0; intCapa < intCapas; intCapa++)
            {
                float fltT = intCapas > 1 ? (float)intCapa / (intCapas - 1) : 0f;
                Color clrCapa = MezclarColor(
                    blnEsGraves ? clrPrimario : clrSecundario,
                    clrAcento,
                    fltT);

                float fltDesfase = (float)_dblFase + (intCapa * 0.42f);
                float fltFrecuencia = blnEsGraves ? 2.2f : 4.2f;
                int intPrevX = 0;
                int intPrevY = intCentroY;

                for (int intX = 0; intX < _intAncho; intX += 2)
                {
                    float fltNormX = (float)intX / Math.Max(1, _intAncho - 1);
                    float fltEnvolvente = MathF.Sin(fltNormX * MathF.PI);
                    float fltMuestra = 0f;

                    if (arrMuestras.Length > 0)
                    {
                        int intIdx = (int)(fltNormX * (arrMuestras.Length - 1));
                        fltMuestra = arrMuestras[Math.Clamp(intIdx, 0, arrMuestras.Length - 1)] * 0.55f;
                    }

                    float fltOnda = MathF.Sin((fltNormX * MathF.PI * fltFrecuencia) + fltDesfase) * 0.65f + fltMuestra;
                    float fltDesplazamientoCapa = (intCapa - (intCapas * 0.5f)) * 4.5f;
                    int intY = (int)(intCentroY + (fltOnda * fltAmplitudBase * fltEnvolvente) + fltDesplazamientoCapa);

                    if (intX > 0)
                    {
                        DibujarSegmento(intPrevX, intPrevY, intX, intY, clrCapa, 0.42f);
                    }

                    intPrevX = intX;
                    intPrevY = intY;
                }
            }
        }

        private void DibujarRayosRadiales(
            int intCentroX,
            int intCentroY,
            float fltRadioInicio,
            DatosAudio objDatos,
            bool blnEsGraves,
            bool blnMovimientoReducido,
            Color clrPrimario,
            Color clrSecundario,
            Color clrAcento)
        {
            float[] arrEspectro = objDatos.ArrEspectroFrecuencia;
            int intRayos = blnMovimientoReducido ? 28 : 48;
            float fltMaxLongitud = Math.Min(_intAncho, _intAlto) * 0.24f;

            int intBinInicio = blnEsGraves ? 1 : 12;
            int intBinRango = blnEsGraves ? 18 : 96;

            for (int intIndice = 0; intIndice < intRayos; intIndice++)
            {
                float fltAngulo = (float)((2.0 * Math.PI * intIndice / intRayos) + (_dblFase * (blnEsGraves ? 0.25 : -0.35)));
                float fltValorBin = 0.08f;

                if (arrEspectro.Length > intBinInicio + 1)
                {
                    int intBin = intBinInicio + ((intIndice * intBinRango) / intRayos);
                    intBin = Math.Clamp(intBin, 0, arrEspectro.Length - 1);
                    fltValorBin = Math.Max(arrEspectro[intBin], _fltEnergiaSuavizada * 0.55f);
                }

                float fltLongitud = 6f + (Math.Clamp(fltValorBin, 0f, 1f) * fltMaxLongitud * (blnMovimientoReducido ? 0.65f : 1.0f));
                float fltCos = MathF.Cos(fltAngulo);
                float fltSen = MathF.Sin(fltAngulo);

                int intX0 = (int)(intCentroX + (fltCos * fltRadioInicio));
                int intY0 = (int)(intCentroY + (fltSen * fltRadioInicio));
                int intX1 = (int)(intCentroX + (fltCos * (fltRadioInicio + fltLongitud)));
                int intY1 = (int)(intCentroY + (fltSen * (fltRadioInicio + fltLongitud)));

                float fltMezcla = 0.5f + (0.5f * MathF.Sin(fltAngulo + (float)_dblFase));
                Color clrRayo = MezclarColor(blnEsGraves ? clrPrimario : clrSecundario, clrAcento, fltMezcla);

                DibujarSegmento(intX0, intY0, intX1, intY1, clrRayo, 0.85f);
                MezclarPixel(intX1, intY1, Color.White, 0.7f);
            }
        }

        private void DibujarCirculoRelleno(int intCx, int intCy, int intRadio, Color clrColor)
        {
            int intRadioCuad = intRadio * intRadio;
            int intMinY = Math.Max(0, intCy - intRadio);
            int intMaxY = Math.Min(_intAlto - 1, intCy + intRadio);
            int intMinX = Math.Max(0, intCx - intRadio);
            int intMaxX = Math.Min(_intAncho - 1, intCx + intRadio);
            int intArgb = clrColor.ToArgb();

            for (int intY = intMinY; intY <= intMaxY; intY++)
            {
                int intDy = intY - intCy;
                int intFila = intY * _intAncho;
                for (int intX = intMinX; intX <= intMaxX; intX++)
                {
                    int intDx = intX - intCx;
                    if ((intDx * intDx) + (intDy * intDy) <= intRadioCuad)
                    {
                        _arrPixeles[intFila + intX] = intArgb;
                    }
                }
            }
        }

        private void DibujarAnillo(int intCx, int intCy, float fltRadio, float fltGrosor, Color clrColor)
        {
            int intPasos = Math.Max(64, (int)(2f * MathF.PI * fltRadio * 1.5f));
            for (int intI = 0; intI < intPasos; intI++)
            {
                float fltAng = (2f * MathF.PI * intI) / intPasos;
                float fltCos = MathF.Cos(fltAng);
                float fltSen = MathF.Sin(fltAng);

                for (float fltOffset = -fltGrosor * 0.5f; fltOffset <= fltGrosor * 0.5f; fltOffset += 0.8f)
                {
                    int intX = (int)MathF.Round(intCx + (fltCos * (fltRadio + fltOffset)));
                    int intY = (int)MathF.Round(intCy + (fltSen * (fltRadio + fltOffset)));
                    MezclarPixel(intX, intY, clrColor, 0.85f);
                }
            }
        }

        private void DibujarSegmento(int intX0, int intY0, int intX1, int intY1, Color clrColor, float fltAlfa)
        {
            int intDx = Math.Abs(intX1 - intX0);
            int intDy = Math.Abs(intY1 - intY0);
            int intSx = intX0 < intX1 ? 1 : -1;
            int intSy = intY0 < intY1 ? 1 : -1;
            int intErr = intDx - intDy;

            while (true)
            {
                MezclarPixel(intX0, intY0, clrColor, fltAlfa);
                if (intX0 == intX1 && intY0 == intY1)
                {
                    break;
                }

                int intErr2 = intErr * 2;
                if (intErr2 > -intDy)
                {
                    intErr -= intDy;
                    intX0 += intSx;
                }

                if (intErr2 < intDx)
                {
                    intErr += intDx;
                    intY0 += intSy;
                }
            }
        }

        private void MezclarPixel(int intX, int intY, Color clrFuente, float fltAlfa)
        {
            if (intX < 0 || intX >= _intAncho || intY < 0 || intY >= _intAlto)
            {
                return;
            }

            int intIndice = (intY * _intAncho) + intX;
            int intDestino = _arrPixeles[intIndice];

            int intR0 = (intDestino >> 16) & 0xFF;
            int intG0 = (intDestino >> 8) & 0xFF;
            int intB0 = intDestino & 0xFF;

            float fltInv = 1f - fltAlfa;
            int intR = Math.Clamp((int)((intR0 * fltInv) + (clrFuente.R * fltAlfa)), 0, 255);
            int intG = Math.Clamp((int)((intG0 * fltInv) + (clrFuente.G * fltAlfa)), 0, 255);
            int intB = Math.Clamp((int)((intB0 * fltInv) + (clrFuente.B * fltAlfa)), 0, 255);

            _arrPixeles[intIndice] = (255 << 24) | (intR << 16) | (intG << 8) | intB;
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
