namespace AudioVision.Modelo
{
    /// <summary>
    /// Figuras Wireframe 3D seleccionables desde el panel de personalización.
    /// </summary>
    public enum TipoFigura3D
    {
        DobleSolido = 0,
        Cubo = 1,
        Piramide = 2,
        Octaedro = 3,
        PrismaHexagonal = 4
    }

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
        public float FltSensibilidad { get; set; } = 1.25f;
        public float FltSuavizado { get; set; } = 0.55f;
        public bool BlnEstelaLuminosa { get; set; } = false;
        public int IntCantidadBarras { get; set; } = 32;
        public TipoFigura3D ObjFigura3D { get; set; } = TipoFigura3D.DobleSolido;
        public bool BlnMostrarPoligonoControl { get; set; } = true;
        public float FltEscalaVisual { get; set; } = 1.0f;
        public float FltVelocidadAnimacion { get; set; } = 1.0f;
        public float FltFactorPerspectiva { get; set; } = 1.2f;
        public int IntCapasCurva { get; set; } = 3;
        public bool BlnEspectroEspejo { get; set; } = true;
        public bool BlnMostrarCuadricula { get; set; } = true;
    }
}
