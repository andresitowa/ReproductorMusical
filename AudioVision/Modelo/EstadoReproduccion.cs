namespace AudioVision.Modelo
{
    /// <summary>
    /// Representa los posibles estados del reproductor de audio.
    /// </summary>
    public enum EstadoReproduccion
    {
        Detenido = 0,
        Reproduciendo = 1,
        Pausado = 2,
        SinArchivo = 3,
        Cargado = 4,
        Finalizado = 5,
        Error = 6
    }
}
