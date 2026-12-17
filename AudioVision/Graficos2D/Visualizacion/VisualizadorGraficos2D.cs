using AudioVision.Graficos2D.Entidades;
using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Graficos2D.Recorte;
using AudioVision.Graficos2D.Relleno;
using AudioVision.Interfaces;
using AudioVision.Modelo;
using AudioVision.Utilidades;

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
        private float _fltEnergiaGravesMedia;
        private float _fltPulsoBeat;
        private float _fltProgresoOndaBeat;
        private float _fltUltimaSensibilidad = 1.25f;
        private float _fltUltimoSuavizado = 0.55f;
        private float _fltEscalaVisual = 1.0f;
        private float _fltVelocidadAnimacion = 1.0f;
        private ModoVisualizacion _objUltimoModo = ModoVisualizacion.Combinado;

        public string StrNombreModo => "AudioVision 2D - Aros y Algoritmos Propios";
        public float FltPulsoBeat => _fltPulsoBeat;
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
            _dblTiempoAnimacion += dblDeltaSegura * _fltVelocidadAnimacion;

            float fltFactorAtaque = 0.68f;
            float fltFactorCaida = Math.Clamp((float)(dblDeltaSegura * (14.0 - (_fltUltimoSuavizado * 9.0))), 0.08f, 0.75f);
            float fltGraves = Math.Clamp(_objDatosAudioActuales.FltEnergiaGraves * _fltUltimaSensibilidad, 0f, 1.5f);
            float fltMedios = Math.Clamp(_objDatosAudioActuales.FltEnergiaMedios * _fltUltimaSensibilidad, 0f, 1.5f);
            float fltAgudos = Math.Clamp(_objDatosAudioActuales.FltEnergiaAgudos * _fltUltimaSensibilidad, 0f, 1.5f);

            _fltGravesSuavizado += (fltGraves - _fltGravesSuavizado) * (fltGraves >= _fltGravesSuavizado ? fltFactorAtaque : fltFactorCaida);
            _fltMediosSuavizado += (fltMedios - _fltMediosSuavizado) * (fltMedios >= _fltMediosSuavizado ? fltFactorAtaque : fltFactorCaida);
            _fltAgudosSuavizado += (fltAgudos - _fltAgudosSuavizado) * (fltAgudos >= _fltAgudosSuavizado ? fltFactorAtaque : fltFactorCaida);

            _fltEnergiaGravesMedia += (fltGraves - _fltEnergiaGravesMedia) * Math.Clamp((float)(dblDeltaSegura * 3.0), 0.02f, 0.25f);
            float fltExcesoBeat = Math.Max(0f, fltGraves - (_fltEnergiaGravesMedia * 1.12f));
            _fltPulsoBeat = Math.Max(_fltPulsoBeat - (float)(dblDeltaSegura * 2.8), Math.Clamp(fltExcesoBeat * 1.9f, 0f, 1f));

            if (_fltPulsoBeat > 0.35f && _fltProgresoOndaBeat <= 0.05f)
            {
                _fltProgresoOndaBeat = 0.06f;
            }
            else if (_fltProgresoOndaBeat > 0f)
            {
                _fltProgresoOndaBeat += (float)(dblDeltaSegura * 1.45);
                if (_fltProgresoOndaBeat >= 1.0f)
                {
                    _fltProgresoOndaBeat = 0f;
                }
            }

            ActualizarRadiosAnillos(_objVentanaOnda);
            _objRenderizadorEspectro.Actualizar(_objDatosAudioActuales, dblDeltaSegura, _fltUltimaSensibilidad, _fltUltimoSuavizado);
        }

        public void Dibujar(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            ArgumentNullException.ThrowIfNull(grpLienzo);
            ArgumentNullException.ThrowIfNull(objParametros);

            _fltUltimaSensibilidad = Math.Clamp(objParametros.FltSensibilidad, 0.4f, 2.5f);
            _fltUltimoSuavizado = Math.Clamp(objParametros.FltSuavizado, 0.05f, 0.95f);
            _fltEscalaVisual = Math.Clamp(objParametros.FltEscalaVisual, 0.55f, 1.65f);
            _fltVelocidadAnimacion = Math.Clamp(objParametros.FltVelocidadAnimacion, 0.2f, 2.5f);
            _objRenderizadorEspectro.ConfigurarCantidadBarras(objParametros.IntCantidadBarras);

            if (objParametros.IntAncho > 0 && objParametros.IntAlto > 0
                && (objParametros.IntAncho != _objLienzo.IntAncho || objParametros.IntAlto != _objLienzo.IntAlto))
            {
                Redimensionar(objParametros.IntAncho, objParametros.IntAlto);
            }

            if (objParametros.BlnEstelaLuminosa
                && !objParametros.BlnMovimientoReducido
                && _objUltimoModo == objParametros.ObjModoVisualizacion
                && objParametros.ObjModoVisualizacion != ModoVisualizacion.Espectro)
            {
                _objLienzo.AtenuarHaciaFondo(objParametros.ClrColorFondo, 0.34f);
            }
            else
            {
                _objLienzo.Limpiar(objParametros.ClrColorFondo);
            }

            _objUltimoModo = objParametros.ObjModoVisualizacion;

            VentanaRecorte2D objVentanaCompleta = new VentanaRecorte2D(
                14,
                14,
                Math.Max(30, _objLienzo.IntAncho - 15),
                Math.Max(30, _objLienzo.IntAlto - 15));
            bool blnLienzoClaro = PaletaEstilos.CalcularLuminanciaRelativa(objParametros.ClrColorFondo) > 0.5;
            Color clrMarco = blnLienzoClaro
                ? Color.FromArgb(208, 213, 221)
                : Color.FromArgb(46, 62, 88);
            Color clrEco = blnLienzoClaro
                ? Color.FromArgb(182, 188, 198)
                : Color.FromArgb(
                    Math.Max(0, objParametros.ClrColorAcento.R / 2),
                    Math.Max(0, objParametros.ClrColorAcento.G / 2),
                    Math.Max(0, objParametros.ClrColorAcento.B / 2));

            switch (objParametros.ObjModoVisualizacion)
            {
                case ModoVisualizacion.Onda:
                    _objRenderizadorOnda.Dibujar(
                        _objLienzo,
                        objVentanaCompleta,
                        _objDatosAudioActuales,
                        _objDda,
                        _objPoligonos,
                        _objRecortadorLineas,
                        objParametros.ClrColorPrimario,
                        clrMarco,
                        blnDibujarMarco: false,
                        fltSensibilidad: _fltUltimaSensibilidad,
                        fltSuavizado: _fltUltimoSuavizado,
                        clrEco: clrEco,
                        clrMedios: objParametros.ClrColorAcento,
                        clrAgudos: objParametros.ClrColorSecundario);
                    break;

                case ModoVisualizacion.Espectro:
                    _objRenderizadorEspectro.Dibujar(
                        _objLienzo,
                        objVentanaCompleta,
                        _objPoligonos,
                        _objBresenham,
                        _objRelleno,
                        _objRecortadorLineas,
                        _objRecortadorPoligonos,
                        objParametros.ClrColorPrimario,
                        objParametros.ClrColorSecundario,
                        clrMarco,
                        blnDibujarMarco: false,
                        blnModoEspejo: objParametros.BlnEspectroEspejo,
                        clrColorAcento: objParametros.ClrColorAcento);
                    break;

                case ModoVisualizacion.Figuras:
                    DibujarEfectosGeometricosRecortados(
                        _objLienzo,
                        objVentanaCompleta,
                        _objDatosAudioActuales,
                        objParametros.ClrColorPrimario,
                        objParametros.ClrColorSecundario);
                    break;

                default:
                    _objRenderizadorOnda.Dibujar(
                        _objLienzo,
                        _objVentanaOnda,
                        _objDatosAudioActuales,
                        _objDda,
                        _objPoligonos,
                        _objRecortadorLineas,
                        objParametros.ClrColorPrimario,
                        clrMarco,
                        blnDibujarMarco: false,
                        fltSensibilidad: _fltUltimaSensibilidad,
                        fltSuavizado: _fltUltimoSuavizado,
                        clrEco: clrEco,
                        clrMedios: objParametros.ClrColorAcento,
                        clrAgudos: objParametros.ClrColorSecundario);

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
                        clrMarco,
                        blnDibujarMarco: false,
                        blnModoEspejo: objParametros.BlnEspectroEspejo,
                        clrColorAcento: objParametros.ClrColorAcento);
                    break;
            }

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

            int intRadioGraves = CalcularRadioAcotado(intRadioMaximo, 0.20f, 0.19f, fltGraves + (_fltPulsoBeat * 0.45f), 4);
            int intRadioMedios = CalcularRadioAcotado(intRadioMaximo, 0.42f, 0.18f, fltMedios, 6);
            int intRadioAgudos = CalcularRadioAcotado(intRadioMaximo, 0.62f, 0.20f, fltAgudos, 8);
            int intRadioElipseX = CalcularRadioAcotado(intRadioMaximo, 0.78f, 0.20f, fltMedios, 8);
            int intRadioElipseY = CalcularRadioAcotado(intRadioMaximo, 0.66f, 0.22f, fltAgudos, 6);

            bool blnTemaClaro = PaletaEstilos.CalcularLuminanciaRelativa(clrColorPrimario) < 0.15;
            Color clrAcento = Color.FromArgb(
                (clrColorPrimario.R + clrColorSecundario.R) / 2,
                (clrColorPrimario.G + clrColorSecundario.G) / 2,
                (clrColorPrimario.B + clrColorSecundario.B) / 2);
            Color clrRellenoGraves = blnTemaClaro
                ? Color.FromArgb(228, 231, 237)
                : Color.FromArgb(
                    clrColorPrimario.R / 5,
                    clrColorPrimario.G / 5,
                    clrColorPrimario.B / 5);

            // Capa 1 — Graves: Núcleo central Punto Medio + Flood Fill + onda expansiva de beat
            _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioGraves, clrColorPrimario);
            if (intRadioGraves >= 2 && clrRellenoGraves.ToArgb() != clrColorPrimario.ToArgb())
            {
                _objRelleno.RellenarFiguraCerrada(objLienzoDestino, intCentroX, intCentroY, clrRellenoGraves, clrColorPrimario);
            }

            if (_fltProgresoOndaBeat > 0.02f)
            {
                int intRadioOndaBeat = Math.Clamp(
                    (int)MathF.Round(intRadioGraves + (_fltProgresoOndaBeat * (intRadioMaximo - intRadioGraves))),
                    intRadioGraves,
                    intRadioMaximo);
                Color clrBeat = blnTemaClaro ? Color.FromArgb(150, 156, 168) : clrAcento;
                _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioOndaBeat, clrBeat);
            }

            // Capa 2 — Medios: Anillo intermedio + espectro radial de 24 rayos + hexágono rotatorio
            _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioMedios, clrAcento);

            // Capa 3 — Agudos: Anillo exterior + elipse envolvente
            _objCirculos.DibujarCirculo(objLienzoDestino, intCentroX, intCentroY, intRadioAgudos, clrColorSecundario);
            _objElipses.DibujarElipse(objLienzoDestino, intCentroX, intCentroY, intRadioElipseX, intRadioElipseY, clrAcento);

            float fltBaseRadio = Math.Min(objVentana.IntAncho, objVentana.IntAlto) * 0.34f * _fltEscalaVisual;
            float fltAngulo = (float)(_dblTiempoAnimacion * 1.35);

            // Polígono animado 1 (Medios): hexágono reactivo recortado con Sutherland-Hodgman
            Color clrHexagono = blnTemaClaro ? Color.FromArgb(128, 136, 148) : clrAcento;
            Poligono2D objHexagono = ConstructorPoligonos2D.CrearPoligonoRegular(
                ptoCentro,
                fltBaseRadio * (0.68f + (fltMedios * 0.52f)),
                6,
                fltAngulo,
                clrHexagono);
            Poligono2D objHexagonoRecortado = _objRecortadorPoligonos.RecortarPoligono(objHexagono, objVentanaInterna);
            if (objHexagonoRecortado.LstVertices.Count >= 3)
            {
                _objPoligonos.DibujarPoligono(objLienzoDestino, objHexagonoRecortado);
            }

            // Polígono animado 2 (Agudos): diamante interior contra-rotatorio
            Poligono2D objDiamante = ConstructorPoligonos2D.CrearPoligonoRegular(
                ptoCentro,
                fltBaseRadio * (0.38f + (fltAgudos * 0.45f)),
                4,
                -fltAngulo * 1.6f,
                clrColorSecundario);
            Poligono2D objDiamanteRecortado = _objRecortadorPoligonos.RecortarPoligono(objDiamante, objVentanaInterna);
            if (objDiamanteRecortado.LstVertices.Count >= 3)
            {
                _objPoligonos.DibujarPoligono(objLienzoDestino, objDiamanteRecortado);
            }

            // Espectro radial de 24 rayos (Medios) recortados con Cohen-Sutherland
            const int intCantidadRayos = 24;
            float[] arrEspectro = objDatos.ArrEspectroFrecuencia ?? Array.Empty<float>();
            for (int intRayo = 0; intRayo < intCantidadRayos; intRayo++)
            {
                float fltEnergiaRayo = fltMedios;
                if (arrEspectro.Length > 0)
                {
                    int intBin = Math.Clamp((int)MathF.Floor(MathF.Pow((float)intRayo / intCantidadRayos, 1.5f) * (arrEspectro.Length - 1)), 0, arrEspectro.Length - 1);
                    fltEnergiaRayo = Math.Max(fltMedios * 0.4f, arrEspectro[intBin] * _fltUltimaSensibilidad);
                }

                float fltAnguloRayo = (fltAngulo * 0.35f) + (intRayo * (2f * MathF.PI / intCantidadRayos));
                float fltInicioR = intRadioGraves + 4f;
                float fltFinR = fltInicioR + (fltBaseRadio * (0.14f + (fltEnergiaRayo * 0.62f)));
                float fltX0 = ptoCentro.FltX + (MathF.Cos(fltAnguloRayo) * fltInicioR);
                float fltY0 = ptoCentro.FltY + (MathF.Sin(fltAnguloRayo) * fltInicioR);
                float fltX1 = ptoCentro.FltX + (MathF.Cos(fltAnguloRayo) * fltFinR);
                float fltY1 = ptoCentro.FltY + (MathF.Sin(fltAnguloRayo) * fltFinR);

                if (_objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
                {
                    Color clrRayo = (intRayo % 3 == 0)
                        ? clrColorPrimario
                        : (intRayo % 3 == 1 ? clrAcento : clrColorSecundario);
                    _objBresenham.DibujarLinea(
                        objLienzoDestino,
                        (int)MathF.Round(fltX0),
                        (int)MathF.Round(fltY0),
                        (int)MathF.Round(fltX1),
                        (int)MathF.Round(fltY1),
                        clrRayo);
                }
            }

            // 12 destellos exteriores de agudos
            const int intCantidadDestellos = 12;
            float fltRadioDestelloBase = Math.Max(intRadioMedios, intRadioAgudos) + 4f;
            float fltRadioDestelloFin = fltRadioDestelloBase + (fltBaseRadio * (0.08f + (fltAgudos * 0.38f)));
            for (int intD = 0; intD < intCantidadDestellos; intD++)
            {
                float fltAng = (-fltAngulo * 0.6f) + (intD * (2f * MathF.PI / intCantidadDestellos));
                float fltX0 = ptoCentro.FltX + (MathF.Cos(fltAng) * fltRadioDestelloBase);
                float fltY0 = ptoCentro.FltY + (MathF.Sin(fltAng) * fltRadioDestelloBase);
                float fltX1 = ptoCentro.FltX + (MathF.Cos(fltAng) * fltRadioDestelloFin);
                float fltY1 = ptoCentro.FltY + (MathF.Sin(fltAng) * fltRadioDestelloFin);

                if (_objRecortadorLineas.RecortarSegmento(objVentanaInterna, ref fltX0, ref fltY0, ref fltX1, ref fltY1))
                {
                    _objBresenham.DibujarLinea(
                        objLienzoDestino,
                        (int)MathF.Round(fltX0),
                        (int)MathF.Round(fltY0),
                        (int)MathF.Round(fltX1),
                        (int)MathF.Round(fltY1),
                        clrColorSecundario);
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
