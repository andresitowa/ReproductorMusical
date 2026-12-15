using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Recorte;
using AudioVision.Graficos2D.Relleno;
using AudioVision.Interfaces;
using AudioVision.Modelo;

namespace AudioVision.Graficos2D.Visualizacion
{
    /// <summary>
    /// Visualizador 2D principal de AudioVision basado en rasterización manual sobre Bitmap.
    /// </summary>
    public class VisualizadorGraficos2D : IVisualizador2D, IDisposable
    {
        private readonly LienzoBitmap _objLienzo;
        private readonly AlgoritmoDda _objDda;
        private readonly AlgoritmoBresenham _objBresenham;
        private readonly AlgoritmoCirculoPuntoMedio _objCirculos;
        private readonly AlgoritmoElipsePuntoMedio _objElipses;
        private readonly ConstructorPoligonos2D _objPoligonos;
        private readonly AlgoritmoFloodFill _objRelleno;
        private readonly RecortadorCohenSutherland _objRecortadorLineas;
        private readonly RecortadorSutherlandHodgman _objRecortadorPoligonos;

        private readonly RenderizadorOndaDda _objRenderizadorOnda;
        private readonly RenderizadorEspectro2D _objRenderizadorEspectro;

        private VentanaRecorte2D _objVentanaOnda = new VentanaRecorte2D(16, 16, 1008, 240);
        private VentanaRecorte2D _objVentanaEspectro = new VentanaRecorte2D(16, 256, 1008, 564);
        private DatosAudio _objDatosAudioActuales = new DatosAudio();
        private double _dblTiempoAnimacion;
        private float _fltGravesSuavizado;
        private float _fltMediosSuavizado;
        private float _fltAgudosSuavizado;

        public string StrNombreModo => "AudioVision 2D - Aros y Algoritmos Propios";
        public int IntRadioAnilloGraves { get; private set; }
        public int IntRadioAnilloMedios { get; private set; }
        public int IntRadioAnilloAgudos { get; private set; }
        public int IntRadioElipseXActual { get; private set; }
        public int IntRadioElipseYActual { get; private set; }
        public VentanaRecorte2D ObjVentanaOnda => _objVentanaOnda;
        public VentanaRecorte2D ObjVentanaEspectro => _objVentanaEspectro;

        public VisualizadorGraficos2D()
        {
            _objLienzo = new LienzoBitmap(1024, 580);
            _objDda = new AlgoritmoDda();
            _objBresenham = new AlgoritmoBresenham();
            _objCirculos = new AlgoritmoCirculoPuntoMedio();
            _objElipses = new AlgoritmoElipsePuntoMedio();
            _objPoligonos = new ConstructorPoligonos2D(_objBresenham, _objDda);
            _objRelleno = new AlgoritmoFloodFill();
            _objRecortadorLineas = new RecortadorCohenSutherland();
            _objRecortadorPoligonos = new RecortadorSutherlandHodgman();

            _objRenderizadorOnda = new RenderizadorOndaDda();
            _objRenderizadorEspectro = new RenderizadorEspectro2D(18);
            RecalcularRegiones(1024, 580);
        }

        public void Inicializar(int intAncho, int intAlto)
        {
            Redimensionar(intAncho, intAlto);
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            _objDatosAudioActuales = objDatosAudio ?? new DatosAudio();
            double dblDeltaSegura = dblTiempoDelta > 0.0 ? dblTiempoDelta : (1.0 / 60.0);
            _dblTiempoAnimacion += dblDeltaSegura;

            float fltFactorSuavizado = Math.Clamp((float)(dblDeltaSegura * 14.0), 0.15f, 1.0f);
            float fltGraves = Math.Clamp(_objDatosAudioActuales.FltEnergiaGraves, 0f, 1.5f);
            float fltMedios = Math.Clamp(_objDatosAudioActuales.FltEnergiaMedios, 0f, 1.5f);
            float fltAgudos = Math.Clamp(_objDatosAudioActuales.FltEnergiaAgudos, 0f, 1.5f);

            _fltGravesSuavizado += (fltGraves - _fltGravesSuavizado) * fltFactorSuavizado;
            _fltMediosSuavizado += (fltMedios - _fltMediosSuavizado) * fltFactorSuavizado;
            _fltAgudosSuavizado += (fltAgudos - _fltAgudosSuavizado) * fltFactorSuavizado;

            ActualizarRadiosAnillos(_objVentanaOnda);
            _objRenderizadorEspectro.Actualizar(_objDatosAudioActuales, dblDeltaSegura);
        }

