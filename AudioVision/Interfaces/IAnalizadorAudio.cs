using AudioVision.Modelo;

namespace AudioVision.Interfaces
{
    /// <summary>
    /// Contrato para el análisis espectral y procesamiento de muestras de audio (Responsable: Andrés).
    /// </summary>
    public interface IAnalizadorAudio
    {
        void ProcesarMuestras(float[] arrMuestras, int intCantidadMuestras, int intFrecuenciaMuestreo);
        DatosAudio ObtenerUltimoAnalisis();
        void Reiniciar();
    }
}
