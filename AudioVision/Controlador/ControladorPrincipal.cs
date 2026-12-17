using AudioVision.Interfaces;
using AudioVision.Modelo;
using AudioVision.Modelo.Audio;
using AudioVision.Modelo.Graficos3D;

namespace AudioVision.Controlador
{
    /// <summary>
    /// Controlador principal de la arquitectura MVC que coordina la vista,
    /// el reproductor de audio y los módulos de visualización 2D y 3D.
    /// </summary>
    public class ControladorPrincipal : IDisposable
    {
        private readonly IVistaPrincipal _objVista;
        private IReproductorAudio? _objReproductor;
        private IVisualizador2D? _objVisualizador2D;
        private IVisualizador3D? _objVisualizador3D;
        private ModoVisualizacion _objModoActual = ModoVisualizacion.Combinado;
        private bool _blnMovimientoReducido;
        private DatosAudio _objUltimoSnapshot = new DatosAudio();
        private bool _blnDesechado;

        public ModoVisualizacion ObjModoActual => _objModoActual;
        public bool BlnMovimientoReducido => _blnMovimientoReducido;
        public EstadoReproduccion ObjEstadoActual => _objReproductor?.ObjEstadoActual ?? EstadoReproduccion.SinArchivo;
        public PistaAudio? ObjPistaActual => _objReproductor?.ObjPistaActual;
        public float FltVolumenActual => _objReproductor?.FltVolumen ?? 0f;
        public bool BlnSilenciado => _objReproductor is ReproductorAudio objRep && objRep.BlnSilenciado;
        public DatosAudio ObjUltimoSnapshot => _objUltimoSnapshot;

        public bool BlnEsModo3D =>
            _objModoActual == ModoVisualizacion.Wireframe3D ||
            _objModoActual == ModoVisualizacion.CurvasBezier ||
            _objModoActual == ModoVisualizacion.BSpline;

        public ControladorPrincipal(
            IVistaPrincipal objVista,
            IReproductorAudio? objReproductor = null,
            IVisualizador2D? objVisualizador2D = null,
            IVisualizador3D? objVisualizador3D = null)
        {
            _objVista = objVista ?? throw new ArgumentNullException(nameof(objVista));
            _objVisualizador2D = objVisualizador2D;
            _objVisualizador3D = objVisualizador3D;

            if (objReproductor is not null)
            {
                RegistrarReproductor(objReproductor);
            }
        }

        public void RegistrarReproductor(IReproductorAudio objReproductor)
        {
            ArgumentNullException.ThrowIfNull(objReproductor);

            if (_objReproductor is not null)
            {
                _objReproductor.AlCambiarEstado -= AlCambiarEstadoReproductor;
                if (_objReproductor is ReproductorAudio objAnterior)
                {
                    objAnterior.AlOcurrirError -= AlOcurrirErrorReproductor;
                }
            }

            _objReproductor = objReproductor;
            _objReproductor.AlCambiarEstado += AlCambiarEstadoReproductor;
            if (_objReproductor is ReproductorAudio objNuevo)
            {
                objNuevo.AlOcurrirError += AlOcurrirErrorReproductor;
            }

            _objVista.ActualizarEstadoReproduccion(_objReproductor.ObjEstadoActual);
            _objVista.ActualizarInformacionPista(_objReproductor.ObjPistaActual);
        }

        public void RegistrarVisualizador2D(IVisualizador2D objVisualizador2D)
        {
            _objVisualizador2D = objVisualizador2D ?? throw new ArgumentNullException(nameof(objVisualizador2D));
        }

        public void RegistrarVisualizador3D(IVisualizador3D objVisualizador3D)
        {
            _objVisualizador3D = objVisualizador3D ?? throw new ArgumentNullException(nameof(objVisualizador3D));
        }

        public bool CargarArchivo(string strRutaArchivo)
        {
            if (_objReproductor is null)
            {
                _objVista.MostrarMensaje("Error", "El reproductor de audio no está inicializado.");
                return false;
            }

            try
            {
                _objReproductor.CargarArchivo(strRutaArchivo);
                _objVista.ActualizarInformacionPista(_objReproductor.ObjPistaActual);
                _objVista.ActualizarEstadoReproduccion(_objReproductor.ObjEstadoActual);
                _objVista.MostrarMensaje("Archivo cargado", $"Listo para reproducir: {_objReproductor.ObjPistaActual?.StrTitulo}");
                return true;
            }
            catch (Exception objExcepcion)
            {
                _objVista.ActualizarEstadoReproduccion(EstadoReproduccion.Error);
                _objVista.MostrarMensaje("Error de carga", objExcepcion.Message);
                return false;
            }
        }

        public void Reproducir()
        {
            if (_objReproductor is null)
            {
                return;
            }

            try
            {
                _objReproductor.Reproducir();
            }
            catch (Exception objExcepcion)
            {
                _objVista.MostrarMensaje("Error de reproducción", objExcepcion.Message);
            }
        }

