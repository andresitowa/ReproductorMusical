using AudioVision.Interfaces;
using AudioVision.Utilidades;
using NAudio.Dsp;

namespace AudioVision.Modelo.Audio
{
    /// <summary>
    /// Procesador digital de señales de audio en tiempo real.
    /// Calcula amplitud pico, magnitud RMS normalizada (digital, no dB SPL),
    /// ventana Hann, FFT y energía por bandas de frecuencia.
    /// </summary>
    public class ProcesadorAudio : IAnalizadorAudio
    {
        public const float FltLimiteGravesMinHz = 20f;
        public const float FltLimiteGravesMaxHz = 250f;
        public const float FltLimiteMediosMaxHz = 2000f;
        public const float FltLimiteAgudosMaxHz = 20000f;

        private readonly object _objBloqueo = new object();
        private readonly int _intTamanoFft;
        private readonly int _intExponenteFft;
        private readonly float[] _arrVentanaMuestras;
        private readonly float[] _arrCoeficientesHann;
        private readonly float[] _arrMuestrasConVentana;
        private readonly Complex[] _arrComplejosFft;
        private readonly float[] _arrMagnitudesFft;
        private readonly float[] _arrFrecuenciasBinsHz;
        private int _intIndiceEscritura;
        private int _intFrecuenciaMuestreo = ConstantesAudioVision.IntFrecuenciaMuestreoPredeterminada;
        private float _fltAmplitudPico;
        private float _fltNivelRms;
        private float _fltFrecuenciaDominanteHz;
        private float _fltEnergiaGraves;
        private float _fltEnergiaMedios;
        private float _fltEnergiaAgudos;

        public int IntTamanoFft => _intTamanoFft;

        public ProcesadorAudio(int intTamanoFft = ConstantesAudioVision.IntTamanoFftPredeterminado)
        {
            if (intTamanoFft < 64 || (intTamanoFft & (intTamanoFft - 1)) != 0)
            {
                throw new ArgumentException("El tamaño FFT debe ser una potencia de dos mayor o igual a 64.", nameof(intTamanoFft));
            }

            _intTamanoFft = intTamanoFft;
            _intExponenteFft = (int)Math.Log2(_intTamanoFft);
            _arrVentanaMuestras = new float[_intTamanoFft];
            _arrCoeficientesHann = GenerarCoeficientesHann(_intTamanoFft);
            _arrMuestrasConVentana = new float[_intTamanoFft];
            _arrComplejosFft = new Complex[_intTamanoFft];
            _arrMagnitudesFft = new float[_intTamanoFft / 2];
            _arrFrecuenciasBinsHz = new float[_intTamanoFft / 2];
            ActualizarFrecuenciasBinsSinBloqueo();
        }

        /// <summary>
        /// Calcula la frecuencia en Hz asociada a un bin FFT: f_k = k * f_s / N.
        /// </summary>
        public static float CalcularFrecuenciaBin(int intIndiceBin, int intFrecuenciaMuestreo, int intTamanoFft)
        {
            if (intIndiceBin < 0 || intFrecuenciaMuestreo <= 0 || intTamanoFft <= 0)
            {
                return 0f;
            }

            return (float)intIndiceBin * intFrecuenciaMuestreo / intTamanoFft;
        }

        /// <summary>
        /// Genera los coeficientes de la ventana Hann: w[n] = 0.5 * (1 - cos(2*pi*n / (N - 1))).
        /// </summary>
        public static float[] GenerarCoeficientesHann(int intLongitud)
        {
            if (intLongitud < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(intLongitud), "La longitud de la ventana Hann debe ser al menos 2.");
            }

            float[] arrCoeficientes = new float[intLongitud];
            double dblDenominador = intLongitud - 1;
            for (int intIndice = 0; intIndice < intLongitud; intIndice++)
            {
                arrCoeficientes[intIndice] = (float)(0.5 * (1.0 - Math.Cos((2.0 * Math.PI * intIndice) / dblDenominador)));
            }

