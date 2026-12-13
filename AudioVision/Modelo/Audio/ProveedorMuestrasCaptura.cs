using AudioVision.Interfaces;
using NAudio.Wave;

namespace AudioVision.Modelo.Audio
{
    /// <summary>
    /// Proveedor de muestras NAudio que intercepta la señal reproducida en tiempo real,
    /// mezcla canales a mono cuando es necesario y mantiene un búfer circular seguro entre hilos.
    /// </summary>
    public class ProveedorMuestrasCaptura : ISampleProvider
    {
        private readonly ISampleProvider _objFuente;
        private readonly IAnalizadorAudio? _objAnalizador;
        private readonly object _objBloqueoBufer = new object();
        private readonly float[] _arrBuferCircular;
        private readonly float[] _arrBloqueMonoTemporal;
        private int _intIndiceEscritura;

        public WaveFormat WaveFormat => _objFuente.WaveFormat;

        public ProveedorMuestrasCaptura(
            ISampleProvider objFuente,
            IAnalizadorAudio? objAnalizador = null,
            int intTamanoBufer = 2048)
        {
            _objFuente = objFuente ?? throw new ArgumentNullException(nameof(objFuente));
            _objAnalizador = objAnalizador;

            int intCapacidad = Math.Max(256, intTamanoBufer);
            _arrBuferCircular = new float[intCapacidad];
            _arrBloqueMonoTemporal = new float[intCapacidad];
        }

        public int Read(float[] arrBuferDestino, int intDesplazamiento, int intCantidadSolicitada)
        {
            return Read(arrBuferDestino.AsSpan(intDesplazamiento, intCantidadSolicitada));
        }

        public int Read(Span<float> objBuferDestino)
        {
            int intLeidos = _objFuente.Read(objBuferDestino);
            if (intLeidos <= 0)
            {
                return intLeidos;
            }

            int intCanales = Math.Max(1, WaveFormat.Channels);
            int intMuestrasMono = intLeidos / intCanales;
            if (intMuestrasMono <= 0)
            {
                return intLeidos;
            }

            float[] arrBloque = intMuestrasMono <= _arrBloqueMonoTemporal.Length
                ? _arrBloqueMonoTemporal
                : new float[intMuestrasMono];

            for (int intIndice = 0; intIndice < intMuestrasMono; intIndice++)
            {
                float fltSuma = 0f;
                int intBase = intIndice * intCanales;
                for (int intCanal = 0; intCanal < intCanales; intCanal++)
                {
                    fltSuma += objBuferDestino[intBase + intCanal];
                }

                float fltMuestraMono = Math.Clamp(fltSuma / intCanales, -1f, 1f);
                arrBloque[intIndice] = fltMuestraMono;
            }

            lock (_objBloqueoBufer)
            {
                int intCapacidad = _arrBuferCircular.Length;
                for (int intIndice = 0; intIndice < intMuestrasMono; intIndice++)
                {
                    _arrBuferCircular[_intIndiceEscritura] = arrBloque[intIndice];
                    _intIndiceEscritura = (_intIndiceEscritura + 1) % intCapacidad;
                }
            }

            _objAnalizador?.ProcesarMuestras(arrBloque, intMuestrasMono, WaveFormat.SampleRate);
            return intLeidos;
        }

        /// <summary>
        /// Obtiene una copia ordenada cronológicamente de las últimas muestras capturadas.
        /// </summary>
        public float[] ObtenerUltimasMuestras(int intCantidad)
        {
            lock (_objBloqueoBufer)
            {
                int intCapacidad = _arrBuferCircular.Length;
                int intTotal = Math.Clamp(intCantidad, 1, intCapacidad);
                float[] arrCopia = new float[intTotal];
                int intInicio = (_intIndiceEscritura - intTotal + intCapacidad) % intCapacidad;

                for (int intIndice = 0; intIndice < intTotal; intIndice++)
                {
                    arrCopia[intIndice] = _arrBuferCircular[(intInicio + intIndice) % intCapacidad];
                }

                return arrCopia;
            }
        }

        public void ReiniciarBufer()
        {
            lock (_objBloqueoBufer)
            {
                Array.Clear(_arrBuferCircular, 0, _arrBuferCircular.Length);
                _intIndiceEscritura = 0;
            }
        }
    }
}
