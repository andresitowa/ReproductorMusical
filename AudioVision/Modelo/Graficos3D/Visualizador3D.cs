using AudioVision.Graficos2D.Rasterizacion;
using AudioVision.Interfaces;
using AudioVision.Modelo.Curvas;
using AudioVision.Modelo.Entidades;
using AudioVision.Utilidades;
using PuntoPantalla = AudioVision.Graficos2D.Entidades.Punto2D;

namespace AudioVision.Modelo.Graficos3D
{
    /// <summary>
    /// Visualizador de curvas y modelos Wireframe 3D dibujados a mano sobre un LienzoBitmap.
    /// </summary>
    public class Visualizador3D : IVisualizador3D, IDisposable
    {
        private const double DblFactorDistancia = 1.2;
        private const double DblVelocidadRotacion = 30;

        private readonly LienzoBitmap _objLienzo;
        private readonly AlgoritmoBresenham _objBresenham;
        private readonly AlgoritmoDda _objDda;
        private readonly AlgoritmoCirculoPuntoMedio _objCirculos;
        private readonly Proyeccion3D _objProyeccion;
        private DatosAudio _objDatosAudio;
        private double _dblAnguloRotacion;
        private double _dblTiempo;
        private double _dblAnguloFiguras;
        private double _dblVelocidad = 1.0;
        private float _fltGravesSuav;
        private float _fltMediosSuav;
        private float _fltAgudosSuav;
        private float _fltMediaGraves;
        private float _fltPulsoBeat;
        private ModoVisualizacion _objUltimoModo = ModoVisualizacion.Wireframe3D;
        private TipoFigura3D _objUltimaFigura = TipoFigura3D.DobleSolido;

        public string StrNombreEscena => "AudioVision 3D - Curvas y Wireframe";
        public double DblAnguloRotacion => _dblAnguloRotacion;
        public double DblAnguloFiguras => _dblAnguloFiguras;
        public Proyeccion3D ObjProyeccion => _objProyeccion;

        public Visualizador3D()
        {
            _objLienzo = new LienzoBitmap(1024, 580);
            _objBresenham = new AlgoritmoBresenham();
            _objDda = new AlgoritmoDda();
            _objCirculos = new AlgoritmoCirculoPuntoMedio();
            _objProyeccion = new Proyeccion3D(580 * DblFactorDistancia, 512, 290);
            _objDatosAudio = new DatosAudio();
        }

        public void Inicializar(int intAncho, int intAlto)
        {
            Redimensionar(intAncho, intAlto);
        }

        public void Actualizar(DatosAudio objDatosAudio, double dblTiempoDelta)
        {
            _objDatosAudio = objDatosAudio ?? new DatosAudio();
            double dblDeltaSegura = dblTiempoDelta > 0.0 ? dblTiempoDelta : (1.0 / 60.0);
            double dblDeltaVel = dblDeltaSegura * _dblVelocidad;
            _dblTiempo += dblDeltaVel;

            float fltAtaque = 0.65f;
            float fltCaida = Math.Clamp((float)(dblDeltaSegura * 7.5), 0.08f, 0.55f);
            float fltG = Math.Clamp(_objDatosAudio.FltEnergiaGraves, 0f, 1.5f);
            float fltM = Math.Clamp(_objDatosAudio.FltEnergiaMedios, 0f, 1.5f);
            float fltA = Math.Clamp(_objDatosAudio.FltEnergiaAgudos, 0f, 1.5f);

            _fltGravesSuav += (fltG - _fltGravesSuav) * (fltG >= _fltGravesSuav ? fltAtaque : fltCaida);
            _fltMediosSuav += (fltM - _fltMediosSuav) * (fltM >= _fltMediosSuav ? fltAtaque : fltCaida);
            _fltAgudosSuav += (fltA - _fltAgudosSuav) * (fltA >= _fltAgudosSuav ? fltAtaque : fltCaida);

            _fltMediaGraves += (fltG - _fltMediaGraves) * Math.Clamp((float)(dblDeltaSegura * 3.0), 0.02f, 0.25f);
            float fltExcesoBeat = Math.Max(0f, fltG - (_fltMediaGraves * 1.12f));
            _fltPulsoBeat = Math.Max(_fltPulsoBeat - (float)(dblDeltaSegura * 2.8), Math.Clamp(fltExcesoBeat * 1.85f, 0f, 1f));

            _dblAnguloRotacion += (DblVelocidadRotacion + 110 * _objDatosAudio.FltNivelRms + 75 * (_fltGravesSuav + _fltPulsoBeat * 0.4f)) * dblDeltaVel;
            _dblAnguloFiguras += (30 + Math.Min(_objDatosAudio.FltFrecuenciaDominanteHz, 2000) / 20.0) * dblDeltaVel;
        }

