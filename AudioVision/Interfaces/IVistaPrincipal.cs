using AudioVision.Modelo;

namespace AudioVision.Interfaces
{
    /// <summary>
    /// Contrato de la vista principal de Windows Forms dentro de la arquitectura MVC.
    /// </summary>
    public interface IVistaPrincipal
    {
        void ActualizarEstadoReproduccion(EstadoReproduccion objEstado);
        void ActualizarInformacionPista(PistaAudio? objPista);
        void SolicitarRedibujado();
        void MostrarMensaje(string strTitulo, string strMensaje);
    }
}
