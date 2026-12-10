using AudioVision.Interfaces;
using AudioVision.Modelo;

namespace AudioVision.Controlador
{
    /// <summary>
    /// Controlador principal de la arquitectura MVC que coordina la vista,
    /// el reproductor de audio y los módulos de visualización 2D y 3D.
    /// </summary>
    public class ControladorPrincipal
    {
        private readonly IVistaPrincipal _objVista;
        private IReproductorAudio? _objReproductor;
        private IVisualizador2D? _objVisualizador2D;
        private IVisualizador3D? _objVisualizador3D;

        public ControladorPrincipal(
            IVistaPrincipal objVista,
            IReproductorAudio? objReproductor = null,
            IVisualizador2D? objVisualizador2D = null,
            IVisualizador3D? objVisualizador3D = null)
        {
            _objVista = objVista ?? throw new ArgumentNullException(nameof(objVista));
            _objReproductor = objReproductor;
            _objVisualizador2D = objVisualizador2D;
            _objVisualizador3D = objVisualizador3D;
        }

        public void RegistrarReproductor(IReproductorAudio objReproductor)
        {
            _objReproductor = objReproductor ?? throw new ArgumentNullException(nameof(objReproductor));
        }

        public void RegistrarVisualizador2D(IVisualizador2D objVisualizador2D)
        {
            _objVisualizador2D = objVisualizador2D ?? throw new ArgumentNullException(nameof(objVisualizador2D));
        }

        public void RegistrarVisualizador3D(IVisualizador3D objVisualizador3D)
        {
            _objVisualizador3D = objVisualizador3D ?? throw new ArgumentNullException(nameof(objVisualizador3D));
        }

        public void ActualizarFotograma(double dblTiempoDelta)
        {
            DatosAudio objDatosActuales = _objReproductor?.ObtenerDatosAudioActuales() ?? new DatosAudio();

            _objVisualizador2D?.Actualizar(objDatosActuales, dblTiempoDelta);
            _objVisualizador3D?.Actualizar(objDatosActuales, dblTiempoDelta);
            _objVista.SolicitarRedibujado();
        }

        public void Renderizar(Graphics grpLienzo, ParametrosRenderizado objParametros, bool blnModo3D)
        {
            grpLienzo.Clear(objParametros.ClrColorFondo);

            if (blnModo3D)
            {
                _objVisualizador3D?.Renderizar(grpLienzo, objParametros);
            }
            else
            {
                _objVisualizador2D?.Dibujar(grpLienzo, objParametros);
            }
        }
    }
}
