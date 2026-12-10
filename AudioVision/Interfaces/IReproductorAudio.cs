using AudioVision.Modelo;

namespace AudioVision.Interfaces
{
    /// <summary>
    /// Contrato del módulo de reproducción de audio (Responsable: Andrés).
    /// </summary>
    public interface IReproductorAudio : IDisposable
    {
        EstadoReproduccion ObjEstadoActual { get; }
        float FltVolumen { get; set; }
        PistaAudio? ObjPistaActual { get; }

        void CargarArchivo(string strRutaArchivo);
        void Reproducir();
        void Pausar();
        void Detener();
        void BuscarPosicion(double dblSegundos);
        DatosAudio ObtenerDatosAudioActuales();

        event EventHandler<DatosAudio>? AlActualizarDatosAudio;
        event EventHandler<EstadoReproduccion>? AlCambiarEstado;
    }
}