        public void Dibujar(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            ArgumentNullException.ThrowIfNull(grpLienzo);
            ArgumentNullException.ThrowIfNull(objParametros);

            if (objParametros.IntAncho > 0 && objParametros.IntAlto > 0
                && (objParametros.IntAncho != _objLienzo.IntAncho || objParametros.IntAlto != _objLienzo.IntAlto))
            {
                Redimensionar(objParametros.IntAncho, objParametros.IntAlto);
            }

            _objLienzo.Limpiar(objParametros.ClrColorFondo);

            DibujarEfectosGeometricosRecortados(
                _objLienzo,
                _objVentanaOnda,
                _objDatosAudioActuales,
                objParametros.ClrColorPrimario,
                objParametros.ClrColorSecundario);

            _objRenderizadorOnda.Dibujar(
                _objLienzo,
                _objVentanaOnda,
                _objDatosAudioActuales,
                _objDda,
                _objPoligonos,
                _objRecortadorLineas,
                objParametros.ClrColorPrimario,
                Color.FromArgb(72, 92, 120));

            _objRenderizadorEspectro.Dibujar(
                _objLienzo,
                _objVentanaEspectro,
                _objPoligonos,
                _objBresenham,
                _objRelleno,
                _objRecortadorLineas,
                _objRecortadorPoligonos,
                objParametros.ClrColorPrimario,
                objParametros.ClrColorSecundario,
                Color.FromArgb(72, 92, 120));

            grpLienzo.DrawImageUnscaled(_objLienzo.ObtenerBitmapActualizado(), 0, 0);
        }

        /// <summary>
        /// Dibuja figuras poligonales animadas y rayos radiales recortados dentro de una ventana de visualización.
        /// </summary>
        public void DibujarEfectosGeometricosRecortados(
            LienzoBitmap objLienzoDestino,
            VentanaRecorte2D objVentana,
            DatosAudio objDatos,
            Color clrColorPrimario,
            Color clrColorSecundario)
        {
            ArgumentNullException.ThrowIfNull(objLienzoDestino);
            ArgumentNullException.ThrowIfNull(objVentana);
            ArgumentNullException.ThrowIfNull(objDatos);

            if (objVentana.IntAncho < 10 || objVentana.IntAlto < 10)
            {
                return;
            }

            VentanaRecorte2D objVentanaInterna = new VentanaRecorte2D(
                objVentana.IntXMin + 1,
                objVentana.IntYMin + 1,
                objVentana.IntXMax - 1,
                objVentana.IntYMax - 1);

            Punto2D ptoCentro = new Punto2D(
                objVentana.IntXMin + (objVentana.IntAncho * 0.5f),
                objVentana.IntYMin + (objVentana.IntAlto * 0.5f));

            // Aros de pulso concéntricos por banda (graves, medios, agudos) y elipse envolvente
            int intCentroX = objVentanaInterna.IntXMin + (objVentanaInterna.IntAncho / 2);
            int intCentroY = objVentanaInterna.IntYMin + (objVentanaInterna.IntAlto / 2);
            int intRadioMaximo = Math.Max(4, (Math.Min(objVentanaInterna.IntAncho, objVentanaInterna.IntAlto) / 2) - 2);

            float fltGraves = _dblTiempoAnimacion > 0.0 ? _fltGravesSuavizado : Math.Clamp(objDatos.FltEnergiaGraves, 0f, 1.5f);
            float fltMedios = _dblTiempoAnimacion > 0.0 ? _fltMediosSuavizado : Math.Clamp(objDatos.FltEnergiaMedios, 0f, 1.5f);
            float fltAgudos = _dblTiempoAnimacion > 0.0 ? _fltAgudosSuavizado : Math.Clamp(objDatos.FltEnergiaAgudos, 0f, 1.5f);

            int intRadioGraves = CalcularRadioAcotado(intRadioMaximo, 0.22f, 0.16f, fltGraves, 4);
            int intRadioMedios = CalcularRadioAcotado(intRadioMaximo, 0.42f, 0.18f, fltMedios, 6);
            int intRadioAgudos = CalcularRadioAcotado(intRadioMaximo, 0.62f, 0.20f, fltAgudos, 8);
            int intRadioElipseX = CalcularRadioAcotado(intRadioMaximo, 0.78f, 0.20f, fltMedios, 8);
            int intRadioElipseY = CalcularRadioAcotado(intRadioMaximo, 0.66f, 0.22f, fltAgudos, 6);

            Color clrAcento = Color.FromArgb(
                (clrColorPrimario.R + clrColorSecundario.R) / 2,
                (clrColorPrimario.G + clrColorSecundario.G) / 2,
                (clrColorPrimario.B + clrColorSecundario.B) / 2);
            Color clrRellenoGraves = Color.FromArgb(
                clrColorPrimario.R / 5,
                clrColorPrimario.G / 5,
                clrColorPrimario.B / 5);

            _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioGraves, clrColorPrimario);
            if (intRadioGraves >= 2 && clrRellenoGraves.ToArgb() != clrColorPrimario.ToArgb())
            {
                _objRelleno.RellenarFiguraCerrada(objLienzoDestino, intCentroX, intCentroY, clrRellenoGraves, clrColorPrimario);
            }

