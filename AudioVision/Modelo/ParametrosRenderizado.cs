namespace AudioVision.Modelo
{
    /// <summary>
    /// Parámetros compartidos para el renderizado en los módulos de gráficos 2D y 3D.
    /// </summary>
    public class ParametrosRenderizado
    {
        public int IntAncho { get; set; }
        public int IntAlto { get; set; }
        public double DblTiempoDelta { get; set; }
        public Color ClrColorFondo { get; set; } = Color.FromArgb(18, 18, 24);
        public Color ClrColorPrimario { get; set; } = Color.FromArgb(0, 212, 255);
        public Color ClrColorSecundario { get; set; } = Color.FromArgb(255, 64, 129);
        public Color ClrColorAcento { get; set; } = Color.FromArgb(124, 77, 255);
        public ModoVisualizacion ObjModoVisualizacion { get; set; } = ModoVisualizacion.Combinado;
        public bool BlnMovimientoReducido { get; set; }
    }
}