        // Dibuja el efecto del modo elegido en el lienzo y lo pega en el Graphics
        public void Renderizar(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            if (objParametros.IntAncho != _objLienzo.IntAncho || objParametros.IntAlto != _objLienzo.IntAlto)
            {
                Redimensionar(objParametros.IntAncho, objParametros.IntAlto);
            }

            _dblVelocidad = Math.Clamp(objParametros.FltVelocidadAnimacion, 0.2f, 2.5f);
            _objProyeccion.DblDistancia = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * Math.Clamp(objParametros.FltFactorPerspectiva, 0.55f, 2.3f);

            if (objParametros.BlnEstelaLuminosa
                && !objParametros.BlnMovimientoReducido
                && _objUltimoModo == objParametros.ObjModoVisualizacion
                && _objUltimaFigura == objParametros.ObjFigura3D)
            {
                _objLienzo.AtenuarHaciaFondo(objParametros.ClrColorFondo, 0.30f);
            }
            else
            {
                _objLienzo.Limpiar(objParametros.ClrColorFondo);
            }

            _objUltimoModo = objParametros.ObjModoVisualizacion;
            _objUltimaFigura = objParametros.ObjFigura3D;

            switch (objParametros.ObjModoVisualizacion)
            {
                case ModoVisualizacion.CurvasBezier:
                    DibujarCurva(objParametros, true);
                    break;
                case ModoVisualizacion.BSpline:
                    DibujarCurva(objParametros, false);
                    break;
                case ModoVisualizacion.Wireframe3D:
                    DibujarWireframe(objParametros);
                    break;
            }

            grpLienzo.DrawImageUnscaled(_objLienzo.ObtenerBitmapActualizado(), 0, 0);
        }

        /// <summary>
        /// Renderiza el modelo Wireframe 3D con fondo transparente para combinarlo sobre una escena 2D.
        /// </summary>
        public void RenderizarSuperpuesto(Graphics grpLienzo, ParametrosRenderizado objParametros)
        {
            if (objParametros.IntAncho != _objLienzo.IntAncho || objParametros.IntAlto != _objLienzo.IntAlto)
            {
                Redimensionar(objParametros.IntAncho, objParametros.IntAlto);
            }

            _dblVelocidad = Math.Clamp(objParametros.FltVelocidadAnimacion, 0.2f, 2.5f);
            _objProyeccion.DblDistancia = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * Math.Clamp(objParametros.FltFactorPerspectiva, 0.55f, 2.3f);
            _objLienzo.Limpiar(Color.Transparent);
            DibujarWireframe(objParametros);
            grpLienzo.DrawImageUnscaled(_objLienzo.ObtenerBitmapActualizado(), 0, 0);
        }

        public void ConfigurarCamara(Vector3D objPosicionCamara, Vector3D objObjetivoCamara)
        {
            double dblDx = objPosicionCamara.FltX - objObjetivoCamara.FltX;
            double dblDy = objPosicionCamara.FltY - objObjetivoCamara.FltY;
            double dblDz = objPosicionCamara.FltZ - objObjetivoCamara.FltZ;
            _objProyeccion.DblDistancia = Math.Sqrt(dblDx * dblDx + dblDy * dblDy + dblDz * dblDz);
        }

        public void Redimensionar(int intAncho, int intAlto)
        {
            _objLienzo.Redimensionar(intAncho, intAlto);
            _objProyeccion.DblCentroX = _objLienzo.IntAncho / 2.0;
            _objProyeccion.DblCentroY = _objLienzo.IntAlto / 2.0;
            _objProyeccion.DblDistancia = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * DblFactorDistancia;
        }

        // Calcula puntos de control que oscilan según la amplitud, el RMS y las bandas de frecuencia
        public List<PuntoControl> CalcularPuntosControl(int intCantidad, double dblFactorMovimiento)
        {
            return CalcularPuntosControlPorBanda(intCantidad, 1, dblFactorMovimiento);
        }

