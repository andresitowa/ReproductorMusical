using System.Diagnostics;
using System.Drawing.Drawing2D;
using AudioVision.Controlador;
using AudioVision.Graficos2D.Visualizacion;
using AudioVision.Interfaces;
using AudioVision.Modelo;
using AudioVision.Modelo.Audio;
using AudioVision.Modelo.Graficos3D;
using AudioVision.Utilidades;

namespace AudioVision.Vista
{
    /// <summary>
    /// Formulario principal de la aplicación AudioVision (Vista MVC).
    /// Layout Galería + Dock Inferior con estética monocromática editorial y panel Estudio/Lista colapsable.
    /// </summary>
    public partial class FrmPrincipal : Form, IVistaPrincipal
    {
        private readonly ControladorPrincipal _objControlador;
        private readonly Stopwatch _objCronometroFotograma = new Stopwatch();
        private readonly Stopwatch _objCronometroFps = new Stopwatch();
        private readonly Stopwatch _objCronometroNota = Stopwatch.StartNew();
        private readonly ParametrosRenderizado _objParametrosRenderizado = new ParametrosRenderizado();
        private readonly IndicadorBandasCompacto _objIndicadorBandas = new IndicadorBandasCompacto();
        private readonly RenderizadorVinilo _objRenderizadorVinilo = new RenderizadorVinilo();
        private readonly List<string> _lstColaPistas = new List<string>();
        private readonly List<int> _lstIndicesFiltrados = new List<int>();
        private readonly HashSet<string> _setFavoritos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly Random _objAleatorio = new Random();
        private readonly Dictionary<ModoVisualizacion, BotonRetro> _dicBotonesModo = new Dictionary<ModoVisualizacion, BotonRetro>();

        private Bitmap? _objBitmapLienzo;
        private TemaVisual _objTemaActual = PaletaEstilos.TemaEditorialClaro;
        private int _intIndiceColaActual = -1;
        private int _intConteoFotogramas;
        private double _dblFpsActuales;
        private bool _blnRenderizando;
        private bool _blnArrastrandoProgreso;
        private bool _blnActualizandoControles;
        private bool _blnMostrarHudMatematico;
        private bool _blnModoInmersivo;
        private bool _blnPanelStudioAbierto;
        private bool _blnRepetirActivo;
        private bool _blnAleatorioActivo;
        private bool _blnSoloFavoritos;
        private bool _blnMostrarTarjetaCaratula;
        private readonly bool _blnPermitirPreferenciasDisco;
        private int _intUltimoSegundoTooltip = -1;

        public ControladorPrincipal ObjControlador => _objControlador;
        public TemaVisual ObjTemaActual => _objTemaActual;
        public double DblFpsActuales => _dblFpsActuales;
        public bool BlnMostrarHudMatematico => _blnMostrarHudMatematico;
        public bool BlnModoInmersivo => _blnModoInmersivo;
        public bool BlnPanelStudioAbierto => _blnPanelStudioAbierto;
        public IReadOnlyList<string> LstColaPistas => _lstColaPistas;

        public FrmPrincipal()
            : this(new ReproductorAudio(new ProcesadorAudio()), new VisualizadorGraficos2D(), new Visualizador3D(), true)
        {
        }

        public FrmPrincipal(
            IReproductorAudio objReproductor,
            IVisualizador2D? objVisualizador2D = null,
            IVisualizador3D? objVisualizador3D = null,
            bool blnCargarPreferencias = false)
        {
            _blnPermitirPreferenciasDisco = blnCargarPreferencias;
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;
            AllowDrop = true;

            _objControlador = new ControladorPrincipal(
                this,
                null,
                objVisualizador2D ?? new VisualizadorGraficos2D(),
                objVisualizador3D ?? new Visualizador3D());

            MapearBotonesModo();
            ConfigurarSelectores();
            ConfigurarAyudasContextuales();
            ConfigurarAccesibilidadYFoco();
            ConfigurarEstilosEditoriales();
            ConectarEventos();
            AplicarTemaVisual(_objTemaActual);
            ActualizarBotonesModoVisual(_objControlador.ObjModoActual);
            _objControlador.RegistrarReproductor(objReproductor);
            if (_blnPermitirPreferenciasDisco)
            {
                CargarPreferenciasUsuario();
            }

            InicializarCicloVisual();
        }

        private void MapearBotonesModo()
        {
            _dicBotonesModo[ModoVisualizacion.Combinado] = btnModoCombinado;
            _dicBotonesModo[ModoVisualizacion.Espectro] = btnModoEspectro;
            _dicBotonesModo[ModoVisualizacion.Onda] = btnModoOnda;
            _dicBotonesModo[ModoVisualizacion.Figuras] = btnModoFiguras;
            _dicBotonesModo[ModoVisualizacion.CurvasBezier] = btnModoBezier;
            _dicBotonesModo[ModoVisualizacion.BSpline] = btnModoBSpline;
            _dicBotonesModo[ModoVisualizacion.Wireframe3D] = btnModo3D;
        }

        private void InicializarCicloVisual()
        {
            AsegurarBitmapLienzo();
            _objCronometroFotograma.Restart();
            _objCronometroFps.Restart();
            tmrAnimacion.Tick += AlAvanzarFotograma;
            tmrAnimacion.Start();
        }

        private void AlAvanzarFotograma(object? objRemitente, EventArgs objArgumentos)
        {
            if (_blnRenderizando || IsDisposed)
            {
                return;
            }

            _blnRenderizando = true;
            try
            {
                double dblDelta = Math.Max(0.001, _objCronometroFotograma.Elapsed.TotalSeconds);
                _objCronometroFotograma.Restart();

                _objControlador.ActualizarFotograma(dblDelta);
                DatosAudio objDatos = _objControlador.ObjUltimoSnapshot;
                ActualizarIndicadoresAudio(objDatos);
                RenderizarMiniWidgets(objDatos, dblDelta);
                RenderizarEnBitmap(dblDelta);
                ActualizarMedicionFps();
            }
            finally
            {
                _blnRenderizando = false;
            }
        }

        private void ActualizarMedicionFps()
        {
            _intConteoFotogramas++;
            double dblSegundos = _objCronometroFps.Elapsed.TotalSeconds;
            if (dblSegundos < 0.5)
            {
                return;
            }

            _dblFpsActuales = _intConteoFotogramas / dblSegundos;
            _intConteoFotogramas = 0;
            _objCronometroFps.Restart();
            lblFps.Text = $"FPS: {_dblFpsActuales:F1}";
        }

        private void ActualizarIndicadoresAudio(DatosAudio objDatos)
        {
            if (!_blnArrastrandoProgreso && objDatos.DblDuracionSegundos > 0.0)
            {
                double dblProgreso = Math.Clamp(objDatos.DblPosicionSegundos / objDatos.DblDuracionSegundos, 0.0, 1.0);
                int intValor = (int)Math.Round(dblProgreso * trkProgreso.Maximum);
                trkProgreso.Value = Math.Clamp(intValor, trkProgreso.Minimum, trkProgreso.Maximum);
                lblTiempoActual.Text = ReproductorAudio.FormatearTiempo(objDatos.DblPosicionSegundos);
                lblTiempoTotal.Text = ReproductorAudio.FormatearTiempo(objDatos.DblDuracionSegundos);
            }

            if (objDatos.ObjEstado != EstadoReproduccion.Reproduciendo)
            {
                if (lblNotaDominante.Text != "-- · -- Hz")
                {
                    lblNotaDominante.Text = "-- · -- Hz";
                }
            }
            else if (_objCronometroNota.Elapsed.TotalSeconds >= 0.14)
            {
                _objCronometroNota.Restart();
                string strNota = ConversorNotaMusical.ObtenerNota(objDatos.FltFrecuenciaDominanteHz);
                lblNotaDominante.Text = strNota == "--"
                    ? "-- · -- Hz"
                    : $"{strNota} · {MathF.Round(objDatos.FltFrecuenciaDominanteHz):0} Hz";
            }
        }

        private void RenderizarMiniWidgets(DatosAudio objDatos, double dblTiempoDelta)
        {
            if (picBandasMini.ClientSize.Width > 8 && picBandasMini.ClientSize.Height > 8)
            {
                Bitmap? objBmpBandas = _objIndicadorBandas.Renderizar(
                    picBandasMini.ClientSize.Width,
                    picBandasMini.ClientSize.Height,
                    objDatos,
                    dblTiempoDelta,
                    _objControlador.BlnMovimientoReducido,
                    _objTemaActual.ClrFondoPanel,
                    _objTemaActual.ClrPrimario,
                    _objTemaActual.ClrAcento,
                    _objTemaActual.ClrSecundario,
                    _objTemaActual.ClrTextoSecundario);

                if (picBandasMini.Image != objBmpBandas)
                {
                    picBandasMini.Image = objBmpBandas;
                }

                picBandasMini.Invalidate();
            }

            if (picVinilo.ClientSize.Width > 12 && picVinilo.ClientSize.Height > 12)
            {
                bool blnSonando = objDatos.ObjEstado == EstadoReproduccion.Reproduciendo;
                bool blnTienePista = _objControlador.ObjPistaActual is not null;
                Bitmap? objBmpVinilo = _objRenderizadorVinilo.Renderizar(
                    picVinilo.ClientSize.Width,
                    picVinilo.ClientSize.Height,
                    dblTiempoDelta,
                    blnSonando,
                    blnTienePista,
                    _objTemaActual.ClrFondoPanel,
                    _objTemaActual.ClrTextoPrincipal,
                    _objTemaActual.ClrBorde,
                    _objTemaActual.ClrPrimario,
                    _objTemaActual.ClrFondoControl);

                if (picVinilo.Image != objBmpVinilo)
                {
                    picVinilo.Image = objBmpVinilo;
                }

                picVinilo.Invalidate();
            }
        }

