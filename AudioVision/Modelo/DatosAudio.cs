namespace AudioVision.Modelo
{
    /// <summary>
    /// Contrato de datos de audio en tiempo real generado por el módulo de audio
    /// y consumido por los módulos de gráficos 2D y 3D.
    /// </summary>
    public class DatosAudio
    {
        public float[] ArrMuestrasOnda { get; set; } = Array.Empty<float>();
        public float[] ArrEspectroFrecuencia { get; set; } = Array.Empty<float>();
        public float[] ArrFrecuenciasBinsHz { get; set; } = Array.Empty<float>();
        public int IntFrecuenciaMuestreo { get; set; } = 44100;
        public float FltAmplitudPico { get; set; }
        public float FltNivelRms { get; set; }
        public float FltFrecuenciaDominanteHz { get; set; }
        public float FltEnergiaGraves { get; set; }
        public float FltEnergiaMedios { get; set; }
        public float FltEnergiaAgudos { get; set; }
        public double DblPosicionSegundos { get; set; }
        public double DblDuracionSegundos { get; set; }
        public EstadoReproduccion ObjEstado { get; set; } = EstadoReproduccion.SinArchivo;
    }
}
