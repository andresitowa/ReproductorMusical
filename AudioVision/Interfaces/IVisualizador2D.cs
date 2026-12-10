using AudioVision.Modelo;

namespace AudioVision.Interfaces
{
    /// <summary>
    /// Contrato del módulo de algoritmos gráficos 2D (Responsable: Joseph).
    /// </summary>
    public interface IVisualizador2D
    {
        string StrNombreModo { get; }

        void Inicializar(int intAncho, int intAlto);
        void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta);
        void Dibujar(Graphics grpLienzo, ParametrosRenderizado objParametros);
        void Redimensionar(int intAncho, int intAlto);
    }
}