        private List<PuntoControl> CalcularPuntosControlPorBanda(int intCantidad, int intBanda, double dblFactorMovimiento)
        {
            List<PuntoControl> lstPuntos = new List<PuntoControl>();
            double dblMargen = _objLienzo.IntAncho * 0.08;
            double dblPaso = (_objLienzo.IntAncho - 2 * dblMargen) / Math.Max(1, intCantidad - 1);
            double dblAlturaMaxima = _objLienzo.IntAlto * 0.34 * dblFactorMovimiento;
            float[] arrEspectro = _objDatosAudio.ArrEspectroFrecuencia ?? Array.Empty<float>();
            float[] arrFrecuencias = _objDatosAudio.ArrFrecuenciasBinsHz ?? Array.Empty<float>();

            float fltEnergiaBanda = intBanda switch
            {
                0 => _fltGravesSuav + (_fltPulsoBeat * 0.4f),
                1 => _fltMediosSuav,
                _ => _fltAgudosSuav
            };

            double dblOffsetVertical = intBanda switch
            {
                0 => _objLienzo.IntAlto * 0.12,
                1 => 0.0,
                _ => -_objLienzo.IntAlto * 0.12
            };

            double dblFreqMinBanda = intBanda switch { 0 => 35.0, 1 => 250.0, _ => 2500.0 };
            double dblFreqMaxBanda = intBanda switch { 0 => 250.0, 1 => 2500.0, _ => 16000.0 };

            for (int intI = 0; intI < intCantidad; intI++)
            {
                double dblProgreso = (double)intI / Math.Max(1, intCantidad - 1);
                double dblMagnitudFft = ObtenerMagnitudFftRango(
                    arrEspectro,
                    arrFrecuencias,
                    dblFreqMinBanda + ((dblFreqMaxBanda - dblFreqMinBanda) * dblProgreso * 0.8),
                    dblFreqMinBanda + ((dblFreqMaxBanda - dblFreqMinBanda) * Math.Min(1.0, dblProgreso * 0.8 + 0.25)));

                double dblFase = (_dblTiempo * (1.6 + intBanda * 0.9)) + (intI * (1.1 + intBanda * 0.35));
                double dblSigno = (intI % 2 == 0) ? 1.0 : -1.0;
                double dblImpulso = (0.12 + 0.55 * fltEnergiaBanda + 0.55 * dblMagnitudFft) * dblSigno;
                double dblModulacion = 0.72 + (0.28 * Math.Sin(dblFase));
                double dblX = dblMargen + intI * dblPaso;
                double dblY = (_objLienzo.IntAlto / 2.0) + dblOffsetVertical + (dblAlturaMaxima * dblImpulso * dblModulacion);
                lstPuntos.Add(new PuntoControl(dblX, dblY));
            }

            return lstPuntos;
        }

        private static double ObtenerMagnitudFftRango(float[] arrEspectro, float[] arrFrecuencias, double dblF0, double dblF1)
        {
            if (arrEspectro.Length == 0)
            {
                return 0.0;
            }

            if (arrFrecuencias.Length >= arrEspectro.Length)
            {
                double dblSuma = 0.0;
                int intConteo = 0;
                for (int intI = 1; intI < arrEspectro.Length; intI++)
                {
                    if (arrFrecuencias[intI] >= dblF0 && arrFrecuencias[intI] <= dblF1)
                    {
                        dblSuma += Math.Abs(arrEspectro[intI]);
                        intConteo++;
                    }
                }

                if (intConteo > 0)
                {
                    return Math.Clamp(dblSuma / intConteo, 0.0, 1.5);
                }
            }

            int intIdx = Math.Clamp((int)((dblF0 / 16000.0) * (arrEspectro.Length - 1)), 0, arrEspectro.Length - 1);
            return Math.Clamp(Math.Abs(arrEspectro[intIdx]), 0.0, 1.5);
        }