            return arrCoeficientes;
        }

        /// <summary>
        /// Aplica la ventana Hann sobre un bloque de muestras de tamaño potencia de dos.
        /// </summary>
        public static float[] AplicarVentanaHann(ReadOnlySpan<float> arrMuestras)
        {
            if (arrMuestras.Length < 2)
            {
                return arrMuestras.ToArray();
            }

            float[] arrCoeficientes = GenerarCoeficientesHann(arrMuestras.Length);
            float[] arrResultado = new float[arrMuestras.Length];
            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                arrResultado[intIndice] = arrMuestras[intIndice] * arrCoeficientes[intIndice];
            }

            return arrResultado;
        }

        /// <summary>
        /// Calcula la amplitud máxima absoluta normalizada en el rango [0, 1].
        /// </summary>
        public static float CalcularAmplitudPico(ReadOnlySpan<float> arrMuestras)
        {
            if (arrMuestras.IsEmpty)
            {
                return 0f;
            }

            float fltPico = 0f;
            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                float fltMagnitud = MathF.Abs(arrMuestras[intIndice]);
                if (fltMagnitud > fltPico)
                {
                    fltPico = fltMagnitud;
                }
            }

            return Math.Clamp(fltPico, 0f, 1f);
        }

        /// <summary>
        /// Calcula la magnitud RMS digital normalizada en [0, 1].
        /// Nota técnica: representa energía eléctrica/digital de la señal PCM, no presión sonora (dB SPL).
        /// </summary>
        public static float CalcularNivelRms(ReadOnlySpan<float> arrMuestras)
        {
            if (arrMuestras.IsEmpty)
            {
                return 0f;
            }

            double dblSumaCuadrados = 0.0;
            for (int intIndice = 0; intIndice < arrMuestras.Length; intIndice++)
            {
                double dblValor = arrMuestras[intIndice];
                dblSumaCuadrados += dblValor * dblValor;
            }

            float fltRms = (float)Math.Sqrt(dblSumaCuadrados / arrMuestras.Length);
            return Math.Clamp(fltRms, 0f, 1f);
        }

        public void ProcesarMuestras(float[] arrMuestras, int intCantidadMuestras, int intFrecuenciaMuestreo)
        {
            if (arrMuestras is null || intCantidadMuestras <= 0)
            {
                return;
            }

            int intLimite = Math.Min(intCantidadMuestras, arrMuestras.Length);
            if (intLimite <= 0)
            {
                return;
            }

            lock (_objBloqueo)
            {
                if (intFrecuenciaMuestreo > 0 && intFrecuenciaMuestreo != _intFrecuenciaMuestreo)
                {
                    _intFrecuenciaMuestreo = intFrecuenciaMuestreo;
                    ActualizarFrecuenciasBinsSinBloqueo();
                }

                for (int intIndice = 0; intIndice < intLimite; intIndice++)
                {
                    _arrVentanaMuestras[_intIndiceEscritura] = Math.Clamp(arrMuestras[intIndice], -1f, 1f);
                    _intIndiceEscritura = (_intIndiceEscritura + 1) % _intTamanoFft;
                }

                float[] arrBloqueOrdenado = ExtraerBloqueOrdenadoSinBloqueo();
                _fltAmplitudPico = CalcularAmplitudPico(arrBloqueOrdenado);
                _fltNivelRms = CalcularNivelRms(arrBloqueOrdenado);

                for (int intIndice = 0; intIndice < _intTamanoFft; intIndice++)
                {
                    _arrMuestrasConVentana[intIndice] = arrBloqueOrdenado[intIndice] * _arrCoeficientesHann[intIndice];
                    _arrComplejosFft[intIndice].X = _arrMuestrasConVentana[intIndice];
                    _arrComplejosFft[intIndice].Y = 0f;
                }

                CalcularFftSinBloqueo();
                ClasificarBandasSinBloqueo();
            }
        }

        public virtual DatosAudio ObtenerUltimoAnalisis()
        {
            lock (_objBloqueo)
            {
                return new DatosAudio
                {
                    ArrMuestrasOnda = ExtraerBloqueOrdenadoSinBloqueo(),
                    ArrEspectroFrecuencia = (float[])_arrMagnitudesFft.Clone(),
                    ArrFrecuenciasBinsHz = (float[])_arrFrecuenciasBinsHz.Clone(),
                    IntFrecuenciaMuestreo = _intFrecuenciaMuestreo,
                    FltAmplitudPico = _fltAmplitudPico,
                    FltNivelRms = _fltNivelRms,
                    FltFrecuenciaDominanteHz = _fltFrecuenciaDominanteHz,
                    FltEnergiaGraves = _fltEnergiaGraves,
                    FltEnergiaMedios = _fltEnergiaMedios,
                    FltEnergiaAgudos = _fltEnergiaAgudos
                };
            }
        }

        public void Reiniciar()
        {
            lock (_objBloqueo)
            {
                Array.Clear(_arrVentanaMuestras, 0, _arrVentanaMuestras.Length);
                Array.Clear(_arrMuestrasConVentana, 0, _arrMuestrasConVentana.Length);
                Array.Clear(_arrMagnitudesFft, 0, _arrMagnitudesFft.Length);
                _intIndiceEscritura = 0;
                _fltAmplitudPico = 0f;
                _fltNivelRms = 0f;
                _fltFrecuenciaDominanteHz = 0f;
                _fltEnergiaGraves = 0f;
                _fltEnergiaMedios = 0f;
                _fltEnergiaAgudos = 0f;
            }
        }

        /// <summary>
        /// Calcula la energía normalizada [0, 1] en un rango [fltMinHz, fltMaxHz] acotado por Nyquist (f_s / 2).
        /// </summary>
        public static float CalcularEnergiaBanda(
            ReadOnlySpan<float> arrMagnitudes,
            ReadOnlySpan<float> arrFrecuenciasHz,
            float fltMinHz,
            float fltMaxHz,
            int intFrecuenciaMuestreo)
        {
            if (arrMagnitudes.IsEmpty || arrFrecuenciasHz.IsEmpty || intFrecuenciaMuestreo <= 0)
            {
                return 0f;
            }

            float fltNyquist = intFrecuenciaMuestreo * 0.5f;
            float fltInicio = Math.Clamp(fltMinHz, 0f, fltNyquist);
            float fltFin = Math.Clamp(fltMaxHz, fltInicio, fltNyquist);

            int intLongitud = Math.Min(arrMagnitudes.Length, arrFrecuenciasHz.Length);
            double dblSumaCuadrados = 0.0;
            int intConteo = 0;

            for (int intIndice = 1; intIndice < intLongitud; intIndice++)
            {
                float fltFrecuencia = arrFrecuenciasHz[intIndice];
                if (fltFrecuencia >= fltInicio && fltFrecuencia <= fltFin)
                {
                    double dblMag = arrMagnitudes[intIndice];
                    dblSumaCuadrados += dblMag * dblMag;
                    intConteo++;
                }
            }

            if (intConteo == 0)
            {
                return 0f;
            }

            float fltEnergia = (float)Math.Sqrt(dblSumaCuadrados / intConteo);
            return Math.Clamp(fltEnergia, 0f, 1f);
        }

        /// <summary>
        /// Comprime una magnitud lineal [0, 1] mediante curva logarítmica perceptual log(1 + k*x) / log(1 + k).
        /// Mantiene estrictamente 0 -> 0, 1 -> 1 y orden monótono.
        /// </summary>
        public static float ComprimirPerceptual(float fltLineal, float fltFactorLogaritmico = 18f)
        {
            if (fltLineal <= 0f)
            {
                return 0f;
            }

            float fltClamped = Math.Clamp(fltLineal, 0f, 1f);
            float fltResultado = MathF.Log(1f + (fltFactorLogaritmico * fltClamped)) / MathF.Log(1f + fltFactorLogaritmico);
            return Math.Clamp(fltResultado, 0f, 1f);
        }

        private void ClasificarBandasSinBloqueo()
        {
            float fltGravesCrudos = CalcularEnergiaBanda(
                _arrMagnitudesFft,
                _arrFrecuenciasBinsHz,
                FltLimiteGravesMinHz,
                FltLimiteGravesMaxHz,
                _intFrecuenciaMuestreo);

            float fltMediosCrudos = CalcularEnergiaBanda(
                _arrMagnitudesFft,
                _arrFrecuenciasBinsHz,
                FltLimiteGravesMaxHz,
                FltLimiteMediosMaxHz,
                _intFrecuenciaMuestreo);

            float fltAgudosCrudos = CalcularEnergiaBanda(
                _arrMagnitudesFft,
                _arrFrecuenciasBinsHz,
                FltLimiteMediosMaxHz,
                FltLimiteAgudosMaxHz,
                _intFrecuenciaMuestreo);

            // Compensación perceptual de pendiente espectral natural (1/f) en música real
            _fltEnergiaGraves = Math.Clamp(fltGravesCrudos * 1.35f, 0f, 1f);
            _fltEnergiaMedios = Math.Clamp(fltMediosCrudos * 2.20f, 0f, 1f);
            _fltEnergiaAgudos = Math.Clamp(fltAgudosCrudos * 3.10f, 0f, 1f);
        }

        private void ActualizarFrecuenciasBinsSinBloqueo()
        {
            for (int intIndice = 0; intIndice < _arrFrecuenciasBinsHz.Length; intIndice++)
            {
                _arrFrecuenciasBinsHz[intIndice] = CalcularFrecuenciaBin(intIndice, _intFrecuenciaMuestreo, _intTamanoFft);
            }
        }

        private void CalcularFftSinBloqueo()
        {
            FastFourierTransform.FFT(true, _intExponenteFft, _arrComplejosFft);

            int intMitad = _arrMagnitudesFft.Length;
            float fltMaximaMagnitud = 0f;
            int intIndiceDominante = 0;

            for (int intIndice = 0; intIndice < intMitad; intIndice++)
            {
                float fltReal = _arrComplejosFft[intIndice].X;
                float fltImaginario = _arrComplejosFft[intIndice].Y;
                // NAudio normaliza internamente por N; el factor 4 compensa espectro unilateral (2x) y ganancia coherente de Hann (0.5).
                float fltFactor = intIndice == 0 ? 2f : 4f;
                float fltMagnitud = MathF.Sqrt((fltReal * fltReal) + (fltImaginario * fltImaginario)) * fltFactor;
                // Compresión logarítmica perceptual (preserva 0 -> 0 y monotonía) para que música real MP3/WAV sea visible en espectro y parlantes.
                float fltNormalizada = ComprimirPerceptual(fltMagnitud, 18f);
                _arrMagnitudesFft[intIndice] = fltNormalizada;

                if (intIndice > 0 && fltMagnitud > fltMaximaMagnitud)
                {
                    fltMaximaMagnitud = fltMagnitud;
                    intIndiceDominante = intIndice;
                }
            }

            _fltFrecuenciaDominanteHz = fltMaximaMagnitud > 1e-4f
                ? _arrFrecuenciasBinsHz[intIndiceDominante]
                : 0f;
        }

        protected float[] ExtraerBloqueOrdenadoSinBloqueo()
        {
            float[] arrOrdenado = new float[_intTamanoFft];
            int intInicio = _intIndiceEscritura;
            for (int intIndice = 0; intIndice < _intTamanoFft; intIndice++)
            {
                arrOrdenado[intIndice] = _arrVentanaMuestras[(intInicio + intIndice) % _intTamanoFft];
            }

            return arrOrdenado;
        }
    }
}
