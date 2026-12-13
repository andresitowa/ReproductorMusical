using AudioVision.Interfaces;
using AudioVision.Modelo;

namespace AudioVision.Modelo.Simulacion
{
    /// <summary>
    /// Implementación simulada temporal del visualizador 2D para pruebas independientes
    /// en la rama feature/andres-audio. No reemplaza los algoritmos gráficos de Joseph.
    /// </summary>
    public class VisualizadorSimulado2D : IVisualizador2D
    {
        private DatosAudio _objDatos = new DatosAudio();
        private int _intAncho = 800;
        private int _intAlto = 400;

        public string StrNombreModo => "Simulación 2D (Módulo de Audio)";

        public void Inicializar(int intAncho, int intAlto)
        {
            Redimensionar(intAncho, intAlto);
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            _objDatos = objDatosAudio ?? new DatosAudio();
        }

        public void Redimensionar(int intAncho, int intAlto)
        {
            _intAncho = Math.Max(1, intAncho);
            _intAlto = Math.Max(1, intAlto);
        }

        public void Dibujar(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            grpLienzo.Clear(objParametros.ClrColorFondo);

            int intAncho = Math.Max(1, objParametros.IntAncho > 0 ? objParametros.IntAncho : _intAncho);
            int intAlto = Math.Max(1, objParametros.IntAlto > 0 ? objParametros.IntAlto : _intAlto);

            using SolidBrush objBrochaTexto = new SolidBrush(Color.FromArgb(230, 236, 248));
            using SolidBrush objBrochaSecundaria = new SolidBrush(Color.FromArgb(165, 180, 200));
            using SolidBrush objBrochaBarra = new SolidBrush(objParametros.ClrColorPrimario);
            using SolidBrush objBrochaAcento = new SolidBrush(objParametros.ClrColorSecundario);
            using SolidBrush objBrochaFondoBarra = new SolidBrush(Color.FromArgb(35, 40, 56));
            using Font objFuenteTitulo = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            using Font objFuenteDatos = new Font("Consolas", 9.5F, FontStyle.Regular);

            string strEncabezado = $"Modo activo: {objParametros.ObjModoVisualizacion} (Vista previa simulada — esperando integración 2D/3D)";
            grpLienzo.DrawString(strEncabezado, objFuenteTitulo, objBrochaTexto, 20, 16);

            float fltFactorAnimacion = objParametros.BlnMovimientoReducido ? 0.55f : 1.0f;
            int intAnchoBarra = Math.Max(120, intAncho - 180);
            int intY = 56;

            DibujarMedidorSimple(grpLienzo, "RMS", _objDatos.FltNivelRms * fltFactorAnimacion, 20, intY, intAnchoBarra, objBrochaFondoBarra, objBrochaBarra, objFuenteDatos, objBrochaTexto);
            DibujarMedidorSimple(grpLienzo, "PICO", _objDatos.FltAmplitudPico * fltFactorAnimacion, 20, intY + 34, intAnchoBarra, objBrochaFondoBarra, objBrochaAcento, objFuenteDatos, objBrochaTexto);
            DibujarMedidorSimple(grpLienzo, "GRAVES", _objDatos.FltEnergiaGraves * fltFactorAnimacion, 20, intY + 68, intAnchoBarra, objBrochaFondoBarra, objBrochaBarra, objFuenteDatos, objBrochaTexto);
            DibujarMedidorSimple(grpLienzo, "MEDIOS", _objDatos.FltEnergiaMedios * fltFactorAnimacion, 20, intY + 102, intAnchoBarra, objBrochaFondoBarra, objBrochaBarra, objFuenteDatos, objBrochaTexto);
            DibujarMedidorSimple(grpLienzo, "AGUDOS", _objDatos.FltEnergiaAgudos * fltFactorAnimacion, 20, intY + 136, intAnchoBarra, objBrochaFondoBarra, objBrochaAcento, objFuenteDatos, objBrochaTexto);

            string strResumen = $"Fs: {_objDatos.IntFrecuenciaMuestreo} Hz | Frec. dominante: {_objDatos.FltFrecuenciaDominanteHz:F1} Hz | Estado: {_objDatos.ObjEstado}";
            grpLienzo.DrawString(strResumen, objFuenteDatos, objBrochaSecundaria, 20, Math.Max(intY + 184, intAlto - 34));
        }

        private static void DibujarMedidorSimple(
            Graphics grpLienzo,
            string strEtiqueta,
            float fltValorNormalizado,
            int intX,
            int intY,
            int intAnchoBarra,
            Brush objBrochaFondo,
            Brush objBrochaRelleno,
            Font objFuente,
            Brush objBrochaTexto)
        {
            float fltClamped = Math.Clamp(fltValorNormalizado, 0f, 1f);
            grpLienzo.DrawString(strEtiqueta, objFuente, objBrochaTexto, intX, intY + 2);
            int intBarraX = intX + 74;
            grpLienzo.FillRectangle(objBrochaFondo, intBarraX, intY, intAnchoBarra, 18);
            grpLienzo.FillRectangle(objBrochaRelleno, intBarraX, intY, (int)(intAnchoBarra * fltClamped), 18);
            grpLienzo.DrawString($"{fltClamped * 100f:F0}%", objFuente, objBrochaTexto, intBarraX + intAnchoBarra + 8, intY + 2);
        }
    }
}