        private void DibujarCurva(ParametrosRenderizado objParametros, bool blnEsBezier)
        {
            double dblFactorMovimiento = (objParametros.BlnMovimientoReducido ? 0.5 : 1.0)
                * Math.Clamp(objParametros.FltEscalaVisual * objParametros.FltSensibilidad, 0.4f, 2.2f);
            int intCantidadPuntos = blnEsBezier ? 6 : 9;
            int intCapas = Math.Clamp(objParametros.IntCapasCurva, 1, 3);
            Color[] arrColoresBanda = { objParametros.ClrColorPrimario, objParametros.ClrColorAcento, objParametros.ClrColorSecundario };
            Color clrPoligono = PaletaEstilos.CalcularLuminanciaRelativa(objParametros.ClrColorFondo) > 0.5
                ? Color.FromArgb(175, 181, 192)
                : Color.FromArgb(95, objParametros.ClrColorAcento);

            // Dibuja 3 cintas reales: Graves (0), Medios (1) y Agudos (2)
            for (int intBanda = intCapas - 1; intBanda >= 0; intBanda--)
            {
                List<PuntoControl> lstCapa = CalcularPuntosControlPorBanda(intCantidadPuntos, intBanda, dblFactorMovimiento);

                if (objParametros.BlnMostrarPoligonoControl && intBanda == 1)
                {
                    List<Punto2D> lstPoligonoControl = new List<Punto2D>();
                    foreach (PuntoControl objPuntoControl in lstCapa)
                    {
                        lstPoligonoControl.Add(objPuntoControl.ObjPosicion);
                    }

                    DibujarPolilinea(lstPoligonoControl, clrPoligono);
                    foreach (PuntoControl objPto in lstCapa)
                    {
                        _objCirculos.DibujarCirculo(
                            _objLienzo,
                            (int)Math.Round(objPto.ObjPosicion.DblX),
                            (int)Math.Round(objPto.ObjPosicion.DblY),
                            3,
                            objParametros.ClrColorPrimario);
                    }
                }

                List<Punto2D> lstCurva = blnEsBezier
                    ? new CurvaBezier(lstCapa).GenerarCurva(110)
                    : new CurvaBSpline(lstCapa, 3).GenerarCurva(110);

                DibujarPolilinea(lstCurva, arrColoresBanda[intBanda % arrColoresBanda.Length]);
            }
        }

        // Crea un poligono regular cerrado y lo escala, rota y traslada segun el audio con Transformacion2D
        public List<Punto2D> CalcularFigura(int intLados, double dblCentroX, double dblCentroY, double dblFactorMovimiento)
        {
            double dblRadio = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * 0.07;
            List<Punto2D> lstFigura = new List<Punto2D>();

            for (int intI = 0; intI <= intLados; intI++)
            {
                double dblAngulo = 2 * Math.PI * intI / intLados - Math.PI / 2;
                lstFigura.Add(new Punto2D(dblRadio * Math.Cos(dblAngulo), dblRadio * Math.Sin(dblAngulo)));
            }

            double dblIntensidad = 0.4 * _objDatosAudio.FltAmplitudPico + 0.6 * _objDatosAudio.FltNivelRms;
            double dblEscala = 1 + dblIntensidad * dblFactorMovimiento;
            double dblDx = dblRadio * 1.5 * _objDatosAudio.FltEnergiaGraves * Math.Sin(_dblTiempo * 3) * dblFactorMovimiento;
            double dblDy = -dblRadio * _objDatosAudio.FltEnergiaAgudos * dblFactorMovimiento;
            Punto2D objOrigen = new Punto2D(0, 0);

            lstFigura = Transformacion2D.EscalarFigura(lstFigura, dblEscala, dblEscala, objOrigen);
            lstFigura = Transformacion2D.RotarFigura(lstFigura, _dblAnguloFiguras, objOrigen);
            return Transformacion2D.TrasladarFigura(lstFigura, dblCentroX + dblDx, dblCentroY + dblDy);
        }

        // Convierte los puntos al Punto2D de pantalla y los une con DDA
        private void DibujarPolilinea(List<Punto2D> lstPuntos, Color clrColor)
        {
            List<PuntoPantalla> lstPuntosPantalla = new List<PuntoPantalla>();
            foreach (Punto2D objPunto in lstPuntos)
            {
                lstPuntosPantalla.Add(new PuntoPantalla((float)objPunto.DblX, (float)objPunto.DblY));
            }

            _objDda.DibujarPolilinea(_objLienzo, lstPuntosPantalla, clrColor);
        }

