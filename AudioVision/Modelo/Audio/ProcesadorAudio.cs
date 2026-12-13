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
