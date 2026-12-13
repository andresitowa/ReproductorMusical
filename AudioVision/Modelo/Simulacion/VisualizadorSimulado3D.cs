using AudioVision.Interfaces;
using AudioVision.Modelo;

namespace AudioVision.Modelo.Simulacion
{
    /// <summary>
    /// Implementación simulada temporal del visualizador 3D para pruebas independientes
    /// en la rama feature/andres-audio. No reemplaza las curvas ni Wireframe 3D de Esteban.
    /// </summary>
    public class VisualizadorSimulado3D : IVisualizador3D
    {
        private readonly VisualizadorSimulado2D _objDelegado = new VisualizadorSimulado2D();

        public string StrNombreEscena => "Simulación 3D (Esperando integración de Esteban)";

        public void Inicializar(int intAncho, int intAlto)
        {
            _objDelegado.Inicializar(intAncho, intAlto);
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            _objDelegado.Actualizar(objDatosAudio, dblTiempoDelta);
        }

        public void Renderizar(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            _objDelegado.Dibujar(grpLienzo, objParametros);
        }

        public void ConfigurarCamara(Vector3D objPosicionCamara, Vector3D objObjetivoCamara)
        {
            // Marcador de contrato para el módulo 3D real.
        }

        public void Redimensionar(int intAncho, int intAlto)
        {
            _objDelegado.Redimensionar(intAncho, intAlto);
        }
    }
}