        // Crea 3 modelos nuevos en cada fotograma (Graves, Agudos, Medios) y les aplica escala, rotación y traslación según el audio
        public List<Modelo3D> CrearModelosWireframe(double dblFactorMovimiento)
        {
            float fltFactor = (float)dblFactorMovimiento;
            float fltTamano = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * 0.26f;
            float fltSalto = -fltTamano * 0.26f * _objDatosAudio.FltAmplitudPico * fltFactor;
            float fltAcercamiento = -fltTamano * 0.72f * _objDatosAudio.FltNivelRms * fltFactor;

            float fltEscalaCubo = 1f + (0.55f * (_fltGravesSuav + (_fltPulsoBeat * 0.45f)) * fltFactor);
            Modelo3D objCubo = Modelo3D.CrearCubo(fltTamano);
            Transformacion3D.EscalarModelo(objCubo, fltEscalaCubo, fltEscalaCubo, fltEscalaCubo);
            Transformacion3D.RotarModeloX(objCubo, _dblAnguloRotacion * 0.48);
            Transformacion3D.RotarModeloY(objCubo, _dblAnguloRotacion);
            Transformacion3D.TrasladarModelo(objCubo, -fltTamano * 1.45f, fltSalto, fltAcercamiento);

            float fltEscalaPiramide = 1f + (0.48f * _fltAgudosSuav * fltFactor);
            float fltAlturaPiramide = fltEscalaPiramide * (1f + (0.52f * _fltAgudosSuav * fltFactor));
            Modelo3D objPiramide = Modelo3D.CrearPiramide(fltTamano);
            Transformacion3D.EscalarModelo(objPiramide, fltEscalaPiramide, fltAlturaPiramide, fltEscalaPiramide);
            Transformacion3D.RotarModeloY(objPiramide, -_dblAnguloRotacion * 1.15);
            Transformacion3D.RotarModeloZ(objPiramide, 16.0 * _fltAgudosSuav * Math.Sin(_dblTiempo * 4.0) * fltFactor);
            Transformacion3D.TrasladarModelo(objPiramide, fltTamano * 1.45f, fltSalto, fltAcercamiento);

            float fltEscalaOctaedro = 1f + (0.52f * _fltMediosSuav * fltFactor);
            Modelo3D objOctaedro = Modelo3D.CrearOctaedro(fltTamano * 0.96f);
            Transformacion3D.EscalarModelo(objOctaedro, fltEscalaOctaedro, fltEscalaOctaedro, fltEscalaOctaedro);
            Transformacion3D.RotarModeloX(objOctaedro, -_dblAnguloRotacion * 0.65);
            Transformacion3D.RotarModeloY(objOctaedro, _dblAnguloRotacion * 0.85);
            Transformacion3D.TrasladarModelo(objOctaedro, 0f, -fltSalto * 0.4f, fltAcercamiento * 1.1f);

            return new List<Modelo3D> { objCubo, objPiramide, objOctaedro };
        }

        private void DibujarWireframe(ParametrosRenderizado objParametros)
        {
            double dblFactorMovimiento = (objParametros.BlnMovimientoReducido ? 0.5 : 1.0) * Math.Clamp(objParametros.FltSensibilidad, 0.5f, 2.2f);
            float fltEscalaVisual = Math.Clamp(objParametros.FltEscalaVisual, 0.55f, 1.65f);
            float fltFactor = (float)dblFactorMovimiento;
            float fltTamano = Math.Min(_objLienzo.IntAncho, _objLienzo.IntAlto) * 0.28f * fltEscalaVisual;
            float fltSalto = -fltTamano * 0.20f * _objDatosAudio.FltAmplitudPico * fltFactor;
            float fltAcercamiento = -fltTamano * 0.62f * _objDatosAudio.FltNivelRms * fltFactor;

            if (objParametros.ObjFigura3D == TipoFigura3D.DobleSolido)
            {
                List<Modelo3D> lstModelos = CrearModelosWireframe(dblFactorMovimiento);
                foreach (Modelo3D objM in lstModelos)
                {
                    Transformacion3D.EscalarModelo(objM, fltEscalaVisual, fltEscalaVisual, fltEscalaVisual);
                }

                // Trío 3 Bandas: Graves (Cubo), Medios (Octaedro central), Agudos (Pirámide)
                DibujarModelo(lstModelos[2], objParametros.ClrColorAcento, objParametros.ClrColorFondo, fltTamano * 1.2f);
                DibujarModelo(lstModelos[0], objParametros.ClrColorPrimario, objParametros.ClrColorFondo, fltTamano * 1.2f);
                DibujarModelo(lstModelos[1], objParametros.ClrColorSecundario, objParametros.ClrColorFondo, fltTamano * 1.2f);
                return;
            }

            // En figura única: 3 envolventes concéntricas (Núcleo Graves, Capa Medios, Halo Agudos)
            float[] arrEscalasBase = { 0.58f, 0.94f, 1.28f };
            float[] arrEnergiasBanda =
            {
                _fltGravesSuav + (_fltPulsoBeat * 0.5f),
                _fltMediosSuav,
                _fltAgudosSuav
            };
            Color[] arrColoresBanda =
            {
                objParametros.ClrColorPrimario,
                objParametros.ClrColorAcento,
                objParametros.ClrColorSecundario
            };

            for (int intBanda = 2; intBanda >= 0; intBanda--)
            {
                float fltTamanoCapa = fltTamano * arrEscalasBase[intBanda];
                float fltEscalaDinamica = 1f + (0.42f * arrEnergiasBanda[intBanda] * fltFactor);
                Modelo3D objModelo = objParametros.ObjFigura3D switch
                {
                    TipoFigura3D.Cubo => Modelo3D.CrearCubo(fltTamanoCapa),
                    TipoFigura3D.Piramide => Modelo3D.CrearPiramide(fltTamanoCapa),
                    TipoFigura3D.Octaedro => Modelo3D.CrearOctaedro(fltTamanoCapa),
                    _ => Modelo3D.CrearPrismaHexagonal(fltTamanoCapa)
                };

                double dblSigno = intBanda == 1 ? -1.0 : 1.0;
                Transformacion3D.EscalarModelo(objModelo, fltEscalaDinamica, fltEscalaDinamica, fltEscalaDinamica);
                Transformacion3D.RotarModeloX(objModelo, _dblAnguloRotacion * (0.55 + intBanda * 0.12) * dblSigno);
                Transformacion3D.RotarModeloY(objModelo, _dblAnguloRotacion * (0.85 + intBanda * 0.18) * dblSigno);
                Transformacion3D.RotarModeloZ(objModelo, 18.0 * arrEnergiasBanda[intBanda] * Math.Sin(_dblTiempo * (2.5 + intBanda)) * fltFactor);
                Transformacion3D.TrasladarModelo(objModelo, 0f, fltSalto, fltAcercamiento);
                DibujarModelo(objModelo, arrColoresBanda[intBanda], objParametros.ClrColorFondo, fltTamano * 1.4f);
            }
        }

