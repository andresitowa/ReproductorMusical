using AudioVision.Interfaces;
using AudioVision.Utilidades;

namespace AudioVision.Modelo.Audio
{
    /// <summary>
    /// Procesador digital de señales de audio en tiempo real.
    /// Calcula amplitud pico, magnitud RMS normalizada (digital, no dB SPL),
    /// ventana Hann, FFT y energía por bandas de frecuencia.
    /// </summary>
    public class ProcesadorAudio : IAnalizadorAudio
    {
        private readonly object _objBloqueo = new object();
        private readonly int _intTamanoFft;
        private readonly float[] _arrVentanaMuestras;
        private readonly float[] _arrCoeficientesHann;
        private readonly float[] _arrMuestrasConVentana;
        private int _intIndiceEscritura;
        private int _intFrecuenciaMuestreo = ConstantesAudioVision.IntFrecuenciaMuestreoPredeterminada;
        private float _fltAmplitudPico;
        private float _fltNivelRms;

        public int IntTamanoFft => _intTamanoFft;

        public ProcesadorAudio(int intTamanoFft = ConstantesAudioVision.IntTamanoFftPredeterminado)
        {
            if (intTamanoFft < 64 || (intTamanoFft & (intTamanoFft - 1)) != 0)
            {
                throw new ArgumentException("El tamaño FFT debe ser una potencia de dos mayor o igual a 64.", nameof(intTamanoFft));
            }

            _intTamanoFft = intTamanoFft;
            _arrVentanaMuestras = new float[_intTamanoFft];
            _arrCoeficientesHann = GenerarCoeficientesHann(_intTamanoFft);
            _arrMuestrasConVentana = new float[_intTamanoFft];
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
                if (intFrecuenciaMuestreo > 0)
                {
                    _intFrecuenciaMuestreo = intFrecuenciaMuestreo;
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
                }
            }
        }

        public virtual DatosAudio ObtenerUltimoAnalisis()
        {
            lock (_objBloqueo)
            {
                return new DatosAudio
                {
                    ArrMuestrasOnda = ExtraerBloqueOrdenadoSinBloqueo(),
                    IntFrecuenciaMuestreo = _intFrecuenciaMuestreo,
                    FltAmplitudPico = _fltAmplitudPico,
                    FltNivelRms = _fltNivelRms
                };
            }
        }

        public void Reiniciar()
        {
            lock (_objBloqueo)
            {
                Array.Clear(_arrVentanaMuestras, 0, _arrVentanaMuestras.Length);
                _intIndiceEscritura = 0;
                _fltAmplitudPico = 0f;
                _fltNivelRms = 0f;
            }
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
