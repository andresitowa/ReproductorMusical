using AudioVision.Modelo;

namespace AudioVision.Interfaces
{
    /// <summary>
    /// Contrato del módulo de curvas, transformaciones y gráficos 3D (Responsable: Esteban).
    /// </summary>
    public interface IVisualizador3D
    {
        string StrNombreEscena { get; }

        void Inicializar(int intAncho, int intAlto);
        void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta);
        void Renderizar(Graphics grpLienzo, ParametrosRenderizado objParametros);
        void ConfigurarCamara(Vector3D objPosicionCamara, Vector3D objObjetivoCamara);
        void Redimensionar(int intAncho, int intAlto);
    }
}