        // Proyecta los vértices del modelo y dibuja con Bresenham las aristas visibles con depth cueing
        private void DibujarModelo(Modelo3D objModelo, Color clrColor, Color clrFondo, float fltRangoZ)
        {
            List<PuntoPantalla> lstProyectados = new List<PuntoPantalla>();
            List<bool> lstVisibles = new List<bool>();

            foreach (Vector3D objVertice in objModelo.LstVertices)
            {
                bool blnVisible = _objProyeccion.Proyectar(objVertice, out Punto2D objPunto);
                lstProyectados.Add(new PuntoPantalla((float)objPunto.DblX, (float)objPunto.DblY));
                lstVisibles.Add(blnVisible);
            }

            float fltRangoSeguro = Math.Max(1f, fltRangoZ);
            bool blnFondoTransparente = clrFondo.A == 0;
            foreach (Arista objArista in objModelo.LstAristas)
            {
                if (!lstVisibles[objArista.IntIndiceInicio] || !lstVisibles[objArista.IntIndiceFin])
                {
                    continue;
                }

                Color clrArista = clrColor;
                if (!blnFondoTransparente)
                {
                    float fltZPromedio = (objModelo.LstVertices[objArista.IntIndiceInicio].FltZ + objModelo.LstVertices[objArista.IntIndiceFin].FltZ) * 0.5f;
                    float fltFactorProfundidad = Math.Clamp((fltZPromedio + fltRangoSeguro) / (2f * fltRangoSeguro), 0f, 1f);
                    float fltMezclaFondo = fltFactorProfundidad * 0.48f;
                    clrArista = Color.FromArgb(
                        255,
                        (int)MathF.Round(clrColor.R + ((clrFondo.R - clrColor.R) * fltMezclaFondo)),
                        (int)MathF.Round(clrColor.G + ((clrFondo.G - clrColor.G) * fltMezclaFondo)),
                        (int)MathF.Round(clrColor.B + ((clrFondo.B - clrColor.B) * fltMezclaFondo)));
                }

                _objBresenham.DibujarLinea(
                    _objLienzo,
                    lstProyectados[objArista.IntIndiceInicio].IntXRedondeado,
                    lstProyectados[objArista.IntIndiceInicio].IntYRedondeado,
                    lstProyectados[objArista.IntIndiceFin].IntXRedondeado,
                    lstProyectados[objArista.IntIndiceFin].IntYRedondeado,
                    clrArista);
            }
        }

        public void Dispose()
        {
            _objLienzo.Dispose();
        }
    }
}
