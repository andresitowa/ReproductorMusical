namespace AudioVision.Modelo
{
    /// <summary>
    /// Representa los metadatos básicos de una pista de audio cargada en AudioVision.
    /// </summary>
    public class PistaAudio
    {
        public string StrRutaArchivo { get; set; } = string.Empty;
        public string StrTitulo { get; set; } = string.Empty;
        public string StrArtista { get; set; } = "Desconocido";
        public double DblDuracionSegundos { get; set; }
    }
}
