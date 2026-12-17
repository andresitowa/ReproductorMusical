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
        public string StrAlbum { get; set; } = string.Empty;
        public double DblDuracionSegundos { get; set; }
        public byte[]? ArrBytesCaratula { get; set; }

        public bool BlnTieneCaratula => ArrBytesCaratula is { Length: > 0 };

        public string ObtenerSubtituloEditorial()
        {
            bool blnTieneArtista = !string.IsNullOrWhiteSpace(StrArtista)
                && !string.Equals(StrArtista, "Desconocido", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(StrArtista, "Audio local", StringComparison.OrdinalIgnoreCase);
            bool blnTieneAlbum = !string.IsNullOrWhiteSpace(StrAlbum);

            if (blnTieneArtista && blnTieneAlbum)
            {
                return $"{StrArtista} — {StrAlbum}";
            }

            if (blnTieneArtista)
            {
                return StrArtista;
            }

            if (blnTieneAlbum)
            {
                return StrAlbum;
            }

            return string.Empty;
        }
    }
}
