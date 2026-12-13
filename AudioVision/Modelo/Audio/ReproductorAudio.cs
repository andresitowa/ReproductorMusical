using AudioVision.Interfaces;

namespace AudioVision.Modelo.Audio
{
    /// <summary>
    /// Modelo principal del reproductor musical de AudioVision.
    /// Encapsula el estado de reproducción, metadatos de pista y configuración de salida.
    /// </summary>
    public class ReproductorAudio : IReproductorAudio
    {
        private readonly object _objBloqueo = new object();
        private readonly IAnalizadorAudio? _objAnalizador;
        private EstadoReproduccion _objEstadoActual = EstadoReproduccion.SinArchivo;
        private PistaAudio? _objPistaActual;
        private float _fltVolumen = 0.75f;
        private bool _blnSilenciado;
        private bool _blnDesechado;
        private string _strUltimoError = string.Empty;

        public EstadoReproduccion ObjEstadoActual
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _objEstadoActual;
                }
            }
        }

        public float FltVolumen
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _fltVolumen;
                }
            }
            set
            {
                lock (_objBloqueo)
                {
                    _fltVolumen = Math.Clamp(value, 0f, 1f);
                }
            }
        }

        public bool BlnSilenciado
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _blnSilenciado;
                }
            }
        }

        public PistaAudio? ObjPistaActual
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _objPistaActual;
                }
            }
        }

        public string StrUltimoError
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _strUltimoError;
                }
            }
        }

        public event EventHandler<DatosAudio>? AlActualizarDatosAudio;
        public event EventHandler<EstadoReproduccion>? AlCambiarEstado;
        public event EventHandler<string>? AlOcurrirError;

        public ReproductorAudio(IAnalizadorAudio? objAnalizador = null)
        {
            _objAnalizador = objAnalizador;
        }

        public virtual void CargarArchivo(string strRutaArchivo)
        {
            throw new NotImplementedException("La carga de archivos se implementa en la siguiente etapa.");
        }

        public virtual void Reproducir()
        {
            throw new NotImplementedException("La reproducción se implementa en la siguiente etapa.");
        }

        public virtual void Pausar()
        {
            throw new NotImplementedException("La pausa se implementa en la siguiente etapa.");
        }

        public virtual void Detener()
        {
            throw new NotImplementedException("La detención se implementa en la siguiente etapa.");
        }

        public virtual void BuscarPosicion(double dblSegundos)
        {
            throw new NotImplementedException("La búsqueda de posición se implementa en la siguiente etapa.");
        }

        public virtual DatosAudio ObtenerDatosAudioActuales()
        {
            lock (_objBloqueo)
            {
                return new DatosAudio
                {
                    ObjEstado = _objEstadoActual,
                    DblDuracionSegundos = _objPistaActual?.DblDuracionSegundos ?? 0.0
                };
            }
        }

        protected void CambiarEstado(EstadoReproduccion objNuevoEstado)
        {
            bool blnCambio = false;
            lock (_objBloqueo)
            {
                if (_objEstadoActual != objNuevoEstado)
                {
                    _objEstadoActual = objNuevoEstado;
                    blnCambio = true;
                }
            }

            if (blnCambio)
            {
                AlCambiarEstado?.Invoke(this, objNuevoEstado);
            }
        }

        protected void NotificarDatosAudio(DatosAudio objDatos)
        {
            AlActualizarDatosAudio?.Invoke(this, objDatos);
        }

        protected void RegistrarError(string strMensajeError)
        {
            lock (_objBloqueo)
            {
                _strUltimoError = strMensajeError;
            }

            CambiarEstado(EstadoReproduccion.Error);
            AlOcurrirError?.Invoke(this, strMensajeError);
        }

        public void Dispose()
        {
            if (_blnDesechado)
            {
                return;
            }

            _blnDesechado = true;
            GC.SuppressFinalize(this);
        }
    }
}