        public void Pausar()
        {
            _objReproductor?.Pausar();
        }

        public void AlternarReproduccionPausa()
        {
            if (_objReproductor is null)
            {
                return;
            }

            if (_objReproductor.ObjEstadoActual == EstadoReproduccion.Reproduciendo)
            {
                Pausar();
            }
            else if (_objReproductor.ObjPistaActual is not null)
            {
                Reproducir();
            }
        }

        public void Detener()
        {
            _objReproductor?.Detener();
            _objUltimoSnapshot = _objReproductor?.ObtenerDatosAudioActuales() ?? new DatosAudio();
            _objVista.SolicitarRedibujado();
        }

        public void EstablecerVolumen(float fltVolumen)
        {
            if (_objReproductor is not null)
            {
                _objReproductor.FltVolumen = Math.Clamp(fltVolumen, 0f, 1f);
            }
        }

        public void AjustarVolumen(float fltDelta)
        {
            if (_objReproductor is ReproductorAudio objRep)
            {
                objRep.AjustarVolumen(fltDelta);
            }
            else if (_objReproductor is not null)
            {
                _objReproductor.FltVolumen = Math.Clamp(_objReproductor.FltVolumen + fltDelta, 0f, 1f);
            }
        }

        public bool AlternarSilencio()
        {
            if (_objReproductor is ReproductorAudio objRep)
            {
                return objRep.AlternarSilencio();
            }

            return false;
        }

        public void BuscarPosicion(double dblSegundos)
        {
            _objReproductor?.BuscarPosicion(dblSegundos);
        }

        public void AvanzarSegundos(double dblDeltaSegundos)
        {
            if (_objReproductor is ReproductorAudio objRep)
            {
                objRep.AvanzarSegundos(dblDeltaSegundos);
            }
        }

        public void CambiarModoVisualizacion(ModoVisualizacion objModo)
        {
            _objModoActual = objModo;
            _objVista.SolicitarRedibujado();
        }

        public void CambiarMovimientoReducido(bool blnActivo)
        {
            _blnMovimientoReducido = blnActivo;
            _objVista.SolicitarRedibujado();
        }

        public void RedimensionarLienzo(int intAncho, int intAlto)
        {
            if (intAncho <= 0 || intAlto <= 0)
            {
                return;
            }

            _objVisualizador2D?.Redimensionar(intAncho, intAlto);
            _objVisualizador3D?.Redimensionar(intAncho, intAlto);
        }

        public void ActualizarFotograma(double dblTiempoDelta)
        {
            DatosAudio objDatosActuales = _objReproductor?.ObtenerDatosAudioActuales() ?? new DatosAudio();
            _objUltimoSnapshot = objDatosActuales;

            double dblDeltaEfectiva = _blnMovimientoReducido ? dblTiempoDelta * 0.5 : dblTiempoDelta;
            _objVisualizador2D?.Actualizar(objDatosActuales, dblDeltaEfectiva);
            _objVisualizador3D?.Actualizar(objDatosActuales, dblDeltaEfectiva);
            _objVista.SolicitarRedibujado();
        }

        public void Renderizar(Graphics grpLienzo, ParametrosRenderizado objParametros, bool blnModo3D)
        {
            grpLienzo.Clear(objParametros.ClrColorFondo);

            if (objParametros.ObjModoVisualizacion == ModoVisualizacion.Combinado)
            {
                _objVisualizador2D?.Dibujar(grpLienzo, objParametros);
                if (_objVisualizador3D is Visualizador3D objVis3D)
                {
                    objVis3D.RenderizarSuperpuesto(grpLienzo, objParametros);
                }

                return;
            }

            if (blnModo3D && _objVisualizador3D is not null)
            {
                _objVisualizador3D.Renderizar(grpLienzo, objParametros);
            }
            else
            {
                _objVisualizador2D?.Dibujar(grpLienzo, objParametros);
            }
        }

        private void AlCambiarEstadoReproductor(object? objRemitente, EstadoReproduccion objEstado)
        {
            _objVista.ActualizarEstadoReproduccion(objEstado);
        }

        private void AlOcurrirErrorReproductor(object? objRemitente, string strMensaje)
        {
            _objVista.MostrarMensaje("Error de audio", strMensaje);
        }

        public void Dispose()
        {
            if (_blnDesechado)
            {
                return;
            }

            _blnDesechado = true;
            if (_objReproductor is not null)
            {
                _objReproductor.AlCambiarEstado -= AlCambiarEstadoReproductor;
                if (_objReproductor is ReproductorAudio objRep)
                {
                    objRep.AlOcurrirError -= AlOcurrirErrorReproductor;
                }

                _objReproductor.Dispose();
                _objReproductor = null;
            }

            if (_objVisualizador2D is IDisposable objDisp2D)
            {
                objDisp2D.Dispose();
            }

            if (_objVisualizador3D is IDisposable objDisp3D)
            {
                objDisp3D.Dispose();
            }

            GC.SuppressFinalize(this);
        }
    }
}
