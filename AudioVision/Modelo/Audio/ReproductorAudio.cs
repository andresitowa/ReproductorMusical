using AudioVision.Interfaces;
using NAudio.Wave;

namespace AudioVision.Modelo.Audio
{
    /// <summary>
    /// Modelo principal del reproductor musical de AudioVision basado en NAudio.
    /// Encapsula el estado de reproducción, metadatos de pista y configuración de salida.
    /// </summary>
    public class ReproductorAudio : IReproductorAudio
    {
        private static readonly HashSet<string> _objExtensionesSoportadas = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".mp3",
            ".wav"
        };

        private readonly object _objBloqueo = new object();
        private readonly IAnalizadorAudio? _objAnalizador;
        private readonly Func<IWavePlayer> _objFabricaSalida;
        private AudioFileReader? _objLectorAudio;
        private ProveedorMuestrasCaptura? _objProveedorCaptura;
        private IWavePlayer? _objDispositivoSalida;
        private EstadoReproduccion _objEstadoActual = EstadoReproduccion.SinArchivo;
        private PistaAudio? _objPistaActual;
        private float _fltVolumen = 0.75f;
        private float _fltVolumenPrevioSilencio = 0.75f;
        private bool _blnSilenciado;
        private bool _blnDetencionManual;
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
                    return _blnSilenciado ? 0f : _fltVolumen;
                }
            }
            set
            {
                lock (_objBloqueo)
                {
                    float fltNuevoVolumen = Math.Clamp(value, 0f, 1f);
                    _fltVolumen = fltNuevoVolumen;
                    if (fltNuevoVolumen > 0f)
                    {
                        _fltVolumenPrevioSilencio = fltNuevoVolumen;
                        _blnSilenciado = false;
                    }
                    else
                    {
                        _blnSilenciado = true;
                    }

                    AplicarVolumenActualSinBloqueo();
                }
            }
        }

        public float FltVolumenConfigurado
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _fltVolumen;
                }
            }
        }

        public bool AlternarSilencio()
        {
            lock (_objBloqueo)
            {
                if (_blnSilenciado)
                {
                    _blnSilenciado = false;
                    _fltVolumen = _fltVolumenPrevioSilencio > 0f ? _fltVolumenPrevioSilencio : 0.5f;
                }
                else
                {
                    if (_fltVolumen > 0f)
                    {
                        _fltVolumenPrevioSilencio = _fltVolumen;
                    }

                    _blnSilenciado = true;
                }

                AplicarVolumenActualSinBloqueo();
                return _blnSilenciado;
            }
        }

        public void EstablecerSilencio(bool blnSilenciar)
        {
            lock (_objBloqueo)
            {
                if (_blnSilenciado == blnSilenciar)
                {
                    return;
                }
            }

            AlternarSilencio();
        }

        public void AjustarVolumen(float fltDelta)
        {
            float fltBase = FltVolumen;
            FltVolumen = Math.Clamp(fltBase + fltDelta, 0f, 1f);
        }

        private void AplicarVolumenActualSinBloqueo()
        {
            if (_objLectorAudio is not null)
            {
                _objLectorAudio.Volume = _blnSilenciado ? 0f : _fltVolumen;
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

        public double DblPosicionSegundos
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _objLectorAudio?.CurrentTime.TotalSeconds ?? 0.0;
                }
            }
        }

        public double DblDuracionSegundos
        {
            get
            {
                lock (_objBloqueo)
                {
                    return _objPistaActual?.DblDuracionSegundos ?? 0.0;
                }
            }
        }

        public double DblProgresoNormalizado
        {
            get
            {
                double dblDuracion = DblDuracionSegundos;
                if (dblDuracion <= 0.0)
                {
                    return 0.0;
                }

                return Math.Clamp(DblPosicionSegundos / dblDuracion, 0.0, 1.0);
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

        public ReproductorAudio(IAnalizadorAudio? objAnalizador = null, Func<IWavePlayer>? objFabricaSalida = null)
        {
            _objAnalizador = objAnalizador ?? new ProcesadorAudio();
            _objFabricaSalida = objFabricaSalida ?? (() => new WaveOut());
        }

        public static bool EsExtensionSoportada(string? strRutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(strRutaArchivo))
            {
                return false;
            }

            string strExtension = Path.GetExtension(strRutaArchivo);
            return _objExtensionesSoportadas.Contains(strExtension);
        }

        public virtual void CargarArchivo(string strRutaArchivo)
        {
            ObjectDisposedException.ThrowIf(_blnDesechado, this);

            if (string.IsNullOrWhiteSpace(strRutaArchivo))
            {
                string strMensaje = "Debe seleccionar una ruta de archivo válida.";
                RegistrarError(strMensaje);
                throw new ArgumentException(strMensaje, nameof(strRutaArchivo));
            }

            if (!File.Exists(strRutaArchivo))
            {
                string strMensaje = $"No se encontró el archivo de audio: {Path.GetFileName(strRutaArchivo)}.";
                RegistrarError(strMensaje);
                throw new FileNotFoundException(strMensaje, strRutaArchivo);
            }

            if (!EsExtensionSoportada(strRutaArchivo))
            {
                string strMensaje = "Formato no admitido. Seleccione un archivo MP3 o WAV.";
                RegistrarError(strMensaje);
                throw new NotSupportedException(strMensaje);
            }

            AudioFileReader? objNuevoLector = null;
            IWavePlayer? objNuevaSalida = null;

            try
            {
                objNuevoLector = new AudioFileReader(strRutaArchivo);
                if (objNuevoLector.TotalTime <= TimeSpan.Zero || objNuevoLector.WaveFormat.SampleRate <= 0)
                {
                    throw new InvalidDataException("El archivo de audio no contiene muestras válidas o está vacío.");
                }

                ProveedorMuestrasCaptura objNuevoProveedor = new ProveedorMuestrasCaptura(objNuevoLector, _objAnalizador);
                objNuevaSalida = _objFabricaSalida();
                objNuevaSalida.Init(objNuevoProveedor);
                objNuevaSalida.PlaybackStopped += AlDetenerseSalida;

                MetadatosAudio objMetadatos = LectorMetadatosId3.LeerDesdeArchivo(strRutaArchivo);
                string strNombreBase = Path.GetFileNameWithoutExtension(strRutaArchivo);

                lock (_objBloqueo)
                {
                    LiberarRecursosAudioSinBloqueo();
                    _objLectorAudio = objNuevoLector;
                    _objProveedorCaptura = objNuevoProveedor;
                    _objDispositivoSalida = objNuevaSalida;
                    _objLectorAudio.Volume = _blnSilenciado ? 0f : _fltVolumen;
                    _strUltimoError = string.Empty;
                    _objPistaActual = new PistaAudio
                    {
                        StrRutaArchivo = strRutaArchivo,
                        StrTitulo = !string.IsNullOrWhiteSpace(objMetadatos.StrTitulo) ? objMetadatos.StrTitulo : strNombreBase,
                        StrArtista = !string.IsNullOrWhiteSpace(objMetadatos.StrArtista) ? objMetadatos.StrArtista : "Audio local",
                        StrAlbum = objMetadatos.StrAlbum,
                        DblDuracionSegundos = _objLectorAudio.TotalTime.TotalSeconds,
                        ArrBytesCaratula = objMetadatos.ArrBytesCaratula
                    };
                }

                _objProveedorCaptura?.ReiniciarBufer();
            _objAnalizador?.Reiniciar();
                CambiarEstado(EstadoReproduccion.Cargado);
            }
            catch (Exception objExcepcion)
            {
                objNuevaSalida?.Dispose();
                objNuevoLector?.Dispose();
                string strMensaje = $"No se pudo cargar el archivo de audio: {objExcepcion.Message}";
                RegistrarError(strMensaje);
                throw new InvalidDataException(strMensaje, objExcepcion);
            }
        }

        public virtual void Reproducir()
        {
            ObjectDisposedException.ThrowIf(_blnDesechado, this);

            try
            {
                lock (_objBloqueo)
                {
                    if (_objLectorAudio is null || _objDispositivoSalida is null)
                    {
                        throw new InvalidOperationException("No hay ningún archivo de audio cargado para reproducir.");
                    }

                    if (_objEstadoActual == EstadoReproduccion.Finalizado)
                    {
                        _objLectorAudio.CurrentTime = TimeSpan.Zero;
                    }

                    _blnDetencionManual = false;
                    _objDispositivoSalida.Play();
                }

                CambiarEstado(EstadoReproduccion.Reproduciendo);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception objExcepcion)
            {
                RegistrarError($"No se pudo iniciar la reproducción de audio: {objExcepcion.Message}");
            }
        }

        public virtual void Pausar()
        {
            ObjectDisposedException.ThrowIf(_blnDesechado, this);

            bool blnPuedePausar = false;
            lock (_objBloqueo)
            {
                if (_objDispositivoSalida is not null && _objEstadoActual == EstadoReproduccion.Reproduciendo)
                {
                    _objDispositivoSalida.Pause();
                    blnPuedePausar = true;
                }
            }

            if (blnPuedePausar)
            {
                CambiarEstado(EstadoReproduccion.Pausado);
            }
        }

        public virtual void Detener()
        {
            ObjectDisposedException.ThrowIf(_blnDesechado, this);

            bool blnTieneArchivo = false;
            try
            {
                lock (_objBloqueo)
                {
                    if (_objLectorAudio is not null && _objDispositivoSalida is not null)
                    {
                        _blnDetencionManual = true;
                        _objDispositivoSalida.Stop();
                        _objLectorAudio.CurrentTime = TimeSpan.Zero;
                        blnTieneArchivo = true;
                    }
                }
            }
            catch (Exception objExcepcion)
            {
                RegistrarError($"Error al detener la reproducción: {objExcepcion.Message}");
                return;
            }

            _objProveedorCaptura?.ReiniciarBufer();
            _objAnalizador?.Reiniciar();

            if (blnTieneArchivo)
            {
                CambiarEstado(EstadoReproduccion.Detenido);
            }
        }

        private void AlDetenerseSalida(object? objRemitente, StoppedEventArgs objArgumentos)
        {
            if (objArgumentos.Exception is not null)
            {
                RegistrarError($"Error en el dispositivo de salida de audio: {objArgumentos.Exception.Message}");
                return;
            }

            bool blnFinalizoNaturalmente = false;
            lock (_objBloqueo)
            {
                if (!_blnDetencionManual && _objLectorAudio is not null && _objEstadoActual == EstadoReproduccion.Reproduciendo)
                {
                    blnFinalizoNaturalmente = true;
                }

                _blnDetencionManual = false;
            }

            if (blnFinalizoNaturalmente)
            {
                _objProveedorCaptura?.ReiniciarBufer();
            _objAnalizador?.Reiniciar();
                CambiarEstado(EstadoReproduccion.Finalizado);
            }
        }

        public virtual void BuscarPosicion(double dblSegundos)
        {
            ObjectDisposedException.ThrowIf(_blnDesechado, this);

            lock (_objBloqueo)
            {
                if (_objLectorAudio is null)
                {
                    return;
                }

                double dblDuracion = _objLectorAudio.TotalTime.TotalSeconds;
                double dblDestino = Math.Clamp(dblSegundos, 0.0, Math.Max(0.0, dblDuracion));
                _objLectorAudio.CurrentTime = TimeSpan.FromSeconds(dblDestino);
            }
        }

        public virtual void AvanzarSegundos(double dblDeltaSegundos)
        {
            BuscarPosicion(DblPosicionSegundos + dblDeltaSegundos);
        }

        public static string FormatearTiempo(double dblSegundos)
        {
            if (double.IsNaN(dblSegundos) || double.IsInfinity(dblSegundos) || dblSegundos < 0.0)
            {
                dblSegundos = 0.0;
            }

            TimeSpan objTiempo = TimeSpan.FromSeconds(dblSegundos);
            return objTiempo.TotalHours >= 1.0
                ? objTiempo.ToString(@"hh\:mm\:ss")
                : objTiempo.ToString(@"mm\:ss");
        }

        public virtual DatosAudio ObtenerDatosAudioActuales()
        {
            DatosAudio objSnapshot;
            EstadoReproduccion objEstado;
            double dblPosicion;
            double dblDuracion;
            int intFrecuenciaMuestreo;

            lock (_objBloqueo)
            {
                objEstado = _objEstadoActual;
                dblPosicion = _objLectorAudio?.CurrentTime.TotalSeconds ?? 0.0;
                dblDuracion = _objPistaActual?.DblDuracionSegundos ?? 0.0;
                intFrecuenciaMuestreo = _objLectorAudio?.WaveFormat.SampleRate ?? 44100;
            }

            if (objEstado == EstadoReproduccion.Reproduciendo && _objAnalizador is not null)
            {
                objSnapshot = _objAnalizador.ObtenerUltimoAnalisis();
            }
            else
            {
                objSnapshot = new DatosAudio
                {
                    ArrMuestrasOnda = new float[256],
                    ArrEspectroFrecuencia = new float[128],
                    ArrFrecuenciasBinsHz = Array.Empty<float>()
                };
            }

            objSnapshot.ObjEstado = objEstado;
            objSnapshot.IntFrecuenciaMuestreo = objSnapshot.IntFrecuenciaMuestreo > 0
                ? objSnapshot.IntFrecuenciaMuestreo
                : intFrecuenciaMuestreo;
            objSnapshot.DblPosicionSegundos = dblPosicion;
            objSnapshot.DblDuracionSegundos = dblDuracion;

            NotificarDatosAudio(objSnapshot);
            return objSnapshot;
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

        private void LiberarRecursosAudioSinBloqueo()
        {
            if (_objDispositivoSalida is not null)
            {
                try
                {
                    _blnDetencionManual = true;
                    _objDispositivoSalida.PlaybackStopped -= AlDetenerseSalida;
                    _objDispositivoSalida.Stop();
                    _objDispositivoSalida.Dispose();
                }
                catch
                {
                    // Se ignoran excepciones del dispositivo durante liberación para evitar bloqueos al cerrar.
                }
                finally
                {
                    _objDispositivoSalida = null;
                }
            }

            if (_objLectorAudio is not null)
            {
                try
                {
                    _objLectorAudio.Dispose();
                }
                catch
                {
                    // Liberación segura del lector.
                }
                finally
                {
                    _objLectorAudio = null;
                }
            }

            _objProveedorCaptura?.ReiniciarBufer();
            _objProveedorCaptura = null;
        }

        public void Dispose()
        {
            if (_blnDesechado)
            {
                return;
            }

            lock (_objBloqueo)
            {
                LiberarRecursosAudioSinBloqueo();
                _blnDesechado = true;
            }

            GC.SuppressFinalize(this);
        }
    }
}
