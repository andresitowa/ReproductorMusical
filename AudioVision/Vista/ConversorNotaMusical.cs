namespace AudioVision.Vista
{
    /// <summary>
    /// Convierte una frecuencia en Hz a su nota musical más cercana en notación latina (DO..SI + octava).
    /// </summary>
    public static class ConversorNotaMusical
    {
        private static readonly string[] ArrNombresNotas =
        {
            "DO", "DO#", "RE", "RE#", "MI", "FA",
            "FA#", "SOL", "SOL#", "LA", "LA#", "SI"
        };

        // Calcula el número MIDI redondeado respecto a LA4 = 440 Hz
        public static string ObtenerNota(float fltFrecuenciaHz)
        {
            if (float.IsNaN(fltFrecuenciaHz) || float.IsInfinity(fltFrecuenciaHz)
                || fltFrecuenciaHz < 20f || fltFrecuenciaHz > 20000f)
            {
                return "--";
            }

            int intMidi = (int)Math.Round((12.0 * Math.Log2(fltFrecuenciaHz / 440.0)) + 69.0);
            int intIndice = ((intMidi % 12) + 12) % 12;
            int intOctava = (intMidi / 12) - 1;
            return $"{ArrNombresNotas[intIndice]}{intOctava}";
        }
    }
}