        private void AsegurarBitmapLienzo()
        {
            int intAncho = Math.Max(1, picVisualizador.ClientSize.Width);
            int intAlto = Math.Max(1, picVisualizador.ClientSize.Height);

            if (_objBitmapLienzo is not null && _objBitmapLienzo.Width == intAncho && _objBitmapLienzo.Height == intAlto)
            {
                return;
            }

            Bitmap? objAnterior = _objBitmapLienzo;
            _objBitmapLienzo = new Bitmap(intAncho, intAlto, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            objAnterior?.Dispose();
            _objControlador.RedimensionarLienzo(intAncho, intAlto);
        }

        private void RenderizarEnBitmap(double dblTiempoDelta)
        {
            AsegurarBitmapLienzo();
            if (_objBitmapLienzo is null)
            {
                return;
            }

            _objParametrosRenderizado.IntAncho = _objBitmapLienzo.Width;
            _objParametrosRenderizado.IntAlto = _objBitmapLienzo.Height;
            _objParametrosRenderizado.DblTiempoDelta = dblTiempoDelta;
            _objParametrosRenderizado.ClrColorFondo = _objTemaActual.ClrFondoLienzo;
            _objParametrosRenderizado.ClrColorPrimario = _objTemaActual.ClrPrimario;
            _objParametrosRenderizado.ClrColorSecundario = _objTemaActual.ClrSecundario;
            _objParametrosRenderizado.ClrColorAcento = _objTemaActual.ClrAcento;
            _objParametrosRenderizado.ObjModoVisualizacion = _objControlador.ObjModoActual;
            _objParametrosRenderizado.BlnMovimientoReducido = _objControlador.BlnMovimientoReducido;
            _objParametrosRenderizado.FltSensibilidad = trkSensibilidad.Value / 100f;
            _objParametrosRenderizado.FltEscalaVisual = trkEscala.Value / 100f;
            _objParametrosRenderizado.FltVelocidadAnimacion = trkVelocidad.Value / 100f;
            _objParametrosRenderizado.FltFactorPerspectiva = trkPerspectiva.Value / 100f;
            _objParametrosRenderizado.FltSuavizado = trkSuavizado.Value / 100f;
            _objParametrosRenderizado.BlnEspectroEspejo = chkEspectroEspejo.Checked;
            _objParametrosRenderizado.BlnMostrarCuadricula = chkCuadriculaTecnica.Checked;
            _objParametrosRenderizado.BlnEstelaLuminosa = chkEstelaLuminosa.Checked;
            _objParametrosRenderizado.BlnMostrarPoligonoControl = chkPoligonoControl.Checked;

            try
            {
                using Graphics grpLienzo = Graphics.FromImage(_objBitmapLienzo);
                _objControlador.Renderizar(grpLienzo, _objParametrosRenderizado, _objControlador.BlnEsModo3D);

                if (chkCuadriculaTecnica.Checked)
                {
                    DibujarCuadriculaTecnica(grpLienzo, _objBitmapLienzo.Width, _objBitmapLienzo.Height);
                }

                if (_objControlador.ObjEstadoActual == EstadoReproduccion.SinArchivo)
                {
                    DibujarEstadoVacioLienzo(grpLienzo, _objBitmapLienzo.Width, _objBitmapLienzo.Height);
                }

                if (_blnMostrarHudMatematico)
                {
                    DibujarHudMatematico(grpLienzo, _objControlador.ObjUltimoSnapshot);
                }

                if (_blnMostrarTarjetaCaratula && _objControlador.ObjPistaActual is not null)
                {
                    DibujarTarjetaCaratulaLienzo(grpLienzo, _objBitmapLienzo.Width, _objBitmapLienzo.Height, _objControlador.ObjPistaActual);
                }

                picVisualizador.Invalidate();
            }
            catch (Exception objExcepcion)
            {
                MostrarMensaje("Aviso visual", $"No se pudo actualizar el fotograma: {objExcepcion.Message}");
            }
        }

        private void DibujarCuadriculaTecnica(Graphics grpLienzo, int intAncho, int intAlto)
        {
            if (intAncho < 160 || intAlto < 120)
            {
                return;
            }

            Color clrPunto = Color.FromArgb(48, _objTemaActual.ClrTextoSecundario);
            using SolidBrush objBrochaPunto = new SolidBrush(clrPunto);
            const int intPaso = 32;
            for (int intX = intPaso; intX < intAncho - 12; intX += intPaso)
            {
                for (int intY = intPaso; intY < intAlto - 12; intY += intPaso)
                {
                    grpLienzo.FillRectangle(objBrochaPunto, intX, intY, 1.5f, 1.5f);
                }
            }

            using Pen objLapizMarca = new Pen(Color.FromArgb(55, _objTemaActual.ClrTextoSecundario), 1f);
            for (int intX = intPaso; intX < intAncho - 16; intX += intPaso)
            {
                grpLienzo.DrawLine(objLapizMarca, intX, intAlto - 7, intX, intAlto - 3);
            }
        }

        private void DibujarEstadoVacioLienzo(Graphics grpLienzo, int intAncho, int intAlto)
        {
            if (intAncho < 260 || intAlto < 160)
            {
                return;
            }

            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            int intTarjetaAncho = Math.Min(410, intAncho - 40);
            int intTarjetaAlto = 36;
            Rectangle rectTarjeta = new Rectangle(
                (intAncho - intTarjetaAncho) / 2,
                intAlto - intTarjetaAlto - 16,
                intTarjetaAncho,
                intTarjetaAlto);

            Color clrFondoTarjeta = Color.FromArgb(228, _objTemaActual.ClrFondoPanel);
            DibujarMarcoRedondeado(grpLienzo, rectTarjeta, 18, clrFondoTarjeta, _objTemaActual.ClrBorde, 1f);

            using Font fntSubtitulo = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            using StringFormat objFormato = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            using SolidBrush objBrochaTitulo = new SolidBrush(_objTemaActual.ClrTextoPrincipal);
            grpLienzo.DrawString(
                "Arrastra un archivo MP3 o WAV aquí  ·  Pulsa + o Ctrl+O",
                fntSubtitulo,
                objBrochaTitulo,
                rectTarjeta,
                objFormato);
        }

        private void DibujarHudMatematico(Graphics grpLienzo, DatosAudio objDatos)
        {
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rectHud = new Rectangle(16, 16, 384, 126);
            Color clrFondoHud = Color.FromArgb(232, _objTemaActual.ClrFondoPanel);
            DibujarMarcoRedondeado(grpLienzo, rectHud, 10, clrFondoHud, _objTemaActual.ClrBorde, 1f);

            string strAlgoritmos = _objControlador.ObjModoActual switch
            {
                ModoVisualizacion.Espectro => "FFT · Bresenham · FloodFill · Sutherland-Hodgman",
                ModoVisualizacion.Onda => "DDA · Cohen-Sutherland · Interpolación temporal",
                ModoVisualizacion.Figuras => "Punto Medio (Círculo/Elipse) · Polígonos 2D",
                ModoVisualizacion.CurvasBezier => "Curva Bézier · Transformación 2D · DDA",
                ModoVisualizacion.BSpline => "Curva B-Spline cúbica · Transformación 2D · DDA",
                ModoVisualizacion.Wireframe3D => $"Transformación 3D · Perspectiva · {_objParametrosRenderizado.ObjFigura3D}",
                _ => "Fusión 2D+3D · FFT · DDA · Bresenham · Perspectiva"
            };

            using Font fntHeader = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font fntDatos = new Font("Consolas", 8.0F, FontStyle.Regular);
            using SolidBrush objBrochaPrimario = new SolidBrush(_objTemaActual.ClrPrimario);
            using SolidBrush objBrochaTexto = new SolidBrush(_objTemaActual.ClrTextoPrincipal);
            using SolidBrush objBrochaSec = new SolidBrush(_objTemaActual.ClrTextoSecundario);

            grpLienzo.DrawString($"TELEMETRÍA · {_objControlador.ObjModoActual}", fntHeader, objBrochaPrimario, rectHud.X + 12, rectHud.Y + 10);
            grpLienzo.DrawString(strAlgoritmos, fntDatos, objBrochaSec, rectHud.X + 12, rectHud.Y + 32);
            grpLienzo.DrawString(
                $"RMS: {objDatos.FltNivelRms:F2}   Pico: {objDatos.FltAmplitudPico:F2}   Freq: {objDatos.FltFrecuenciaDominanteHz:0} Hz",
                fntDatos,
                objBrochaTexto,
                rectHud.X + 12,
                rectHud.Y + 56);
            grpLienzo.DrawString(
                $"Bandas G/M/A: {objDatos.FltEnergiaGraves * 100:0}% / {objDatos.FltEnergiaMedios * 100:0}% / {objDatos.FltEnergiaAgudos * 100:0}%",
                fntDatos,
                objBrochaTexto,
                rectHud.X + 12,
                rectHud.Y + 76);
            grpLienzo.DrawString(
                $"Sensib: {trkSensibilidad.Value}%   Barras: {_objParametrosRenderizado.IntCantidadBarras}   Estela: {(chkEstelaLuminosa.Checked ? "ON" : "OFF")}",
                fntDatos,
                objBrochaSec,
                rectHud.X + 12,
                rectHud.Y + 96);
        }

        private void ConfigurarSelectores()
        {
            _blnActualizandoControles = true;
            cmbTemas.DataSource = PaletaEstilos.ObtenerTemasDisponibles().ToList();
            cmbTemas.SelectedIndex = 0;

            cmbBarras.DataSource = new[] { 16, 24, 32, 48 };
            cmbBarras.SelectedItem = 32;
            _objParametrosRenderizado.IntCantidadBarras = 32;

            cmbFigura3D.DataSource = Enum.GetValues<TipoFigura3D>();
            cmbFigura3D.SelectedItem = TipoFigura3D.DobleSolido;
            _blnActualizandoControles = false;
        }

        public void AplicarTemaVisual(TemaVisual objTema)
        {
            _objTemaActual = objTema ?? PaletaEstilos.TemaEditorialClaro;

            BackColor = _objTemaActual.ClrFondoPrincipal;
            pnlTarjetaPrincipal.BackColor = _objTemaActual.ClrFondoPanel;
            tlpTarjeta.BackColor = _objTemaActual.ClrFondoPanel;
            tlpHeader.BackColor = _objTemaActual.ClrFondoPanel;
            tlpModosCentro.BackColor = _objTemaActual.ClrFondoPanel;
            flpModos.BackColor = _objTemaActual.ClrFondoControl;
            flpHeaderDer.BackColor = _objTemaActual.ClrFondoPanel;
            picBandasMini.BackColor = _objTemaActual.ClrFondoPanel;
            pnlSepTop.BackColor = _objTemaActual.ClrFondoPanel;
            pnlCentroGaleria.BackColor = _objTemaActual.ClrFondoPanel;
            pnlUnidadCentral.BackColor = _objTemaActual.ClrFondoPanel;
            picVisualizador.BackColor = _objTemaActual.ClrFondoPanel;
            pnlStudio.BackColor = _objTemaActual.ClrFondoPanel;
            pnlVistaCola.BackColor = _objTemaActual.ClrFondoPanel;
            pnlColaBusqueda.BackColor = _objTemaActual.ClrFondoPanel;
            buscadorCola.ClrFondoPadre = _objTemaActual.ClrFondoPanel;
            buscadorCola.ClrFondoCapsula = _objTemaActual.ClrFondoControl;
            buscadorCola.ClrBorde = _objTemaActual.ClrBorde;
            buscadorCola.ClrFoco = _objTemaActual.ClrPrimario;
            buscadorCola.ClrTexto = _objTemaActual.ClrTextoPrincipal;
            buscadorCola.ClrIcono = _objTemaActual.ClrTextoSecundario;
            pnlVistaEstudio.BackColor = _objTemaActual.ClrFondoPanel;
            lstCola.BackColor = _objTemaActual.ClrFondoPanel;
            pnlSepBot.BackColor = _objTemaActual.ClrFondoPanel;
            tlpDockInferior.BackColor = _objTemaActual.ClrFondoPanel;
            tlpIzqConVinilo.BackColor = _objTemaActual.ClrFondoPanel;
            picVinilo.BackColor = _objTemaActual.ClrFondoPanel;
            tlpInfoIzq.BackColor = _objTemaActual.ClrFondoPanel;
            tlpEstadoContextual.BackColor = _objTemaActual.ClrFondoPanel;
            tlpCentroDock.BackColor = _objTemaActual.ClrFondoPanel;
            tlpTransporte.BackColor = _objTemaActual.ClrFondoPanel;
            flpMultimedia.BackColor = _objTemaActual.ClrFondoPanel;
            tlpProgreso.BackColor = _objTemaActual.ClrFondoPanel;
            tlpDerDock.BackColor = _objTemaActual.ClrFondoPanel;
            flpDerDock.BackColor = _objTemaActual.ClrFondoPanel;

            lblSecPresets.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblSecColor.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblSecDinamica.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblSecGeometria.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblTituloApp.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblNotaDominante.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblFps.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblPista.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblArtista.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblEstado.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblMensajeContextual.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblTiempoActual.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblTiempoTotal.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblVolumen.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblTema.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblBarras.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblFigura3D.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblSensibilidad.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblEscala.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblVelocidad.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblPerspectiva.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblSuavizado.ForeColor = _objTemaActual.ClrTextoSecundario;

            BotonRetro[] arrBotones =
            {
                btnModoCombinado, btnModoEspectro, btnModoOnda, btnModoFiguras,
                btnModoBezier, btnModoBSpline, btnModo3D,
                btnCaptura, btnInfoMath, btnStudio, btnInmersivo,
                btnTabEstudio, btnTabCola, btnAgregarPistas, btnLimpiarCola, btnSoloFavoritos,
                btnPresetEditorial, btnPresetBassClub, btnPresetTecnico, btnPresetNeon,
                btnColorPrimario, btnColorSecundario, btnRestablecerEstudio,
                btnRepetir, btnAnterior, btnDetener, btnReproducir, btnPausar, btnSiguiente, btnAleatorio,
                btnFavorito, btnSilencio, btnAbrir
            };

            foreach (BotonRetro objBoton in arrBotones)
            {
                objBoton.ClrBase = _objTemaActual.ClrFondoControl;
                objBoton.ClrBrillo = _objTemaActual.ClrPrimario;
                objBoton.ClrBorde = _objTemaActual.ClrBorde;
                objBoton.ForeColor = _objTemaActual.ClrTextoPrincipal;
                objBoton.FlatAppearance.BorderColor = _objTemaActual.ClrBorde;
            }

            btnReproducir.BlnEsPrimario = true;
            btnColorPrimario.ClrBorde = _objTemaActual.ClrPrimario;
            btnColorSecundario.ClrBorde = _objTemaActual.ClrSecundario;

            DeslizadorRetro[] arrSliders = { trkProgreso, trkVolumen, trkSensibilidad, trkEscala, trkVelocidad, trkPerspectiva, trkSuavizado };
            foreach (DeslizadorRetro objSlider in arrSliders)
            {
                objSlider.BackColor = _objTemaActual.ClrFondoPanel;
                objSlider.ClrCanal = _objTemaActual.ClrBorde;
                objSlider.ClrRelleno = _objTemaActual.ClrPrimario;
                objSlider.ClrPerilla = _objTemaActual.ClrTextoPrincipal;
            }

            InterruptorMinimalista[] arrSwitches = { chkEspectroEspejo, chkCuadriculaTecnica, chkEstelaLuminosa, chkPoligonoControl, chkMovimientoReducido };
            foreach (InterruptorMinimalista objSwitch in arrSwitches)
            {
                objSwitch.BackColor = _objTemaActual.ClrFondoPanel;
                objSwitch.ForeColor = _objTemaActual.ClrTextoPrincipal;
                objSwitch.ClrPistaInactiva = _objTemaActual.ClrBorde;
                objSwitch.ClrPistaActiva = _objTemaActual.ClrPrimario;
                objSwitch.ClrPerilla = Color.White;
            }

            ComboBox[] arrCombos = { cmbTemas, cmbBarras, cmbFigura3D };
            foreach (ComboBox objCombo in arrCombos)
            {
                objCombo.BackColor = _objTemaActual.ClrFondoControl;
                objCombo.ForeColor = _objTemaActual.ClrTextoPrincipal;
                objCombo.Invalidate();
            }

            flpModos.Invalidate();
            lstCola.Invalidate();
            lblSensibilidad.Invalidate();
            lblEscala.Invalidate();
            lblVelocidad.Invalidate();
            lblPerspectiva.Invalidate();
            lblSuavizado.Invalidate();
            Invalidate();
            pnlTarjetaPrincipal.Invalidate();
            pnlSepTop.Invalidate();
            pnlSepBot.Invalidate();
            pnlStudio.Invalidate();
            pnlUnidadCentral.Invalidate();
            picVisualizador.Invalidate();
        }

        private void ConfigurarAyudasContextuales()
        {
            tipAyuda.AutoPopDelay = 4500;
            tipAyuda.InitialDelay = 650;
            tipAyuda.ReshowDelay = 300;
            tipAyuda.ShowAlways = false;

            tipAyuda.SetToolTip(btnAbrir, "Abrir o agregar archivos MP3/WAV (Ctrl+O)");
            tipAyuda.SetToolTip(btnAnterior, "Pista anterior");
            tipAyuda.SetToolTip(btnReproducir, "Reproducir (Espacio)");
            tipAyuda.SetToolTip(btnPausar, "Pausar (Espacio)");
            tipAyuda.SetToolTip(btnDetener, "Detener (Ctrl+S)");
            tipAyuda.SetToolTip(btnSiguiente, "Siguiente pista");
            tipAyuda.SetToolTip(btnSilencio, "Silenciar (M)");
            tipAyuda.SetToolTip(trkVolumen, "Ajustar volumen (Flecha Arriba / Abajo)");
            tipAyuda.SetToolTip(trkProgreso, "Navegar en la pista (Flecha Izquierda / Derecha)");
            tipAyuda.SetToolTip(btnStudio, "Abrir o cerrar Estudio y Mi lista (P)");
            tipAyuda.SetToolTip(btnInfoMath, "Mostrar telemetría matemática (I)");
            tipAyuda.SetToolTip(btnCaptura, "Guardar captura del visualizador como PNG (Ctrl+E)");
            tipAyuda.SetToolTip(btnInmersivo, "Modo inmersivo a pantalla completa (F11)");
            tipAyuda.SetToolTip(btnPresetEditorial, "Preset Editorial Minimalista");
            tipAyuda.SetToolTip(btnPresetBassClub, "Preset Bass Club (alta energía)");
            tipAyuda.SetToolTip(btnPresetTecnico, "Preset Estudio Técnico");
            tipAyuda.SetToolTip(btnPresetNeon, "Preset Noche Neón");
            tipAyuda.SetToolTip(buscadorCola, "Filtrar pistas de Mi lista");
            tipAyuda.SetToolTip(btnSoloFavoritos, "Mostrar solo pistas favoritas");
            tipAyuda.SetToolTip(btnAleatorio, "Reproducción aleatoria (S)");
            tipAyuda.SetToolTip(btnFavorito, "Marcar o quitar pista favorita (F)");
            tipAyuda.SetToolTip(trkSensibilidad, "Ajustar sensibilidad de reacción al audio");
            tipAyuda.SetToolTip(trkEscala, "Ajustar escala general de figuras 2D, 3D y curvas");
            tipAyuda.SetToolTip(trkVelocidad, "Ajustar velocidad de rotación y animación");
            tipAyuda.SetToolTip(trkPerspectiva, "Ajustar profundidad de perspectiva 3D");
            tipAyuda.SetToolTip(trkSuavizado, "Ajustar fluidez de ondas y espectro");
            tipAyuda.SetToolTip(cmbBarras, "Cantidad de barras del espectro FFT");
            tipAyuda.SetToolTip(cmbFigura3D, "Seleccionar modelo geométrico 3D Wireframe");
            tipAyuda.SetToolTip(btnRepetir, "Activar repetición de pista o lista (L)");
            tipAyuda.SetToolTip(chkEspectroEspejo, "Alternar espectro simétrico centrado o clásico");
            tipAyuda.SetToolTip(chkCuadriculaTecnica, "Mostrar retícula técnica de precisión en el lienzo");
            tipAyuda.SetToolTip(chkEstelaLuminosa, "Activar estela luminosa fluida en animaciones");
            tipAyuda.SetToolTip(chkPoligonoControl, "Mostrar nodos y polígono de control en curvas");
            tipAyuda.SetToolTip(chkMovimientoReducido, "Reduce la intensidad de las animaciones");
            tipAyuda.SetToolTip(btnRestablecerEstudio, "Volver a los valores recomendados");

            btnAbrir.AccessibleName = "Abrir archivo de audio";
            btnRepetir.AccessibleName = "Repetir reproducción";
            btnAleatorio.AccessibleName = "Reproducción aleatoria";
            btnFavorito.AccessibleName = "Marcar pista como favorita";
            btnAnterior.AccessibleName = "Pista anterior";
            btnReproducir.AccessibleName = "Reproducir música";
            btnPausar.AccessibleName = "Pausar música";
            btnDetener.AccessibleName = "Detener música";
            btnSiguiente.AccessibleName = "Pista siguiente";
            btnSilencio.AccessibleName = "Alternar silencio";
            trkVolumen.AccessibleName = "Control de volumen";
            trkProgreso.AccessibleName = "Barra de progreso de la canción";
            btnStudio.AccessibleName = "Panel Estudio y Mi lista";
            btnTabCola.AccessibleName = "Pestaña mi lista";
            btnTabEstudio.AccessibleName = "Pestaña estudio visual";
            btnCaptura.AccessibleName = "Exportar captura PNG";
            btnInfoMath.AccessibleName = "Telemetría matemática";
            btnInmersivo.AccessibleName = "Modo inmersivo";
            btnPresetEditorial.AccessibleName = "Preset Editorial";
            btnPresetBassClub.AccessibleName = "Preset Bass Club";
            btnPresetTecnico.AccessibleName = "Preset Estudio Técnico";
            btnPresetNeon.AccessibleName = "Preset Noche Neón";
            buscadorCola.AccessibleName = "Buscar en mi lista";
            btnSoloFavoritos.AccessibleName = "Filtrar solo favoritos";
            cmbTemas.AccessibleName = "Selector de tema de color";
            btnColorPrimario.AccessibleName = "Color primario personalizado";
            btnColorSecundario.AccessibleName = "Color secundario personalizado";
            trkSensibilidad.AccessibleName = "Sensibilidad visual al audio";
            trkEscala.AccessibleName = "Escala visual de figuras";
            trkVelocidad.AccessibleName = "Velocidad de animación";
            trkPerspectiva.AccessibleName = "Profundidad de perspectiva 3D";
            trkSuavizado.AccessibleName = "Fluidez y suavizado visual";
            cmbBarras.AccessibleName = "Cantidad de barras del espectro";
            cmbFigura3D.AccessibleName = "Selector de figura 3D";
            chkEspectroEspejo.AccessibleName = "Espectro simétrico";
            chkCuadriculaTecnica.AccessibleName = "Mostrar cuadrícula técnica";
            chkEstelaLuminosa.AccessibleName = "Estela luminosa";
            chkPoligonoControl.AccessibleName = "Mostrar polígono de control";
            chkMovimientoReducido.AccessibleName = "Modo de movimiento reducido";
            btnRestablecerEstudio.AccessibleName = "Restablecer ajustes de estudio";
            btnAgregarPistas.AccessibleName = "Agregar pistas a la cola";
            btnLimpiarCola.AccessibleName = "Limpiar cola de reproducción";
            picVisualizador.AccessibleName = "Lienzo de visualización musical";
            lblEstado.AccessibleName = "Estado actual del reproductor";
            lblPista.AccessibleName = "Nombre de la pista cargada";
            lblArtista.AccessibleName = "Artista y álbum de la pista";
            picVinilo.AccessibleName = "Carátula y vinilo de la pista";
            lblNotaDominante.AccessibleName = "Nota dominante";
            tipAyuda.SetToolTip(picVinilo, "Clic para mostrar u ocultar la carátula ampliada en el lienzo");

            foreach ((ModoVisualizacion objModo, BotonRetro btnModo) in _dicBotonesModo)
            {
                btnModo.AccessibleName = $"Modo visual {objModo}";
                tipAyuda.SetToolTip(btnModo, $"Cambiar a {objModo} sin interrumpir la música");
            }
        }

        private void ConfigurarAccesibilidadYFoco()
        {
            trkProgreso.TabIndex = 0;
            btnAbrir.TabIndex = 1;
            btnReproducir.TabIndex = 2;
            btnPausar.TabIndex = 3;
            btnDetener.TabIndex = 4;
            btnSilencio.TabIndex = 5;
            trkVolumen.TabIndex = 6;
            cmbTemas.TabIndex = 7;
            chkMovimientoReducido.TabIndex = 8;

            foreach (BotonRetro objBoton in _dicBotonesModo.Values)
            {
                objBoton.TabStop = true;
            }
        }

        private void ConectarEventos()
        {
            btnAbrir.Click += (_, _) => AbrirDialogoArchivo();
            picVinilo.Click += (_, _) =>
            {
                if (_objControlador.ObjPistaActual is null)
                {
                    AbrirDialogoArchivo();
                    return;
                }

                _blnMostrarTarjetaCaratula = !_blnMostrarTarjetaCaratula;
                RenderizarEnBitmap(1.0 / 60.0);
            };
            btnRepetir.Click += (_, _) => AlternarRepetir();
            btnAleatorio.Click += (_, _) => AlternarAleatorio();
            btnFavorito.Click += (_, _) => AlternarFavoritoActual();
            btnAnterior.Click += (_, _) => ReproducirPistaAnterior();
            btnReproducir.Click += (_, _) => _objControlador.Reproducir();
            btnPausar.Click += (_, _) => _objControlador.Pausar();
            btnDetener.Click += (_, _) => _objControlador.Detener();
            btnSiguiente.Click += (_, _) => ReproducirPistaSiguiente();
            btnSilencio.Click += (_, _) =>
            {
                bool blnSilenciado = _objControlador.AlternarSilencio();
                ActualizarUiVolumen(blnSilenciado);
            };

            btnCaptura.Click += (_, _) => ExportarCapturaPng();
            btnInfoMath.Click += (_, _) => AlternarHudMatematico();
            btnStudio.Click += (_, _) => AlternarPanelStudio();
            btnInmersivo.Click += (_, _) => AlternarModoInmersivo();

            btnPresetEditorial.Click += (_, _) => AplicarPreset("Editorial");
            btnPresetBassClub.Click += (_, _) => AplicarPreset("Bass Club");
            btnPresetTecnico.Click += (_, _) => AplicarPreset("Técnico");
            btnPresetNeon.Click += (_, _) => AplicarPreset("Noche Neón");

            btnTabEstudio.Click += (_, _) => MostrarPestanaStudio(true);
            btnTabCola.Click += (_, _) => MostrarPestanaStudio(false);

            foreach ((ModoVisualizacion objModo, BotonRetro btnModo) in _dicBotonesModo)
            {
                ModoVisualizacion objModoLocal = objModo;
                btnModo.Click += (_, _) => SeleccionarModoVisualizacion(objModoLocal);
            }

            void AlCambiarVolumen(object? _, EventArgs __)
            {
                if (_blnActualizandoControles)
                {
                    return;
                }

                float fltVol = trkVolumen.Value / 100f;
                _objControlador.EstablecerVolumen(fltVol);
                ActualizarUiVolumen(_objControlador.BlnSilenciado);
                lblVolumen.Refresh();
            }

            trkVolumen.Scroll += AlCambiarVolumen;
            trkVolumen.ValueChanged += AlCambiarVolumen;

            trkProgreso.MouseDown += (_, _) =>
            {
                _blnArrastrandoProgreso = true;
                tipAyuda.Hide(this);
            };
            trkProgreso.Scroll += (_, _) =>
            {
                if (_blnArrastrandoProgreso && _objControlador.ObjUltimoSnapshot.DblDuracionSegundos > 0.0)
                {
                    double dblSeg = (trkProgreso.Value / (double)Math.Max(1, trkProgreso.Maximum)) * _objControlador.ObjUltimoSnapshot.DblDuracionSegundos;
                    lblTiempoActual.Text = ReproductorAudio.FormatearTiempo(dblSeg);
                    lblTiempoActual.Refresh();
                }
            };
            trkProgreso.MouseUp += (_, _) =>
            {
                _blnArrastrandoProgreso = false;
                AplicarBusquedaDesdeBarra();
            };
            trkProgreso.MouseMove += (_, objMouse) => ActualizarTooltipProgreso(objMouse.X);
            trkProgreso.KeyUp += (_, _) => AplicarBusquedaDesdeBarra();

            cmbTemas.SelectedIndexChanged += (_, _) =>
            {
                if (!_blnActualizandoControles && cmbTemas.SelectedItem is TemaVisual objTema)
                {
                    AplicarTemaVisual(objTema);
                    MostrarMensaje("Tema", objTema.StrNombre);
                }
            };

            btnColorPrimario.Click += (_, _) => ElegirColorPersonalizado(true);
            btnColorSecundario.Click += (_, _) => ElegirColorPersonalizado(false);

            void AlCambiarSliderEstudio(object? _, EventArgs __)
            {
                lblSensibilidad.Text = $"Sensibilidad: {trkSensibilidad.Value}%";
                lblEscala.Text = $"Escala figuras: {trkEscala.Value}%";
                lblVelocidad.Text = $"Velocidad: {trkVelocidad.Value}%";
                lblPerspectiva.Text = $"Perspectiva 3D: {trkPerspectiva.Value}%";
                lblSuavizado.Text = $"Fluidez: {trkSuavizado.Value}%";

                lblSensibilidad.Refresh();
                lblEscala.Refresh();
                lblVelocidad.Refresh();
                lblPerspectiva.Refresh();
                lblSuavizado.Refresh();

                if (!_blnActualizandoControles)
                {
                    RenderizarEnBitmap(1.0 / 60.0);
                }
            }

            trkSensibilidad.MouseDown += (_, _) => tipAyuda.Hide(this);
            trkEscala.MouseDown += (_, _) => tipAyuda.Hide(this);
            trkVelocidad.MouseDown += (_, _) => tipAyuda.Hide(this);
            trkPerspectiva.MouseDown += (_, _) => tipAyuda.Hide(this);
            trkSuavizado.MouseDown += (_, _) => tipAyuda.Hide(this);

            trkSensibilidad.Scroll += AlCambiarSliderEstudio;
            trkSensibilidad.ValueChanged += AlCambiarSliderEstudio;
            trkEscala.Scroll += AlCambiarSliderEstudio;
            trkEscala.ValueChanged += AlCambiarSliderEstudio;
            trkVelocidad.Scroll += AlCambiarSliderEstudio;
            trkVelocidad.ValueChanged += AlCambiarSliderEstudio;
            trkPerspectiva.Scroll += AlCambiarSliderEstudio;
            trkPerspectiva.ValueChanged += AlCambiarSliderEstudio;
            trkSuavizado.Scroll += AlCambiarSliderEstudio;
            trkSuavizado.ValueChanged += AlCambiarSliderEstudio;

            cmbBarras.SelectedIndexChanged += (_, _) =>
            {
                if (!_blnActualizandoControles && cmbBarras.SelectedItem is int intBarras)
                {
                    _objParametrosRenderizado.IntCantidadBarras = intBarras;
                    RenderizarEnBitmap(1.0 / 60.0);
                }
            };

            cmbFigura3D.SelectedIndexChanged += (_, _) =>
            {
                if (!_blnActualizandoControles && cmbFigura3D.SelectedItem is TipoFigura3D objFigura)
                {
                    _objParametrosRenderizado.ObjFigura3D = objFigura;
                    if (_objControlador.ObjModoActual != ModoVisualizacion.Wireframe3D &&
                        _objControlador.ObjModoActual != ModoVisualizacion.Combinado)
                    {
                        SeleccionarModoVisualizacion(ModoVisualizacion.Wireframe3D);
                    }

                    RenderizarEnBitmap(1.0 / 60.0);
                }
            };

            chkEspectroEspejo.CheckedChanged += (_, _) => RenderizarEnBitmap(1.0 / 60.0);
            chkCuadriculaTecnica.CheckedChanged += (_, _) => RenderizarEnBitmap(1.0 / 60.0);
            chkEstelaLuminosa.CheckedChanged += (_, _) => RenderizarEnBitmap(1.0 / 60.0);
            chkPoligonoControl.CheckedChanged += (_, _) => RenderizarEnBitmap(1.0 / 60.0);
            chkMovimientoReducido.CheckedChanged += (_, _) =>
            {
                bool blnReducido = chkMovimientoReducido.Checked;
                _objControlador.CambiarMovimientoReducido(blnReducido);
                tmrAnimacion.Interval = blnReducido ? 33 : 16;
                RenderizarEnBitmap(1.0 / 60.0);
            };
            btnRestablecerEstudio.Click += (_, _) => RestablecerAjustesEstudio();

            btnAgregarPistas.Click += (_, _) => AgregarPistasDialogo();
            btnLimpiarCola.Click += (_, _) => LimpiarColaPistas();
            buscadorCola.TextoCambiado += (_, _) => RefrescarVistaCola();
            btnSoloFavoritos.Click += (_, _) =>
            {
                _blnSoloFavoritos = !_blnSoloFavoritos;
                btnSoloFavoritos.BlnActivo = _blnSoloFavoritos;
                RefrescarVistaCola();
            };
            lstCola.DoubleClick += (_, _) => ReproducirIndiceVisibleCola(lstCola.SelectedIndex);
            lstCola.KeyDown += (_, objKey) =>
            {
                if (objKey.KeyCode == Keys.Delete)
                {
                    QuitarIndiceVisibleCola(lstCola.SelectedIndex);
                }
            };
            mniReproducirCola.Click += (_, _) => ReproducirIndiceVisibleCola(lstCola.SelectedIndex);
            mniFavoritoCola.Click += (_, _) => AlternarFavoritoIndiceVisibleCola(lstCola.SelectedIndex);
            mniQuitarCola.Click += (_, _) => QuitarIndiceVisibleCola(lstCola.SelectedIndex);
            FormClosing += (_, _) => GuardarPreferenciasUsuario();

            picVisualizador.DoubleClick += (_, _) => AlternarModoInmersivo();
            picVisualizador.Paint += PintarLienzoVisualizador;
            picVisualizador.SizeChanged += (_, _) =>
            {
                AsegurarBitmapLienzo();
                RenderizarEnBitmap(1.0 / 60.0);
            };
            DragEnter += AlEntrarArrastre;
            DragDrop += AlSoltarArchivo;
        }

        private void PintarLienzoVisualizador(object? objRemitente, PaintEventArgs objArgs)
        {
            Graphics grp = objArgs.Graphics;
            grp.SmoothingMode = SmoothingMode.AntiAlias;
            grp.Clear(_objTemaActual.ClrFondoPanel);

            Rectangle rect = picVisualizador.ClientRectangle;
            if (rect.Width <= 4 || rect.Height <= 4)
            {
                return;
            }

            int intRadio = _blnModoInmersivo ? 0 : 14;
            if (intRadio > 0)
            {
                RectangleF rectF = new RectangleF(0, 0, rect.Width - 1, rect.Height - 1);
                using GraphicsPath objRuta = CrearRutaRedondeada(rectF, intRadio);
                Region? objPrevClip = grp.Clip;
                grp.SetClip(objRuta);
                if (_objBitmapLienzo is not null)
                {
                    grp.InterpolationMode = InterpolationMode.NearestNeighbor;
                    grp.DrawImage(_objBitmapLienzo, rect);
                }
                else
                {
                    grp.Clear(_objTemaActual.ClrFondoLienzo);
                }

                grp.Clip = objPrevClip;
                using Pen objLapizMarco = new Pen(_objTemaActual.ClrBorde, 1f);
                grp.DrawPath(objLapizMarco, objRuta);
            }
            else if (_objBitmapLienzo is not null)
            {
                grp.InterpolationMode = InterpolationMode.NearestNeighbor;
                grp.DrawImage(_objBitmapLienzo, rect);
            }
        }

        private void MostrarPestanaStudio(bool blnEstudio)
        {
            pnlVistaEstudio.Visible = blnEstudio;
            pnlVistaCola.Visible = !blnEstudio;
            btnTabEstudio.BlnActivo = blnEstudio;
            btnTabCola.BlnActivo = !blnEstudio;
        }

        public void AlternarPanelStudio()
        {
            _blnPanelStudioAbierto = !_blnPanelStudioAbierto;
            pnlStudio.Visible = _blnPanelStudioAbierto;
            btnStudio.BlnActivo = _blnPanelStudioAbierto;
            AsegurarBitmapLienzo();
        }

        private void RestablecerAjustesEstudio()
        {
            _blnActualizandoControles = true;
            cmbTemas.SelectedIndex = 0;
            trkSensibilidad.Value = 125;
            trkEscala.Value = 100;
            trkVelocidad.Value = 100;
            trkPerspectiva.Value = 120;
            trkSuavizado.Value = 55;
            cmbBarras.SelectedItem = 32;
            cmbFigura3D.SelectedItem = TipoFigura3D.DobleSolido;
            chkEspectroEspejo.Checked = true;
            chkCuadriculaTecnica.Checked = true;
            chkPoligonoControl.Checked = true;
            chkEstelaLuminosa.Checked = false;
            chkMovimientoReducido.Checked = false;
            _blnActualizandoControles = false;

            lblSensibilidad.Text = "Sensibilidad: 125%";
            lblEscala.Text = "Escala figuras: 100%";
            lblVelocidad.Text = "Velocidad: 100%";
            lblPerspectiva.Text = "Perspectiva 3D: 120%";
            lblSuavizado.Text = "Fluidez: 55%";
            _objParametrosRenderizado.IntCantidadBarras = 32;
            _objParametrosRenderizado.ObjFigura3D = TipoFigura3D.DobleSolido;
            _objControlador.CambiarMovimientoReducido(false);
            tmrAnimacion.Interval = 16;
            AplicarTemaVisual(PaletaEstilos.TemaEditorialClaro);
            RenderizarEnBitmap(1.0 / 60.0);
        }

        private void ElegirColorPersonalizado(bool blnEsPrimario)
        {
            using ColorDialog objDialogo = new ColorDialog
            {
                Color = blnEsPrimario ? _objTemaActual.ClrPrimario : _objTemaActual.ClrSecundario,
                FullOpen = true
            };

            if (objDialogo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            TemaVisual objTemaPersonalizado = new TemaVisual
            {
                StrNombre = "Personalizado",
                ClrFondoPrincipal = _objTemaActual.ClrFondoPrincipal,
                ClrFondoPanel = _objTemaActual.ClrFondoPanel,
                ClrFondoLienzo = _objTemaActual.ClrFondoLienzo,
                ClrFondoControl = _objTemaActual.ClrFondoControl,
                ClrTextoPrincipal = _objTemaActual.ClrTextoPrincipal,
                ClrTextoSecundario = _objTemaActual.ClrTextoSecundario,
                ClrPrimario = blnEsPrimario ? objDialogo.Color : _objTemaActual.ClrPrimario,
                ClrSecundario = blnEsPrimario ? _objTemaActual.ClrSecundario : objDialogo.Color,
                ClrAcento = _objTemaActual.ClrAcento,
                ClrBorde = _objTemaActual.ClrBorde,
                ClrError = _objTemaActual.ClrError,
                ClrExito = _objTemaActual.ClrExito
            };

            AplicarTemaVisual(objTemaPersonalizado);
        }

        private void AlEntrarArrastre(object? objRemitente, DragEventArgs objArgumentos)
        {
            if (objArgumentos.Data?.GetDataPresent(DataFormats.FileDrop) == true &&
                objArgumentos.Data.GetData(DataFormats.FileDrop) is string[] arrArchivos &&
                arrArchivos.Length > 0 &&
                (Directory.Exists(arrArchivos[0]) || ReproductorAudio.EsExtensionSoportada(arrArchivos[0])))
            {
                objArgumentos.Effect = DragDropEffects.Copy;
            }
            else
            {
                objArgumentos.Effect = DragDropEffects.None;
            }
        }

        private void AlSoltarArchivo(object? objRemitente, DragEventArgs objArgumentos)
        {
            if (objArgumentos.Data?.GetData(DataFormats.FileDrop) is string[] arrArchivos)
            {
                ProcesarArchivosArrastrados(arrArchivos);
            }
        }

        public bool ProcesarArchivosArrastrados(string[]? arrArchivos)
        {
            if (arrArchivos is null || arrArchivos.Length == 0)
            {
                return false;
            }

            List<string> lstValidos = new List<string>();
            foreach (string strRuta in arrArchivos)
            {
                if (string.IsNullOrWhiteSpace(strRuta))
                {
                    continue;
                }

                if (Directory.Exists(strRuta))
                {
                    try
                    {
                        foreach (string strArchivo in Directory.EnumerateFiles(strRuta, "*.*", SearchOption.AllDirectories))
                        {
                            if (ReproductorAudio.EsExtensionSoportada(strArchivo))
                            {
                                lstValidos.Add(strArchivo);
                            }
                        }
                    }
                    catch
                    {
                    }
                }
                else if (ReproductorAudio.EsExtensionSoportada(strRuta))
                {
                    lstValidos.Add(strRuta);
                }
            }

            if (lstValidos.Count == 0)
            {
                return false;
            }

            int intIndiceInicial = _lstColaPistas.Count;
            AgregarRutasACola(lstValidos);
            _intIndiceColaActual = Math.Min(intIndiceInicial, Math.Max(0, _lstColaPistas.Count - 1));
            ActualizarBotonesCola();
            RefrescarVistaCola();
            return _objControlador.CargarArchivo(lstValidos[0]);
        }

        private void AgregarRutasACola(IEnumerable<string> colRutas)
        {
            foreach (string strRuta in colRutas)
            {
                if (!string.IsNullOrWhiteSpace(strRuta) && !_lstColaPistas.Contains(strRuta, StringComparer.OrdinalIgnoreCase))
                {
                    _lstColaPistas.Add(strRuta);
                }
            }

            RefrescarVistaCola();
            ActualizarBotonesCola();
        }

        private void RefrescarVistaCola()
        {
            string strFiltro = buscadorCola.TextoBusqueda.Trim();
            _lstIndicesFiltrados.Clear();
            lstCola.BeginUpdate();
            lstCola.Items.Clear();

            for (int intI = 0; intI < _lstColaPistas.Count; intI++)
            {
                string strRuta = _lstColaPistas[intI];
                if (_blnSoloFavoritos && !_setFavoritos.Contains(strRuta))
                {
                    continue;
                }

                string strNombre = Path.GetFileNameWithoutExtension(strRuta);
                if (!string.IsNullOrEmpty(strFiltro) &&
                    !strNombre.Contains(strFiltro, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                _lstIndicesFiltrados.Add(intI);
                lstCola.Items.Add(strNombre);
            }

            lstCola.EndUpdate();
        }

        private void AgregarPistasDialogo()
        {
            using OpenFileDialog objDialogo = new OpenFileDialog
            {
                Title = "Agregar pistas a Mi lista (MP3 o WAV)",
                Filter = ConstantesAudioVision.StrFiltroArchivosAudio,
                CheckFileExists = true,
                Multiselect = true
            };

            if (objDialogo.ShowDialog(this) != DialogResult.OK || objDialogo.FileNames.Length == 0)
            {
                return;
            }

            bool blnEstabaVacia = _lstColaPistas.Count == 0 && _objControlador.ObjPistaActual is null;
            AgregarRutasACola(objDialogo.FileNames);
            if (blnEstabaVacia && _lstColaPistas.Count > 0)
            {
                ReproducirDesdeCola(0);
            }
        }

        private void LimpiarColaPistas()
        {
            _lstColaPistas.Clear();
            _lstIndicesFiltrados.Clear();
            buscadorCola.TextoBusqueda = string.Empty;
            lstCola.Items.Clear();
            _intIndiceColaActual = -1;
            ActualizarBotonesCola();
            ActualizarEstadoFavoritoActual();
        }

        private void ReproducirIndiceVisibleCola(int intIndiceVisible)
        {
            if (intIndiceVisible >= 0 && intIndiceVisible < _lstIndicesFiltrados.Count)
            {
                ReproducirDesdeCola(_lstIndicesFiltrados[intIndiceVisible]);
            }
        }

        private void AlternarFavoritoIndiceVisibleCola(int intIndiceVisible)
        {
            if (intIndiceVisible < 0 || intIndiceVisible >= _lstIndicesFiltrados.Count)
            {
                return;
            }

            string strRuta = _lstColaPistas[_lstIndicesFiltrados[intIndiceVisible]];
            if (!_setFavoritos.Add(strRuta))
            {
                _setFavoritos.Remove(strRuta);
            }

            RefrescarVistaCola();
            ActualizarEstadoFavoritoActual();
        }

        private void QuitarIndiceVisibleCola(int intIndiceVisible)
        {
            if (intIndiceVisible < 0 || intIndiceVisible >= _lstIndicesFiltrados.Count)
            {
                return;
            }

            int intIndiceReal = _lstIndicesFiltrados[intIndiceVisible];
            _lstColaPistas.RemoveAt(intIndiceReal);
            if (_intIndiceColaActual == intIndiceReal)
            {
                _intIndiceColaActual = -1;
            }
            else if (_intIndiceColaActual > intIndiceReal)
            {
                _intIndiceColaActual--;
            }

            RefrescarVistaCola();
            ActualizarBotonesCola();
        }

        private void ReproducirDesdeCola(int intIndice)
        {
            if (intIndice < 0 || intIndice >= _lstColaPistas.Count)
            {
                return;
            }

            _intIndiceColaActual = intIndice;
            int intVisible = _lstIndicesFiltrados.IndexOf(intIndice);
            if (intVisible >= 0 && intVisible < lstCola.Items.Count)
            {
                lstCola.SelectedIndex = intVisible;
            }

            if (_objControlador.CargarArchivo(_lstColaPistas[intIndice]))
            {
                _objControlador.Reproducir();
            }

            ActualizarBotonesCola();
            ActualizarEstadoFavoritoActual();
        }

        private void ReproducirPistaAnterior()
        {
            if (_intIndiceColaActual > 0)
            {
                ReproducirDesdeCola(_intIndiceColaActual - 1);
            }
        }

        private void ReproducirPistaSiguiente()
        {
            if (_lstColaPistas.Count == 0)
            {
                return;
            }

            if (_blnAleatorioActivo && _lstColaPistas.Count > 1)
            {
                int intNuevo;
                do
                {
                    intNuevo = _objAleatorio.Next(_lstColaPistas.Count);
                } while (intNuevo == _intIndiceColaActual);

                ReproducirDesdeCola(intNuevo);
                return;
            }

            if (_intIndiceColaActual + 1 < _lstColaPistas.Count)
            {
                ReproducirDesdeCola(_intIndiceColaActual + 1);
            }
        }

        private void ActualizarBotonesCola()
        {
            btnAnterior.Enabled = _intIndiceColaActual > 0;
            btnSiguiente.Enabled = (_blnAleatorioActivo && _lstColaPistas.Count > 1) ||
                                   (_intIndiceColaActual >= 0 && (_intIndiceColaActual + 1) < _lstColaPistas.Count);
        }

        protected override bool ProcessCmdKey(ref Message objMensaje, Keys objTeclas)
        {
            if (EstaEnControlDeEdicion())
            {
                return base.ProcessCmdKey(ref objMensaje, objTeclas);
            }

            if (ProcesarAtajoTeclado(objTeclas))
            {
                return true;
            }

            return base.ProcessCmdKey(ref objMensaje, objTeclas);
        }

        private bool EstaEnControlDeEdicion()
        {
            Control? objActivo = ActiveControl;
            if (objActivo is TextBoxBase || objActivo is BuscadorCapsula)
            {
                return true;
            }

            if (objActivo is ComboBox objCombo && objCombo.DroppedDown)
            {
                return true;
            }

            return false;
        }

        public bool ProcesarAtajoTeclado(Keys objTeclas)
        {
            if (objTeclas == (Keys.Control | Keys.O))
            {
                AbrirDialogoArchivo();
                return true;
            }

            if (objTeclas == (Keys.Control | Keys.S))
            {
                _objControlador.Detener();
                return true;
            }

            if (objTeclas == Keys.Space && ActiveControl is not Button && ActiveControl is not CheckBox)
            {
                _objControlador.AlternarReproduccionPausa();
                return true;
            }

            if (objTeclas == Keys.M)
            {
                bool blnSilenciado = _objControlador.AlternarSilencio();
                ActualizarUiVolumen(blnSilenciado);
                return true;
            }

            if (objTeclas == Keys.I)
            {
                AlternarHudMatematico();
                return true;
            }

            if (objTeclas == Keys.P)
            {
                AlternarPanelStudio();
                return true;
            }

            if (objTeclas == Keys.L)
            {
                AlternarRepetir();
                return true;
            }

            if (objTeclas == Keys.S)
            {
                AlternarAleatorio();
                return true;
            }

            if (objTeclas == Keys.F)
            {
                AlternarFavoritoActual();
                return true;
            }

            if (objTeclas == (Keys.Control | Keys.E))
            {
                ExportarCapturaPng();
                return true;
            }

            if (objTeclas == Keys.F11 || (objTeclas == Keys.Escape && _blnModoInmersivo))
            {
                AlternarModoInmersivo();
                return true;
            }

            if (ActiveControl is not TrackBar)
            {
                if (objTeclas == Keys.Up)
                {
                    _objControlador.AjustarVolumen(0.05f);
                    ActualizarUiVolumen(_objControlador.BlnSilenciado);
                    return true;
                }

                if (objTeclas == Keys.Down)
                {
                    _objControlador.AjustarVolumen(-0.05f);
                    ActualizarUiVolumen(_objControlador.BlnSilenciado);
                    return true;
                }

                if (objTeclas == Keys.Right)
                {
                    _objControlador.AvanzarSegundos(5.0);
                    return true;
                }

                if (objTeclas == Keys.Left)
                {
                    _objControlador.AvanzarSegundos(-5.0);
                    return true;
                }
            }

            ModoVisualizacion? objModoSeleccionado = objTeclas switch
            {
                Keys.D1 or Keys.NumPad1 => ModoVisualizacion.Espectro,
                Keys.D2 or Keys.NumPad2 => ModoVisualizacion.Onda,
                Keys.D3 or Keys.NumPad3 => ModoVisualizacion.Figuras,
                Keys.D4 or Keys.NumPad4 => ModoVisualizacion.CurvasBezier,
                Keys.D5 or Keys.NumPad5 => ModoVisualizacion.BSpline,
                Keys.D6 or Keys.NumPad6 => ModoVisualizacion.Wireframe3D,
                Keys.D7 or Keys.NumPad7 => ModoVisualizacion.Combinado,
                _ => null
            };

            if (objModoSeleccionado.HasValue)
            {
                SeleccionarModoVisualizacion(objModoSeleccionado.Value);
                return true;
            }

            return false;
        }

        public void SeleccionarModoVisualizacion(ModoVisualizacion objModo)
        {
            _objControlador.CambiarModoVisualizacion(objModo);
            ActualizarBotonesModoVisual(objModo);
        }

        private void ActualizarBotonesModoVisual(ModoVisualizacion objModoActivo)
        {
            foreach ((ModoVisualizacion objModo, BotonRetro btnModo) in _dicBotonesModo)
            {
                btnModo.BlnActivo = objModo == objModoActivo;
            }
        }

        public void AlternarHudMatematico()
        {
            _blnMostrarHudMatematico = !_blnMostrarHudMatematico;
            btnInfoMath.BlnActivo = _blnMostrarHudMatematico;
            SolicitarRedibujado();
        }

        private void AlternarRepetir()
        {
            _blnRepetirActivo = !_blnRepetirActivo;
            btnRepetir.BlnActivo = _blnRepetirActivo;
            MostrarMensaje("Repetición", _blnRepetirActivo ? "Repetición activada." : "Repetición desactivada.");
        }

        private void AlternarAleatorio()
        {
            _blnAleatorioActivo = !_blnAleatorioActivo;
            btnAleatorio.BlnActivo = _blnAleatorioActivo;
            ActualizarBotonesCola();
            MostrarMensaje("Aleatorio", _blnAleatorioActivo ? "Orden aleatorio activado." : "Orden secuencial restaurado.");
        }

        private string? ObtenerRutaPistaActual()
        {
            if (_objControlador.ObjPistaActual is not null && !string.IsNullOrWhiteSpace(_objControlador.ObjPistaActual.StrRutaArchivo))
            {
                return _objControlador.ObjPistaActual.StrRutaArchivo;
            }

            if (_intIndiceColaActual >= 0 && _intIndiceColaActual < _lstColaPistas.Count)
            {
                return _lstColaPistas[_intIndiceColaActual];
            }

            return null;
        }

        private void AlternarFavoritoActual()
        {
            string? strRuta = ObtenerRutaPistaActual();
            if (string.IsNullOrWhiteSpace(strRuta))
            {
                MostrarMensaje("Favoritos", "Carga una pista para marcarla como favorita.");
                return;
            }

            bool blnAgregado = _setFavoritos.Add(strRuta);
            if (!blnAgregado)
            {
                _setFavoritos.Remove(strRuta);
            }

            ActualizarEstadoFavoritoActual();
            RefrescarVistaCola();
            MostrarMensaje("Favoritos", blnAgregado ? "Agregada a tus favoritas." : "Quitada de favoritas.");
        }

        private void ActualizarEstadoFavoritoActual()
        {
            string? strRuta = ObtenerRutaPistaActual();
            btnFavorito.BlnActivo = !string.IsNullOrWhiteSpace(strRuta) && _setFavoritos.Contains(strRuta);
        }

        private void ExportarCapturaPng()
        {
            if (_objBitmapLienzo is null)
            {
                return;
            }

            using SaveFileDialog objDialogo = new SaveFileDialog
            {
                Title = "Guardar captura del visualizador",
                Filter = "Imagen PNG (*.png)|*.png",
                FileName = $"AudioVision_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            };

            if (objDialogo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _objBitmapLienzo.Save(objDialogo.FileName, System.Drawing.Imaging.ImageFormat.Png);
                MostrarMensaje("Captura", $"Guardada en {Path.GetFileName(objDialogo.FileName)}");
            }
            catch (Exception objEx)
            {
                MostrarMensaje("Error", $"No se pudo guardar la captura: {objEx.Message}");
            }
        }

        private void AplicarPreset(string strNombrePreset)
        {
            _blnActualizandoControles = true;
            TemaVisual objTema = PaletaEstilos.TemaEditorialClaro;

            switch (strNombrePreset)
            {
                case "Bass Club":
                    objTema = PaletaEstilos.TemaCyberCian;
                    trkSensibilidad.Value = 175;
                    trkEscala.Value = 120;
                    trkVelocidad.Value = 125;
                    trkPerspectiva.Value = 135;
                    trkSuavizado.Value = 40;
                    cmbBarras.SelectedItem = 48;
                    cmbFigura3D.SelectedItem = TipoFigura3D.DobleSolido;
                    chkEspectroEspejo.Checked = true;
                    chkCuadriculaTecnica.Checked = false;
                    chkPoligonoControl.Checked = true;
                    chkEstelaLuminosa.Checked = false;
                    break;

                case "Técnico":
                    objTema = PaletaEstilos.TemaEditorialClaro;
                    trkSensibilidad.Value = 115;
                    trkEscala.Value = 100;
                    trkVelocidad.Value = 90;
                    trkPerspectiva.Value = 125;
                    trkSuavizado.Value = 60;
                    cmbBarras.SelectedItem = 32;
                    cmbFigura3D.SelectedItem = TipoFigura3D.Cubo;
                    chkEspectroEspejo.Checked = false;
                    chkCuadriculaTecnica.Checked = true;
                    chkPoligonoControl.Checked = true;
                    chkEstelaLuminosa.Checked = false;
                    if (!_blnMostrarHudMatematico)
                    {
                        AlternarHudMatematico();
                    }
                    break;

                case "Noche Neón":
                    objTema = PaletaEstilos.TemaNeonCian;
                    trkSensibilidad.Value = 150;
                    trkEscala.Value = 112;
                    trkVelocidad.Value = 115;
                    trkPerspectiva.Value = 130;
                    trkSuavizado.Value = 65;
                    cmbBarras.SelectedItem = 32;
                    cmbFigura3D.SelectedItem = TipoFigura3D.Octaedro;
                    chkEspectroEspejo.Checked = true;
                    chkCuadriculaTecnica.Checked = false;
                    chkPoligonoControl.Checked = true;
                    chkEstelaLuminosa.Checked = true;
                    break;

                default:
                    objTema = PaletaEstilos.TemaEditorialClaro;
                    trkSensibilidad.Value = 125;
                    trkEscala.Value = 100;
                    trkVelocidad.Value = 100;
                    trkPerspectiva.Value = 120;
                    trkSuavizado.Value = 55;
                    cmbBarras.SelectedItem = 32;
                    cmbFigura3D.SelectedItem = TipoFigura3D.DobleSolido;
                    chkEspectroEspejo.Checked = true;
                    chkCuadriculaTecnica.Checked = true;
                    chkPoligonoControl.Checked = true;
                    chkEstelaLuminosa.Checked = false;
                    break;
            }

            cmbTemas.SelectedItem = objTema;
            _blnActualizandoControles = false;

            lblSensibilidad.Text = $"Sensibilidad: {trkSensibilidad.Value}%";
            lblEscala.Text = $"Escala figuras: {trkEscala.Value}%";
            lblVelocidad.Text = $"Velocidad: {trkVelocidad.Value}%";
            lblPerspectiva.Text = $"Perspectiva 3D: {trkPerspectiva.Value}%";
            lblSuavizado.Text = $"Fluidez: {trkSuavizado.Value}%";
            if (cmbBarras.SelectedItem is int intBarras)
            {
                _objParametrosRenderizado.IntCantidadBarras = intBarras;
            }

            if (cmbFigura3D.SelectedItem is TipoFigura3D objFig)
            {
                _objParametrosRenderizado.ObjFigura3D = objFig;
            }

            AplicarTemaVisual(objTema);
            RenderizarEnBitmap(1.0 / 60.0);
            MostrarMensaje("Preset", $"Perfil {strNombrePreset} aplicado.");
        }

        private void ActualizarTooltipProgreso(int intMouseX)
        {
            DatosAudio objDatos = _objControlador.ObjUltimoSnapshot;
            if (objDatos.DblDuracionSegundos <= 0.0 || trkProgreso.Width <= 4)
            {
                return;
            }

            double dblRatio = Math.Clamp((double)intMouseX / trkProgreso.Width, 0.0, 1.0);
            double dblSegundos = dblRatio * objDatos.DblDuracionSegundos;
            int intSegundoRedondeado = (int)Math.Round(dblSegundos);
            if (intSegundoRedondeado == _intUltimoSegundoTooltip)
            {
                return;
            }

            _intUltimoSegundoTooltip = intSegundoRedondeado;
            tipAyuda.SetToolTip(trkProgreso, $"Ir a {ReproductorAudio.FormatearTiempo(dblSegundos)}");
        }

        private void CargarPreferenciasUsuario()
        {
            PreferenciasUsuario objPref = GestorPreferencias.Cargar();
            _blnActualizandoControles = true;

            TemaVisual? objTema = PaletaEstilos.ObtenerTemasDisponibles()
                .FirstOrDefault(t => string.Equals(t.StrNombre, objPref.StrNombreTema, StringComparison.OrdinalIgnoreCase));
            if (objTema is not null)
            {
                cmbTemas.SelectedItem = objTema;
                AplicarTemaVisual(objTema);
            }

            trkVolumen.Value = Math.Clamp((int)Math.Round(objPref.FltVolumen * 100f), trkVolumen.Minimum, trkVolumen.Maximum);
            _objControlador.EstablecerVolumen(trkVolumen.Value / 100f);
            ActualizarUiVolumen(_objControlador.BlnSilenciado);

            trkSensibilidad.Value = Math.Clamp((int)Math.Round(objPref.FltSensibilidad * 100f), trkSensibilidad.Minimum, trkSensibilidad.Maximum);
            trkEscala.Value = Math.Clamp((int)Math.Round(objPref.FltEscalaVisual * 100f), trkEscala.Minimum, trkEscala.Maximum);
            trkVelocidad.Value = Math.Clamp((int)Math.Round(objPref.FltVelocidadAnimacion * 100f), trkVelocidad.Minimum, trkVelocidad.Maximum);
            trkPerspectiva.Value = Math.Clamp((int)Math.Round(objPref.FltFactorPerspectiva * 100f), trkPerspectiva.Minimum, trkPerspectiva.Maximum);
            trkSuavizado.Value = Math.Clamp((int)Math.Round(objPref.FltSuavizado * 100f), trkSuavizado.Minimum, trkSuavizado.Maximum);

            if (cmbBarras.Items.Contains(objPref.IntCantidadBarras))
            {
                cmbBarras.SelectedItem = objPref.IntCantidadBarras;
                _objParametrosRenderizado.IntCantidadBarras = objPref.IntCantidadBarras;
            }

            if (Enum.IsDefined(typeof(TipoFigura3D), objPref.IntFigura3D))
            {
                TipoFigura3D objFig = (TipoFigura3D)objPref.IntFigura3D;
                cmbFigura3D.SelectedItem = objFig;
                _objParametrosRenderizado.ObjFigura3D = objFig;
            }

            chkEspectroEspejo.Checked = objPref.BlnEspectroEspejo;
            chkCuadriculaTecnica.Checked = objPref.BlnMostrarCuadricula;
            chkPoligonoControl.Checked = objPref.BlnMostrarPoligonoControl;
            chkEstelaLuminosa.Checked = objPref.BlnEstelaLuminosa;
            chkMovimientoReducido.Checked = objPref.BlnMovimientoReducido;
            _blnRepetirActivo = objPref.BlnRepetirActivo;
            btnRepetir.BlnActivo = _blnRepetirActivo;
            _blnAleatorioActivo = objPref.BlnAleatorioActivo;
            btnAleatorio.BlnActivo = _blnAleatorioActivo;

            _setFavoritos.Clear();
            foreach (string strFav in objPref.LstFavoritos)
            {
                if (!string.IsNullOrWhiteSpace(strFav))
                {
                    _setFavoritos.Add(strFav);
                }
            }

            _blnActualizandoControles = false;

            lblSensibilidad.Text = $"Sensibilidad: {trkSensibilidad.Value}%";
            lblEscala.Text = $"Escala figuras: {trkEscala.Value}%";
            lblVelocidad.Text = $"Velocidad: {trkVelocidad.Value}%";
            lblPerspectiva.Text = $"Perspectiva 3D: {trkPerspectiva.Value}%";
            lblSuavizado.Text = $"Fluidez: {trkSuavizado.Value}%";

            if (Enum.IsDefined(typeof(ModoVisualizacion), objPref.IntModoVisualizacion))
            {
                SeleccionarModoVisualizacion((ModoVisualizacion)objPref.IntModoVisualizacion);
            }
        }

        private void GuardarPreferenciasUsuario()
        {
            if (!_blnPermitirPreferenciasDisco)
            {
                return;
            }

            PreferenciasUsuario objPref = new PreferenciasUsuario
            {
                StrNombreTema = _objTemaActual.StrNombre,
                IntModoVisualizacion = (int)_objControlador.ObjModoActual,
                FltVolumen = trkVolumen.Value / 100f,
                FltSensibilidad = trkSensibilidad.Value / 100f,
                FltEscalaVisual = trkEscala.Value / 100f,
                FltVelocidadAnimacion = trkVelocidad.Value / 100f,
                FltFactorPerspectiva = trkPerspectiva.Value / 100f,
                FltSuavizado = trkSuavizado.Value / 100f,
                IntCantidadBarras = _objParametrosRenderizado.IntCantidadBarras,
                IntFigura3D = (int)_objParametrosRenderizado.ObjFigura3D,
                BlnEspectroEspejo = chkEspectroEspejo.Checked,
                BlnMostrarCuadricula = chkCuadriculaTecnica.Checked,
                BlnMostrarPoligonoControl = chkPoligonoControl.Checked,
                BlnEstelaLuminosa = chkEstelaLuminosa.Checked,
                BlnMovimientoReducido = chkMovimientoReducido.Checked,
                BlnRepetirActivo = _blnRepetirActivo,
                BlnAleatorioActivo = _blnAleatorioActivo,
                LstFavoritos = _setFavoritos.ToList()
            };

            GestorPreferencias.Guardar(objPref);
        }

        public void AlternarModoInmersivo()
        {
            _blnModoInmersivo = !_blnModoInmersivo;
            btnInmersivo.BlnActivo = _blnModoInmersivo;

            if (_blnModoInmersivo)
            {
                Padding = new Padding(0);
                pnlTarjetaPrincipal.Padding = new Padding(0);
                tlpHeader.Visible = false;
                pnlSepTop.Visible = false;
                pnlSepBot.Visible = false;
                tlpDockInferior.Visible = false;
                pnlStudio.Visible = false;
                tlpTarjeta.RowStyles[0].SizeType = SizeType.Absolute;
                tlpTarjeta.RowStyles[0].Height = 0F;
                tlpTarjeta.RowStyles[1].Height = 0F;
                tlpTarjeta.RowStyles[2].Height = 100F;
                tlpTarjeta.RowStyles[3].Height = 0F;
                tlpTarjeta.RowStyles[4].SizeType = SizeType.Absolute;
                tlpTarjeta.RowStyles[4].Height = 0F;
            }
            else
            {
                Padding = new Padding(18, 14, 18, 14);
                pnlTarjetaPrincipal.Padding = new Padding(20, 14, 20, 14);
                tlpHeader.Visible = true;
                pnlSepTop.Visible = true;
                pnlSepBot.Visible = true;
                tlpDockInferior.Visible = true;
                pnlStudio.Visible = _blnPanelStudioAbierto;
                tlpTarjeta.RowStyles[0].SizeType = SizeType.AutoSize;
                tlpTarjeta.RowStyles[1].Height = 10F;
                tlpTarjeta.RowStyles[2].Height = 100F;
                tlpTarjeta.RowStyles[3].Height = 10F;
                tlpTarjeta.RowStyles[4].SizeType = SizeType.AutoSize;
            }

            AsegurarBitmapLienzo();
            pnlTarjetaPrincipal.Invalidate();
        }

        private void ConfigurarEstilosEditoriales()
        {
            Paint += (_, objArgs) =>
            {
                if (_blnModoInmersivo)
                {
                    return;
                }

                Rectangle rectBase = pnlTarjetaPrincipal.Bounds;
                if (rectBase.Width <= 20 || rectBase.Height <= 20)
                {
                    return;
                }

                objArgs.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int[] arrAlfas = { 12, 8, 4 };
                for (int intCapa = 0; intCapa < arrAlfas.Length; intCapa++)
                {
                    Rectangle rectSombra = new Rectangle(
                        rectBase.X - intCapa,
                        rectBase.Y + 1 + intCapa,
                        rectBase.Width + (intCapa * 2),
                        rectBase.Height + (intCapa * 2));
                    using GraphicsPath objRutaSombra = CrearRutaRedondeada(rectSombra, 19 + intCapa);
                    using SolidBrush objBrochaSombra = new SolidBrush(Color.FromArgb(arrAlfas[intCapa], 0, 0, 0));
                    objArgs.Graphics.FillPath(objBrochaSombra, objRutaSombra);
                }
            };
            Resize += (_, _) => Invalidate();

            pnlTarjetaPrincipal.Paint += (_, objArgs) =>
            {
                if (_blnModoInmersivo)
                {
                    return;
                }

                objArgs.Graphics.Clear(_objTemaActual.ClrFondoPrincipal);
                DibujarMarcoRedondeado(
                    objArgs.Graphics,
                    new Rectangle(0, 0, Math.Max(20, pnlTarjetaPrincipal.Width - 1), Math.Max(20, pnlTarjetaPrincipal.Height - 1)),
                    18,
                    _objTemaActual.ClrFondoPanel,
                    _objTemaActual.ClrBorde,
                    1f);
            };
            pnlTarjetaPrincipal.Resize += (_, _) => pnlTarjetaPrincipal.Invalidate();

            flpModos.Paint += (_, objArgs) =>
            {
                objArgs.Graphics.Clear(_objTemaActual.ClrFondoPanel);
                DibujarMarcoRedondeado(
                    objArgs.Graphics,
                    new Rectangle(0, 0, Math.Max(20, flpModos.Width - 1), Math.Max(16, flpModos.Height - 1)),
                    15,
                    _objTemaActual.ClrFondoControl,
                    _objTemaActual.ClrBorde,
                    1f);
            };
            flpModos.Resize += (_, _) => flpModos.Invalidate();

            PaintEventHandler dibujarSep = (objSender, objArgs) =>
            {
                if (objSender is not Panel pnl) return;
                objArgs.Graphics.Clear(_objTemaActual.ClrFondoPanel);
                using Pen objLapiz = new Pen(_objTemaActual.ClrBorde, 1f);
                int intY = pnl.Height / 2;
                objArgs.Graphics.DrawLine(objLapiz, 0, intY, pnl.Width, intY);
            };

            pnlSepTop.Paint += dibujarSep;
            pnlSepBot.Paint += dibujarSep;

            pnlStudio.Paint += (_, objArgs) =>
            {
                using Pen objLapiz = new Pen(_objTemaActual.ClrBorde, 1f);
                objArgs.Graphics.DrawLine(objLapiz, 0, 4, 0, pnlStudio.Height - 4);
            };

            lstCola.DrawItem += DibujarFilaColaEditorial;
            cmbTemas.DrawItem += DibujarElementoComboMinimalista;
            cmbBarras.DrawItem += DibujarElementoComboMinimalista;
            cmbFigura3D.DrawItem += DibujarElementoComboMinimalista;

            Label[] arrEncabezadosSliders = { lblSensibilidad, lblEscala, lblVelocidad, lblPerspectiva, lblSuavizado };
            foreach (Label objEtiqueta in arrEncabezadosSliders)
            {
                objEtiqueta.Paint += PintarEncabezadoSliderEstudio;
            }
        }

        private void PintarEncabezadoSliderEstudio(object? objRemitente, PaintEventArgs objArgs)
        {
            if (objRemitente is not Label objLabel)
            {
                return;
            }

            Graphics grp = objArgs.Graphics;
            grp.SmoothingMode = SmoothingMode.AntiAlias;
            grp.Clear(_objTemaActual.ClrFondoPanel);

            string strCompleto = objLabel.Text ?? string.Empty;
            int intDosPuntos = strCompleto.IndexOf(':');
            string strTitulo = intDosPuntos > 0 ? strCompleto.Substring(0, intDosPuntos).Trim() : strCompleto;
            string strValor = intDosPuntos > 0 ? strCompleto.Substring(intDosPuntos + 1).Trim() : string.Empty;

            const int intAnchoBadge = 48;
            int intAltoBadge = Math.Max(14, objLabel.Height - 2);
            Rectangle rectBadge = new Rectangle(
                Math.Max(60, objLabel.Width - intAnchoBadge - 1),
                (objLabel.Height - intAltoBadge) / 2,
                intAnchoBadge,
                intAltoBadge);

            if (!string.IsNullOrEmpty(strValor))
            {
                DibujarMarcoRedondeado(grp, rectBadge, 7, _objTemaActual.ClrFondoControl, _objTemaActual.ClrBorde, 1f);
                using Font fntValor = new Font("Consolas", 7.8F, FontStyle.Bold);
                TextRenderer.DrawText(
                    grp,
                    strValor,
                    fntValor,
                    rectBadge,
                    _objTemaActual.ClrTextoPrincipal,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            Rectangle rectTitulo = new Rectangle(0, 0, Math.Max(40, rectBadge.Left - 6), objLabel.Height);
            TextRenderer.DrawText(
                grp,
                strTitulo,
                objLabel.Font,
                rectTitulo,
                _objTemaActual.ClrTextoSecundario,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void DibujarTarjetaCaratulaLienzo(Graphics grpLienzo, int intAncho, int intAlto, PistaAudio objPista)
        {
            if (intAncho < 340 || intAlto < 250)
            {
                return;
            }

            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            grpLienzo.InterpolationMode = InterpolationMode.HighQualityBicubic;

            const int intAnchoTarjeta = 160;
            const int intAltoTarjeta = 198;
            const int intTamPortada = 136;
            Rectangle rectTarjeta = new Rectangle(
                intAncho - intAnchoTarjeta - 16,
                intAlto - intAltoTarjeta - 16,
                intAnchoTarjeta,
                intAltoTarjeta);

            Rectangle rectSombra = new Rectangle(rectTarjeta.X + 1, rectTarjeta.Y + 3, rectTarjeta.Width, rectTarjeta.Height);
            using (GraphicsPath objRutaSombra = CrearRutaRedondeada(rectSombra, 14f))
            using (SolidBrush objBrochaSombra = new SolidBrush(Color.FromArgb(26, 0, 0, 0)))
            {
                grpLienzo.FillPath(objBrochaSombra, objRutaSombra);
            }

            Color clrFondoTarjeta = Color.FromArgb(238, _objTemaActual.ClrFondoPanel);
            DibujarMarcoRedondeado(grpLienzo, rectTarjeta, 14, clrFondoTarjeta, _objTemaActual.ClrBorde, 1f);

            RectangleF rectPortada = new RectangleF(rectTarjeta.X + 12f, rectTarjeta.Y + 12f, intTamPortada, intTamPortada);
            using (GraphicsPath objRutaPortada = CrearRutaRedondeada(rectPortada, 10f))
            {
                Region objClipPrevio = grpLienzo.Clip;
                grpLienzo.SetClip(objRutaPortada);

                if (_objRenderizadorVinilo.ObjCaratulaActual is not null)
                {
                    RenderizadorVinilo.DibujarImagenRecorteCuadrado(grpLienzo, _objRenderizadorVinilo.ObjCaratulaActual, rectPortada);
                }
                else
                {
                    using SolidBrush objBrochaRespaldo = new SolidBrush(_objTemaActual.ClrFondoControl);
                    grpLienzo.FillRectangle(objBrochaRespaldo, rectPortada);
                    using Pen objLapizAro = new Pen(_objTemaActual.ClrBorde, 1.2f);
                    grpLienzo.DrawEllipse(objLapizAro, RectangleF.Inflate(rectPortada, -18f, -18f));
                    using Font fntNota = new Font("Segoe UI", 18F, FontStyle.Bold);
                    using SolidBrush objBrochaNota = new SolidBrush(_objTemaActual.ClrTextoPrincipal);
                    using StringFormat objFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    grpLienzo.DrawString("♪", fntNota, objBrochaNota, rectPortada, objFmt);
                }

                grpLienzo.Clip = objClipPrevio;
                using Pen objLapizMarcoImg = new Pen(_objTemaActual.ClrBorde, 1f);
                grpLienzo.DrawPath(objLapizMarcoImg, objRutaPortada);
            }

            Rectangle rectTitulo = new Rectangle(rectTarjeta.X + 12, rectTarjeta.Y + 152, intTamPortada, 18);
            string strSub = objPista.ObtenerSubtituloEditorial();
            if (string.IsNullOrWhiteSpace(strSub))
            {
                strSub = objPista.BlnTieneCaratula ? "Carátula ID3" : "Audio local";
            }

            Rectangle rectArtista = new Rectangle(rectTarjeta.X + 12, rectTarjeta.Y + 171, intTamPortada, 16);
            using Font fntTitulo = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            using Font fntSub = new Font("Segoe UI", 7.6F, FontStyle.Regular);
            TextRenderer.DrawText(
                grpLienzo,
                objPista.StrTitulo,
                fntTitulo,
                rectTitulo,
                _objTemaActual.ClrTextoPrincipal,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(
                grpLienzo,
                strSub,
                fntSub,
                rectArtista,
                _objTemaActual.ClrTextoSecundario,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void DibujarFilaColaEditorial(object? objRemitente, DrawItemEventArgs objArgs)
        {
            if (objArgs.Index < 0 || objArgs.Index >= lstCola.Items.Count)
            {
                return;
            }

            Graphics grp = objArgs.Graphics;
            grp.SmoothingMode = SmoothingMode.AntiAlias;
            int intIndiceReal = objArgs.Index < _lstIndicesFiltrados.Count ? _lstIndicesFiltrados[objArgs.Index] : objArgs.Index;
            bool blnActual = intIndiceReal == _intIndiceColaActual;
            bool blnSeleccionado = (objArgs.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool blnFavorito = intIndiceReal >= 0 && intIndiceReal < _lstColaPistas.Count && _setFavoritos.Contains(_lstColaPistas[intIndiceReal]);

            using SolidBrush objBrochaBase = new SolidBrush(_objTemaActual.ClrFondoPanel);
            grp.FillRectangle(objBrochaBase, objArgs.Bounds);

            Rectangle rectFila = new Rectangle(objArgs.Bounds.X + 2, objArgs.Bounds.Y + 2, Math.Max(40, objArgs.Bounds.Width - 4), Math.Max(16, objArgs.Bounds.Height - 4));
            if (blnActual || blnSeleccionado)
            {
                using GraphicsPath objRuta = CrearRutaRedondeada(rectFila, 6f);
                Color clrFondoFila = blnActual ? _objTemaActual.ClrFondoControl : Color.FromArgb(140, _objTemaActual.ClrFondoControl);
                using SolidBrush objBrochaFila = new SolidBrush(clrFondoFila);
                grp.FillPath(objBrochaFila, objRuta);

                if (blnActual)
                {
                    using SolidBrush objBrochaBarra = new SolidBrush(_objTemaActual.ClrPrimario);
                    grp.FillRectangle(objBrochaBarra, rectFila.X + 6, rectFila.Y + 4, 3, rectFila.Height - 8);
                }
            }

            string strCorazon = blnFavorito ? "♥ " : string.Empty;
            string strTexto = $"{intIndiceReal + 1}.  {strCorazon}{lstCola.Items[objArgs.Index]}";
            using Font fntCola = new Font("Segoe UI", 8.8F, blnActual ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(
                grp,
                strTexto,
                fntCola,
                new Rectangle(rectFila.X + 16, rectFila.Y, rectFila.Width - 24, rectFila.Height),
                blnActual ? _objTemaActual.ClrTextoPrincipal : _objTemaActual.ClrTextoSecundario,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private void DibujarElementoComboMinimalista(object? objRemitente, DrawItemEventArgs objArgs)
        {
            if (objRemitente is not ComboBox objCombo || objArgs.Index < 0)
            {
                return;
            }

            bool blnSeleccionadoEnLista =
                (objArgs.State & DrawItemState.Selected) == DrawItemState.Selected
                && (objArgs.State & DrawItemState.ComboBoxEdit) == 0;

            Color clrFondo = blnSeleccionadoEnLista ? _objTemaActual.ClrPrimario : _objTemaActual.ClrFondoControl;
            Color clrTexto = blnSeleccionadoEnLista && PaletaEstilos.CalcularLuminanciaRelativa(_objTemaActual.ClrPrimario) > 0.35
                ? Color.FromArgb(17, 19, 24)
                : blnSeleccionadoEnLista ? Color.White : _objTemaActual.ClrTextoPrincipal;

            using SolidBrush objBrochaFondo = new SolidBrush(clrFondo);
            using SolidBrush objBrochaTexto = new SolidBrush(clrTexto);
            objArgs.Graphics.FillRectangle(objBrochaFondo, objArgs.Bounds);

            int intMargenTexto = 6;
            if (objCombo.Items[objArgs.Index] is TemaVisual objTemaItem)
            {
                objArgs.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rectMuestra = new Rectangle(objArgs.Bounds.X + 6, objArgs.Bounds.Y + 5, 10, 10);
                using SolidBrush objBrochaMuestra = new SolidBrush(objTemaItem.ClrPrimario);
                objArgs.Graphics.FillEllipse(objBrochaMuestra, rectMuestra);
                intMargenTexto = 22;
            }

            string strTexto = objCombo.Items[objArgs.Index] is TipoFigura3D.DobleSolido
                ? "Trío 3 Bandas"
                : objCombo.GetItemText(objCombo.Items[objArgs.Index]) ?? string.Empty;
            Rectangle rectTexto = new Rectangle(
                objArgs.Bounds.X + intMargenTexto,
                objArgs.Bounds.Y + 2,
                Math.Max(4, objArgs.Bounds.Width - intMargenTexto - 4),
                objArgs.Bounds.Height - 2);
            objArgs.Graphics.DrawString(strTexto, objArgs.Font ?? objCombo.Font, objBrochaTexto, rectTexto);
        }

        private static GraphicsPath CrearRutaRedondeada(RectangleF rectArea, float fltRadio)
        {
            GraphicsPath objRuta = new GraphicsPath();
            float fltDiametro = Math.Min(fltRadio * 2f, Math.Min(rectArea.Width, rectArea.Height));
            if (fltDiametro <= 0.5f)
            {
                objRuta.AddRectangle(rectArea);
                return objRuta;
            }

            objRuta.AddArc(rectArea.X, rectArea.Y, fltDiametro, fltDiametro, 180f, 90f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Y, fltDiametro, fltDiametro, 270f, 90f);
            objRuta.AddArc(rectArea.Right - fltDiametro, rectArea.Bottom - fltDiametro, fltDiametro, fltDiametro, 0f, 90f);
            objRuta.AddArc(rectArea.X, rectArea.Bottom - fltDiametro, fltDiametro, fltDiametro, 90f, 90f);
            objRuta.CloseFigure();
            return objRuta;
        }

        private static void DibujarMarcoRedondeado(
            Graphics grpLienzo,
            Rectangle rectMarco,
            int intRadio,
            Color clrRelleno,
            Color clrBorde,
            float fltGrosor)
        {
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath objRuta = CrearRutaRedondeada(rectMarco, intRadio);
            if (!clrRelleno.IsEmpty)
            {
                using SolidBrush objBrocha = new SolidBrush(clrRelleno);
                grpLienzo.FillPath(objBrocha, objRuta);
            }

            using Pen objLapiz = new Pen(clrBorde, fltGrosor);
            grpLienzo.DrawPath(objLapiz, objRuta);
        }

        public bool VerificarControlesSinSuperposicion()
        {
            return VerificarControlesSinSuperposicion(out _);
        }

        public bool VerificarControlesSinSuperposicion(out string strDetalle)
        {
            static void ForzarDisenoRecursivo(Control objContenedor)
            {
                objContenedor.PerformLayout();
                foreach (Control objHijo in objContenedor.Controls)
                {
                    ForzarDisenoRecursivo(objHijo);
                }
            }

            ForzarDisenoRecursivo(this);

            static bool ValidarGrupoControles(Control[] arrControles, Control objContenedor, string strNombreGrupo, out string strError)
            {
                for (int intI = 0; intI < arrControles.Length; intI++)
                {
                    Rectangle objRectA = arrControles[intI].Bounds;
                    if (objRectA.Width <= 0 || objRectA.Height <= 0 || objRectA.Right > objContenedor.ClientSize.Width + 2)
                    {
                        strError = $"Control {strNombreGrupo} fuera de rango: {arrControles[intI].Name} bounds={objRectA} panel={objContenedor.ClientSize}";
                        return false;
                    }

                    for (int intJ = intI + 1; intJ < arrControles.Length; intJ++)
                    {
                        if (objRectA.IntersectsWith(arrControles[intJ].Bounds))
                        {
                            strError = $"Superposición {strNombreGrupo}: {arrControles[intI].Name} ({objRectA}) con {arrControles[intJ].Name} ({arrControles[intJ].Bounds})";
                            return false;
                        }
                    }
                }

                strError = string.Empty;
                return true;
            }

            Control[] arrModos = _dicBotonesModo.Values.Cast<Control>().ToArray();
            if (!ValidarGrupoControles(arrModos, flpModos, "modos", out strDetalle))
            {
                return false;
            }

            Control[] arrHeaderDer = { picBandasMini, lblNotaDominante, lblFps, btnInfoMath, btnStudio, btnInmersivo };
            if (!ValidarGrupoControles(arrHeaderDer, flpHeaderDer, "header derecho", out strDetalle))
            {
                return false;
            }

            Control[] arrMultimedia = { btnRepetir, btnAnterior, btnDetener, btnReproducir, btnPausar, btnSiguiente };
            if (!ValidarGrupoControles(arrMultimedia, flpMultimedia, "transporte", out strDetalle))
            {
                return false;
            }

            Control[] arrDerDock = { btnSilencio, trkVolumen, lblVolumen, btnAbrir };
            if (!ValidarGrupoControles(arrDerDock, flpDerDock, "dock derecho", out strDetalle))
            {
                return false;
            }

            if (tlpIzqConVinilo.Bounds.IntersectsWith(tlpCentroDock.Bounds) ||
                tlpCentroDock.Bounds.IntersectsWith(tlpDerDock.Bounds))
            {
                strDetalle = "Superposición entre secciones del dock inferior.";
                return false;
            }

            if (picVisualizador.ClientSize.Width <= 200 || picVisualizador.ClientSize.Height <= 150)
            {
                strDetalle = $"Lienzo demasiado pequeño: {picVisualizador.ClientSize}";
                return false;
            }

            strDetalle = "OK";
            return true;
        }

        private void AbrirDialogoArchivo()
        {
            using OpenFileDialog objDialogo = new OpenFileDialog
            {
                Title = "Seleccionar archivo de audio (MP3 o WAV)",
                Filter = ConstantesAudioVision.StrFiltroArchivosAudio,
                CheckFileExists = true,
                Multiselect = true
            };

            if (objDialogo.ShowDialog(this) != DialogResult.OK || objDialogo.FileNames.Length == 0)
            {
                return;
            }

            int intIndiceInicial = _lstColaPistas.Count;
            AgregarRutasACola(objDialogo.FileNames);
            _intIndiceColaActual = intIndiceInicial;
            ActualizarBotonesCola();
            _objControlador.CargarArchivo(objDialogo.FileNames[0]);
        }

        private void AplicarBusquedaDesdeBarra()
        {
            double dblDuracion = _objControlador.ObjPistaActual?.DblDuracionSegundos ?? 0.0;
            if (dblDuracion <= 0.0)
            {
                return;
            }

            double dblDestino = (trkProgreso.Value / (double)trkProgreso.Maximum) * dblDuracion;
            _objControlador.BuscarPosicion(dblDestino);
            lblTiempoActual.Text = ReproductorAudio.FormatearTiempo(dblDestino);
        }

        private void ActualizarUiVolumen(bool blnSilenciado)
        {
            _blnActualizandoControles = true;
            int intPorcentaje = (int)Math.Round(_objControlador.FltVolumenActual * 100f);
            trkVolumen.Value = Math.Clamp(intPorcentaje, 0, 100);
            lblVolumen.Text = blnSilenciado ? "0%" : $"{intPorcentaje}%";
            btnSilencio.ObjIcono = blnSilenciado ? IconoRetro.SinSonido : IconoRetro.Silencio;
            _blnActualizandoControles = false;
        }

        public void ActualizarEstadoReproduccion(EstadoReproduccion objEstado)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => ActualizarEstadoReproduccion(objEstado));
                return;
            }

            lblEstado.Text = ObtenerTextoEstado(objEstado);
            bool blnTieneArchivo = _objControlador?.ObjPistaActual is not null;

            switch (objEstado)
            {
                case EstadoReproduccion.SinArchivo:
                    btnReproducir.Enabled = false;
                    btnPausar.Enabled = false;
                    btnDetener.Enabled = false;
                    trkProgreso.Enabled = false;
                    lblEstado.ForeColor = _objTemaActual.ClrTextoSecundario;
                    break;

                case EstadoReproduccion.Cargado:
                    btnReproducir.Enabled = blnTieneArchivo;
                    btnPausar.Enabled = false;
                    btnDetener.Enabled = false;
                    trkProgreso.Enabled = blnTieneArchivo;
                    lblEstado.ForeColor = _objTemaActual.ClrPrimario;
                    break;

                case EstadoReproduccion.Reproduciendo:
                    btnReproducir.Enabled = false;
                    btnPausar.Enabled = true;
                    btnDetener.Enabled = true;
                    trkProgreso.Enabled = blnTieneArchivo;
                    lblEstado.ForeColor = _objTemaActual.ClrExito;
                    break;

                case EstadoReproduccion.Pausado:
                    btnReproducir.Enabled = blnTieneArchivo;
                    btnPausar.Enabled = false;
                    btnDetener.Enabled = blnTieneArchivo;
                    trkProgreso.Enabled = blnTieneArchivo;
                    lblEstado.ForeColor = _objTemaActual.ClrAcento;
                    break;

                case EstadoReproduccion.Detenido:
                    btnReproducir.Enabled = blnTieneArchivo;
                    btnPausar.Enabled = false;
                    btnDetener.Enabled = false;
                    trkProgreso.Enabled = blnTieneArchivo;
                    trkProgreso.Value = 0;
                    lblTiempoActual.Text = "00:00";
                    lblEstado.ForeColor = _objTemaActual.ClrTextoSecundario;
                    break;

                case EstadoReproduccion.Finalizado:
                    btnReproducir.Enabled = blnTieneArchivo;
                    btnPausar.Enabled = false;
                    btnDetener.Enabled = false;
                    trkProgreso.Enabled = blnTieneArchivo;
                    trkProgreso.Value = trkProgreso.Maximum;
                    lblEstado.ForeColor = _objTemaActual.ClrPrimario;
                    if (_blnAleatorioActivo && _lstColaPistas.Count > 1)
                    {
                        ReproducirPistaSiguiente();
                    }
                    else if (_intIndiceColaActual >= 0 && (_intIndiceColaActual + 1) < _lstColaPistas.Count)
                    {
                        ReproducirDesdeCola(_intIndiceColaActual + 1);
                    }
                    else if (_blnRepetirActivo)
                    {
                        if (_lstColaPistas.Count > 0)
                        {
                            ReproducirDesdeCola(0);
                        }
                        else if (blnTieneArchivo)
                        {
                            _objControlador?.BuscarPosicion(0);
                            _objControlador?.Reproducir();
                        }
                    }
                    break;

                case EstadoReproduccion.Error:
                    btnReproducir.Enabled = blnTieneArchivo;
                    btnPausar.Enabled = false;
                    btnDetener.Enabled = false;
                    trkProgreso.Enabled = blnTieneArchivo;
                    lblEstado.ForeColor = _objTemaActual.ClrError;
                    break;
            }
        }

        public void ActualizarInformacionPista(PistaAudio? objPista)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => ActualizarInformacionPista(objPista));
                return;
            }

            _objRenderizadorVinilo.EstablecerCaratula(objPista?.ArrBytesCaratula, objPista?.StrTitulo);

            if (objPista is null)
            {
                lblPista.Text = "Carga tu música";
                lblArtista.Text = "Sin artista · MP3 / WAV";
                lblTiempoActual.Text = "00:00";
                lblTiempoTotal.Text = "00:00";
                trkProgreso.Value = 0;
                _blnMostrarTarjetaCaratula = false;
            }
            else
            {
                string strSubtitulo = objPista.ObtenerSubtituloEditorial();
                lblPista.Text = objPista.StrTitulo;
                lblArtista.Text = string.IsNullOrWhiteSpace(strSubtitulo) ? "Audio local" : strSubtitulo;
                lblTiempoActual.Text = "00:00";
                lblTiempoTotal.Text = ReproductorAudio.FormatearTiempo(objPista.DblDuracionSegundos);
                trkProgreso.Value = 0;
                _blnMostrarTarjetaCaratula = objPista.BlnTieneCaratula;

                string strTip = string.IsNullOrWhiteSpace(strSubtitulo)
                    ? objPista.StrTitulo
                    : $"{objPista.StrTitulo} — {strSubtitulo}";
                tipAyuda.SetToolTip(lblPista, strTip);
                tipAyuda.SetToolTip(lblArtista, strTip);
            }

            ActualizarEstadoFavoritoActual();
            RenderizarMiniWidgets(_objControlador.ObjUltimoSnapshot, 1.0 / 60.0);
            RenderizarEnBitmap(1.0 / 60.0);
            lstCola.Invalidate();
        }

        public void SolicitarRedibujado()
        {
            if (InvokeRequired)
            {
                BeginInvoke(SolicitarRedibujado);
                return;
            }

            picVisualizador.Invalidate();
        }

        public void MostrarMensaje(string strTitulo, string strMensaje)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => MostrarMensaje(strTitulo, strMensaje));
                return;
            }

            bool blnEsError = strTitulo.Contains("Error", StringComparison.OrdinalIgnoreCase) ||
                              strTitulo.Contains("no admitido", StringComparison.OrdinalIgnoreCase);

            lblMensajeContextual.ForeColor = blnEsError ? _objTemaActual.ClrError : _objTemaActual.ClrTextoSecundario;
            lblMensajeContextual.Text = $"· {strTitulo}: {strMensaje}";
        }

        private static string ObtenerTextoEstado(EstadoReproduccion objEstado)
        {
            return objEstado switch
            {
                EstadoReproduccion.SinArchivo => "Sin archivo",
                EstadoReproduccion.Cargado => "Cargado",
                EstadoReproduccion.Reproduciendo => "Reproduciendo",
                EstadoReproduccion.Pausado => "Pausado",
                EstadoReproduccion.Detenido => "Detenido",
                EstadoReproduccion.Finalizado => "Finalizado",
                EstadoReproduccion.Error => "Error",
                _ => objEstado.ToString()
            };
        }

        private void LiberarRecursosVista()
        {
            if (tmrAnimacion is not null)
            {
                tmrAnimacion.Stop();
                tmrAnimacion.Tick -= AlAvanzarFotograma;
            }

            if (picBandasMini is not null)
            {
                picBandasMini.Image = null;
            }

            if (picVinilo is not null)
            {
                picVinilo.Image = null;
            }

            _objIndicadorBandas.Dispose();
            _objRenderizadorVinilo.Dispose();
            _objBitmapLienzo?.Dispose();
            _objBitmapLienzo = null;
            _objControlador?.Dispose();
        }
    }
}
