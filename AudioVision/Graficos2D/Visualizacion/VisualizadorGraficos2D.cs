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

        private readonly ParlanteVirtual2D _objParlanteIzquierdo;
        private readonly ParlanteVirtual2D _objParlanteDerecho;
        private readonly RenderizadorOndaDda _objRenderizadorOnda;
        private readonly RenderizadorEspectro2D _objRenderizadorEspectro;

        private VentanaRecorte2D _objVentanaOnda = new VentanaRecorte2D(256, 20, 768, 220);
        private VentanaRecorte2D _objVentanaEspectro = new VentanaRecorte2D(256, 240, 768, 560);
        private DatosAudio _objDatosAudioActuales = new DatosAudio();

        public string StrNombreModo => "AudioVision 2D - Parlantes y Algoritmos Propios";
        public ParlanteVirtual2D ObjParlanteIzquierdo => _objParlanteIzquierdo;
        public ParlanteVirtual2D ObjParlanteDerecho => _objParlanteDerecho;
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

            _objParlanteIzquierdo = new ParlanteVirtual2D(20, 40, 220, 480, RolFrecuenciaParlante.GravesIzquierdo);
            _objParlanteDerecho = new ParlanteVirtual2D(784, 40, 220, 480, RolFrecuenciaParlante.MediosAgudosDerecho);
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

            _objParlanteIzquierdo.Actualizar(_objDatosAudioActuales, dblDeltaSegura);
            _objParlanteDerecho.Actualizar(_objDatosAudioActuales, dblDeltaSegura);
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

            _objParlanteIzquierdo.Dibujar(
                _objLienzo,
                _objPoligonos,
                _objBresenham,
                _objCirculos,
                _objElipses,
                _objRelleno,
                objParametros.ClrColorPrimario,
                objParametros.ClrColorSecundario);

            _objParlanteDerecho.Dibujar(
                _objLienzo,
                _objPoligonos,
                _objBresenham,
                _objCirculos,
                _objElipses,
                _objRelleno,
                objParametros.ClrColorPrimario,
                objParametros.ClrColorSecundario);

            _objRenderizadorOnda.Dibujar(
                _objLienzo,
                _objVentanaOnda,
                _objDatosAudioActuales,
                _objDda,
                _objPoligonos,
                objParametros.ClrColorPrimario,
                Color.FromArgb(72, 92, 120));

            _objRenderizadorEspectro.Dibujar(
                _objLienzo,
                _objVentanaEspectro,
                _objPoligonos,
                _objBresenham,
                _objRelleno,
                objParametros.ClrColorPrimario,
                objParametros.ClrColorSecundario,
                Color.FromArgb(72, 92, 120));

            grpLienzo.DrawImageUnscaled(_objLienzo.ObtenerBitmapActualizado(), 0, 0);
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
            int intAnchoParlante = Math.Clamp((int)(intAnchoSeguro * 0.22f), 110, 240);
            int intAltoParlante = Math.Max(140, intAltoSeguro - (2 * intMargen));

            _objParlanteIzquierdo.ConfigurarDimensiones(intMargen, intMargen, intAnchoParlante, intAltoParlante);
            _objParlanteDerecho.ConfigurarDimensiones(intAnchoSeguro - intMargen - intAnchoParlante, intMargen, intAnchoParlante, intAltoParlante);

            int intCentroIzq = intMargen + intAnchoParlante + 16;
            int intCentroDer = intAnchoSeguro - intMargen - intAnchoParlante - 16;
            if (intCentroDer - intCentroIzq < 80)
            {
                intCentroIzq = intMargen + intAnchoParlante + 4;
                intCentroDer = intCentroIzq + 80;
            }

            int intAltoOnda = Math.Max(70, (int)((intAltoSeguro - (3 * intMargen)) * 0.42f));
            _objVentanaOnda = new VentanaRecorte2D(intCentroIzq, intMargen, intCentroDer, intMargen + intAltoOnda);

            int intInicioEspectroY = _objVentanaOnda.IntYMax + intMargen;
            int intFinEspectroY = Math.Max(intInicioEspectroY + 60, intAltoSeguro - intMargen);
            _objVentanaEspectro = new VentanaRecorte2D(intCentroIzq, intInicioEspectroY, intCentroDer, intFinEspectroY);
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