            _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioMedios, clrAcento);
            _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioAgudos, clrColorSecundario);
            _objElipses.DibujarElipse(objLienzoDestino, intCentroX, intCentroY, intRadioElipseX, intRadioElipseY, clrAcento);

            float fltBaseRadio = Math.Min(objVentana.IntAncho, objVentana.IntAlto) * 0.34f;
            float fltEnergia = Math.Clamp(objDatos.FltNivelRms + (objDatos.FltEnergiaGraves * 0.6f), 0f, 2.5f);
            float fltAngulo = (float)(_dblTiempoAnimacion * 1.4);

            // Polígono animado 1: hexágono reactivo (puede superar la ventana y se recorta con Sutherland-Hodgman)
            Poligono2D objHexagono = ConstructorPoligonos2D.CrearPoligonoRegular(
                ptoCentro,
                fltBaseRadio * (0.75f + (fltEnergia * 0.65f)),
                6,
                fltAngulo,
                Color.FromArgb(52, 82, 118));
            Poligono2D objHexagonoRecortado = _objRecortadorPoligonos.RecortarPoligono(objHexagono, objVentanaInterna);
            if (objHexagonoRecortado.LstVertices.Count >= 3)
            {
                _objPoligonos.DibujarPoligono(objLienzoDestino, objHexagonoRecortado);
            }

            // Polígono animado 2: diamante interior contra-rotatorio
            Poligono2D objDiamante = ConstructorPoligonos2D.CrearPoligonoRegular(
                ptoCentro,
                fltBaseRadio * (0.45f + (Math.Clamp(objDatos.FltEnergiaAgudos, 0f, 2.0f) * 0.55f)),
                4,
                -fltAngulo * 1.5f,
                clrColorSecundario);
            Poligono2D objDiamanteRecortado = _objRecortadorPoligonos.RecortarPoligono(objDiamante, objVentanaInterna);
            if (objDiamanteRecortado.LstVertices.Count >= 3)
            {
                _objPoligonos.DibujarPoligono(objLienzoDestino, objDiamanteRecortado);
            }

            // Líneas radiales de energía recortadas con Cohen-Sutherland
            const int intCantidadRayos = 8;
            float fltRadioRayo = fltBaseRadio * (0.85f + (fltEnergia * 0.85f));
            for (int intRayo = 0; intRayo < intCantidadRayos; intRayo++)
            {
                float fltAnguloRayo = fltAngulo + (intRayo * (2f * MathF.PI / intCantidadRayos));
                float fltX0 = ptoCentro.FltX + (MathF.Cos(fltAnguloRayo) * (fltBaseRadio * 0.25f));
                float fltY0 = ptoCentro.FltY + (MathF.Sin(fltAnguloRayo) * (fltBaseRadio * 0.25f));
                float fltX1 = ptoCentro.FltX + (MathF.Cos(fltAnguloRayo) * fltRadioRayo);
                float fltY1 = ptoCentro.FltY + (MathF.Sin(fltAnguloRayo) * fltRadioRayo);

                if (_objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
                {
                    _objBresenham.DibujarLinea(
                        objLienzoDestino,
                        (int)MathF.Round(fltX0),
                        (int)MathF.Round(fltY0),
                        (int)MathF.Round(fltX1),
                        (int)MathF.Round(fltY1),
                        Color.FromArgb(40, 110, 140));
                }
            }
        }

        public void Redimensionar(int intAncho, int intAlto)
        {
            int intAnchoSeguro = Math.Max(320, intAncho);
            int intAltoSeguro = Math.Max(200, intAlto);
            _objLienzo.Redimensionar(intAnchoSeguro, intAltoSeguro);
            RecalcularRegiones(intAnchoSeguro, intAltoSeguro);
        }

        private void RecalcularRegiones(int intAnchoSeguro, int intAltoSeguro)
        {
            int intMargen = 16;
            int intIzq = intMargen;
            int intDer = Math.Max(intIzq + 80, intAnchoSeguro - intMargen);

            int intAltoOnda = Math.Max(70, (int)((intAltoSeguro - (3 * intMargen)) * 0.42f));
            _objVentanaOnda = new VentanaRecorte2D(intIzq, intMargen, intDer, intMargen + intAltoOnda);

            int intInicioEspectroY = _objVentanaOnda.IntYMax + intMargen;
            int intFinEspectroY = Math.Max(intInicioEspectroY + 60, intAltoSeguro - intMargen);
            _objVentanaEspectro = new VentanaRecorte2D(intIzq, intInicioEspectroY, intDer, intFinEspectroY);

            ActualizarRadiosAnillos(_objVentanaOnda);
        }

        // Recalcula los radios de los aros de frecuencia y la elipse según la ventana activa
        private void ActualizarRadiosAnillos(VentanaRecorte2D objVentana)
        {
            int intAnchoInterno = Math.Max(8, objVentana.IntAncho - 2);
            int intAltoInterno = Math.Max(8, objVentana.IntAlto - 2);
            int intRadioMaximo = Math.Max(4, (Math.Min(intAnchoInterno, intAltoInterno) / 2) - 2);

            IntRadioAnilloGraves = CalcularRadioAcotado(intRadioMaximo, 0.22f, 0.16f, _fltGravesSuavizado, 4);
            IntRadioAnilloMedios = CalcularRadioAcotado(intRadioMaximo, 0.42f, 0.18f, _fltMediosSuavizado, 6);
            IntRadioAnilloAgudos = CalcularRadioAcotado(intRadioMaximo, 0.62f, 0.20f, _fltAgudosSuavizado, 8);
            IntRadioElipseXActual = CalcularRadioAcotado(intRadioMaximo, 0.78f, 0.20f, _fltMediosSuavizado, 8);
            IntRadioElipseYActual = CalcularRadioAcotado(intRadioMaximo, 0.66f, 0.22f, _fltAgudosSuavizado, 6);
        }

        private static int CalcularRadioAcotado(int intRadioMaximo, float fltBase, float fltGanancia, float fltEnergia, int intMinimo)
        {
            int intMinSeguro = Math.Min(intMinimo, intRadioMaximo);
            int intCalculado = (int)MathF.Round(intRadioMaximo * (fltBase + (fltGanancia * fltEnergia)));
            return Math.Clamp(intCalculado, intMinSeguro, intRadioMaximo);
        }

        /// <summary>
        /// Método reutilizable para que el módulo 3D (Esteban) dibuje segmentos de curvas mediante DDA y recorte opcional.
        /// </summary>
        public int DibujarSegmentoCurvaDda(
            LienzoBitmap objLienzoDestino,
            Punto2D ptoInicio,
            Punto2D ptoFin,
            Color clrColor,
            VentanaRecorte2D? objVentana = null)
        {
            ArgumentNullException.ThrowIfNull(objLienzoDestino);

            float fltX0 = ptoInicio.FltX;
            float fltY0 = ptoInicio.FltY;
            float fltX1 = ptoFin.FltX;
            float fltY1 = ptoFin.FltY;

            if (objVentana is not null && !_objRecortadorLineas.RecortarSegmento(objVentana, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
            {
                return 0;
            }

            return _objDda.DibujarLinea(objLienzoDestino, fltX0, fltY0, fltX1, fltY1, clrColor);
        }

        /// <summary>
        /// Método reutilizable para que el módulo 3D (Esteban) dibuje polilíneas de curvas paramétricas.
        /// </summary>
        public int DibujarPolilineaCurvaDda(
            LienzoBitmap objLienzoDestino,
            IReadOnlyList<Punto2D> lstPuntosCurva,
            Color clrColor,
            VentanaRecorte2D? objVentana = null)
        {
            ArgumentNullException.ThrowIfNull(objLienzoDestino);
            ArgumentNullException.ThrowIfNull(lstPuntosCurva);

            int intTotalPixeles = 0;
            for (int intIndice = 0; intIndice < lstPuntosCurva.Count - 1; intIndice++)
            {
                intTotalPixeles += DibujarSegmentoCurvaDda(
                    objLienzoDestino,
                    lstPuntosCurva[intIndice],
                    lstPuntosCurva[intIndice + 1],
                    clrColor,
                    objVentana);
            }

            return intTotalPixeles;
        }

        /// <summary>
        /// Método reutilizable para que el módulo 3D (Esteban) dibuje aristas proyectadas de objetos tridimensionales.
        /// </summary>
        public int DibujarAristasObjeto3D(
            LienzoBitmap objLienzoDestino,
            IReadOnlyList<Punto2D> lstVerticesProyectados,
            IReadOnlyList<(int IntInicio, int IntFin)> lstAristas,
            Color clrColor,
            VentanaRecorte2D? objVentana = null)
        {
            ArgumentNullException.ThrowIfNull(objLienzoDestino);
            ArgumentNullException.ThrowIfNull(lstVerticesProyectados);
            ArgumentNullException.ThrowIfNull(lstAristas);

            if (objVentana is null)
            {
                return _objBresenham.DibujarAristasMalla(objLienzoDestino, lstVerticesProyectados, lstAristas, clrColor);
            }

            int intTotalPixeles = 0;
            for (int intIndice = 0; intIndice < lstAristas.Count; intIndice++)
            {
                (int intInicio, int intFin) = lstAristas[intIndice];
                if (intInicio < 0 || intInicio >= lstVerticesProyectados.Count
                    || intFin < 0 || intFin >= lstVerticesProyectados.Count)
                {
                    continue;
                }

                float fltX0 = lstVerticesProyectados[intInicio].FltX;
                float fltY0 = lstVerticesProyectados[intInicio].FltY;
                float fltX1 = lstVerticesProyectados[intFin].FltX;
                float fltY1 = lstVerticesProyectados[intFin].FltY;

                if (_objRecortadorLineas.RecortarSegmento(objVentana, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
                {
                    intTotalPixeles += _objBresenham.DibujarLinea(
                        objLienzoDestino,
                        (int)MathF.Round(fltX0),
                        (int)MathF.Round(fltY0),
                        (int)MathF.Round(fltX1),
                        (int)MathF.Round(fltY1),
                        clrColor);
                }
            }

            return intTotalPixeles;
        }

        /// <summary>
        /// Sobrecarga de conveniencia para aristas 3D proyectadas usando PointF de System.Drawing.
        /// </summary>
        public int DibujarAristasObjeto3D(
            LienzoBitmap objLienzoDestino,
            IReadOnlyList<PointF> lstVerticesProyectados,
            IReadOnlyList<(int IntInicio, int IntFin)> lstAristas,
            Color clrColor,
            VentanaRecorte2D? objVentana = null)
        {
            ArgumentNullException.ThrowIfNull(lstVerticesProyectados);

            List<Punto2D> lstPuntos = new List<Punto2D>(lstVerticesProyectados.Count);
            for (int intIndice = 0; intIndice < lstVerticesProyectados.Count; intIndice++)
            {
                lstPuntos.Add(Punto2D.DesdePointF(lstVerticesProyectados[intIndice]));
            }

            return DibujarAristasObjeto3D(objLienzoDestino, lstPuntos, lstAristas, clrColor, objVentana);
        }

        public void Dispose()
        {
            _objLienzo.Dispose();
        }
    }
}
