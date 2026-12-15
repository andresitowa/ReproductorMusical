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
    /// Presenta los controles Windows Forms y delega toda la lógica al ControladorPrincipal.
    /// </summary>
    public partial class FrmPrincipal : Form, IVistaPrincipal
    {
        private readonly ControladorPrincipal _objControlador;
        private readonly Stopwatch _objCronometroFotograma = new Stopwatch();
        private readonly Stopwatch _objCronometroFps = new Stopwatch();
        private readonly Stopwatch _objCronometroNota = Stopwatch.StartNew();
        private readonly ParametrosRenderizado _objParametrosRenderizado = new ParametrosRenderizado();
        private readonly RenderizadorBandasRetro _objRenderizadorGraves = new RenderizadorBandasRetro();
        private readonly RenderizadorBandasRetro _objRenderizadorMedios = new RenderizadorBandasRetro();
        private readonly RenderizadorBandasRetro _objRenderizadorAgudos = new RenderizadorBandasRetro();
        private Bitmap? _objBitmapLienzo;
        private TemaVisual _objTemaActual = PaletaEstilos.TemaRetroCromo;
        private float _fltGravesSuavizado;
        private float _fltMediosSuavizado;
        private float _fltAgudosSuavizado;
        private int _intConteoFotogramas;
        private double _dblFpsActuales;
        private bool _blnRenderizando;
        private bool _blnArrastrandoProgreso;
        private bool _blnActualizandoControles;

        public ControladorPrincipal ObjControlador => _objControlador;
        public TemaVisual ObjTemaActual => _objTemaActual;
        public double DblFpsActuales => _dblFpsActuales;

        public FrmPrincipal()
            : this(new ReproductorAudio(new ProcesadorAudio()), new VisualizadorGraficos2D(), new Visualizador3D())
        {
        }

        public FrmPrincipal(
            IReproductorAudio objReproductor,
            IVisualizador2D? objVisualizador2D = null,
            IVisualizador3D? objVisualizador3D = null)
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;
            AllowDrop = true;

            _objControlador = new ControladorPrincipal(
                this,
                null,
                objVisualizador2D ?? new VisualizadorGraficos2D(),
                objVisualizador3D ?? new Visualizador3D());

            ConfigurarSelectores();
            ConfigurarAyudasContextuales();
            ConfigurarAccesibilidadYFoco();
            ConfigurarMarcosRetro();
            ConectarEventos();
            AplicarTemaVisual(_objTemaActual);
            AjustarDisenoPorResolucion();
            _objControlador.RegistrarReproductor(objReproductor);
            InicializarCicloVisual();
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
                RenderizarMedidoresBandas(objDatos, dblDelta);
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

            if (!_objControlador.BlnMovimientoReducido)
            {
                if (_dblFpsActuales < 24.0 && tmrAnimacion.Interval < 33)
                {
                    tmrAnimacion.Interval = 33;
                }
                else if (_dblFpsActuales >= 45.0 && tmrAnimacion.Interval > 16)
                {
                    tmrAnimacion.Interval = 16;
                }
            }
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

            float fltFactor = _objControlador.BlnMovimientoReducido ? 0.6f : 1.0f;
            float fltSuavizado = _objControlador.BlnMovimientoReducido ? 0.18f : 0.65f;
            float fltObjetivoGraves = objDatos.FltEnergiaGraves * 100f * fltFactor;
            float fltObjetivoMedios = objDatos.FltEnergiaMedios * 100f * fltFactor;
            float fltObjetivoAgudos = objDatos.FltEnergiaAgudos * 100f * fltFactor;

            _fltGravesSuavizado += (fltObjetivoGraves - _fltGravesSuavizado) * fltSuavizado;
            _fltMediosSuavizado += (fltObjetivoMedios - _fltMediosSuavizado) * fltSuavizado;
            _fltAgudosSuavizado += (fltObjetivoAgudos - _fltAgudosSuavizado) * fltSuavizado;

            int intGraves = Math.Clamp((int)Math.Round(_fltGravesSuavizado), 0, 100);
            int intMedios = Math.Clamp((int)Math.Round(_fltMediosSuavizado), 0, 100);
            int intAgudos = Math.Clamp((int)Math.Round(_fltAgudosSuavizado), 0, 100);

            lblNivelGraves.Text = $"Nivel: {intGraves}%";
            lblNivelMedios.Text = $"Nivel: {intMedios}%";
            lblNivelAgudos.Text = $"Nivel: {intAgudos}%";

            if (objDatos.ObjEstado != EstadoReproduccion.Reproduciendo)
            {
                if (lblNotaDominante.Text != "-- · -- Hz")
                {
                    lblNotaDominante.Text = "-- · -- Hz";
                }
            }
            else if (_objCronometroNota.Elapsed.TotalSeconds >= 0.15)
            {
                _objCronometroNota.Restart();
                string strNota = ConversorNotaMusical.ObtenerNota(objDatos.FltFrecuenciaDominanteHz);
                lblNotaDominante.Text = strNota == "--"
                    ? "-- · -- Hz"
                    : $"{strNota} · {MathF.Round(objDatos.FltFrecuenciaDominanteHz):0} Hz";
            }
        }

        private void RenderizarMedidoresBandas(DatosAudio objDatos, double dblTiempoDelta)
        {
            ActualizarPictureBoxMedidor(
                picMedidorGraves,
                _objRenderizadorGraves,
                objDatos.FltEnergiaGraves,
                20f,
                250f,
                objDatos,
                dblTiempoDelta,
                _objTemaActual.ClrPrimario,
                _objTemaActual.ClrAcento);

            ActualizarPictureBoxMedidor(
                picMedidorMedios,
                _objRenderizadorMedios,
                objDatos.FltEnergiaMedios,
                250f,
                2000f,
                objDatos,
                dblTiempoDelta,
                _objTemaActual.ClrAcento,
                _objTemaActual.ClrPrimario);

            ActualizarPictureBoxMedidor(
                picMedidorAgudos,
                _objRenderizadorAgudos,
                objDatos.FltEnergiaAgudos,
                2000f,
                20000f,
                objDatos,
                dblTiempoDelta,
                _objTemaActual.ClrSecundario,
                _objTemaActual.ClrAcento);
        }

        private void ActualizarPictureBoxMedidor(
            PictureBox picDestino,
            RenderizadorBandasRetro objRenderizador,
            float fltEnergia,
            float fltHzMinimo,
            float fltHzMaximo,
            DatosAudio objDatos,
            double dblTiempoDelta,
            Color clrBase,
            Color clrAcento)
        {
            if (picDestino.ClientSize.Width <= 16 || picDestino.ClientSize.Height <= 16)
            {
                return;
            }

            Bitmap? objBmp = objRenderizador.Renderizar(
                picDestino.ClientSize.Width,
                picDestino.ClientSize.Height,
                fltEnergia,
                fltHzMinimo,
                fltHzMaximo,
                objDatos,
                dblTiempoDelta,
                _objControlador.BlnMovimientoReducido,
                _objTemaActual.ClrFondoLienzo,
                clrBase,
                clrAcento,
                _objTemaActual.ClrError);

            if (picDestino.Image != objBmp)
            {
                picDestino.Image = objBmp;
            }

            picDestino.Invalidate();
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
            picVisualizador.Image = _objBitmapLienzo;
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

            try
            {
                using Graphics grpLienzo = Graphics.FromImage(_objBitmapLienzo);
                _objControlador.Renderizar(grpLienzo, _objParametrosRenderizado, _objControlador.BlnEsModo3D);
                picVisualizador.Invalidate();
            }
            catch (Exception objExcepcion)
            {
                MostrarMensaje("Aviso visual", $"No se pudo actualizar el fotograma: {objExcepcion.Message}");
            }
        }

        private void ConfigurarSelectores()
        {
            _blnActualizandoControles = true;
            cmbEfectos.DataSource = Enum.GetValues<ModoVisualizacion>();
            cmbEfectos.SelectedItem = ModoVisualizacion.Combinado;

            cmbTemas.DataSource = PaletaEstilos.ObtenerTemasDisponibles().ToList();
            cmbTemas.SelectedIndex = 0;
            _blnActualizandoControles = false;
        }

        public void AplicarTemaVisual(TemaVisual objTema)
        {
            _objTemaActual = objTema ?? PaletaEstilos.TemaRetroCromo;

            BackColor = _objTemaActual.ClrFondoPrincipal;
            pnlContenedor.BackColor = _objTemaActual.ClrFondoPrincipal;
            pnlEncabezado.BackColor = _objTemaActual.ClrFondoPrincipal;
            pnlBarraInferior.BackColor = _objTemaActual.ClrFondoPanel;
            pnlParlanteIzquierdo.BackColor = _objTemaActual.ClrFondoPanel;
            pnlParlanteDerecho.BackColor = _objTemaActual.ClrFondoPanel;
            pnlMedidorMedios.BackColor = _objTemaActual.ClrFondoPanel;
            pnlMedidorAgudos.BackColor = _objTemaActual.ClrFondoPanel;
            picMedidorGraves.BackColor = _objTemaActual.ClrFondoLienzo;
            picMedidorMedios.BackColor = _objTemaActual.ClrFondoLienzo;
            picMedidorAgudos.BackColor = _objTemaActual.ClrFondoLienzo;
            pnlUnidadCentral.BackColor = _objTemaActual.ClrFondoLienzo;
            picVisualizador.BackColor = _objTemaActual.ClrFondoLienzo;

            lblTituloApp.ForeColor = _objTemaActual.ClrPrimario;
            lblPista.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblNotaDominante.ForeColor = _objTemaActual.ClrAcento;
            lblFps.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblParlanteIzquierdo.ForeColor = _objTemaActual.ClrPrimario;
            lblTituloMedios.ForeColor = _objTemaActual.ClrAcento;
            lblTituloAgudos.ForeColor = _objTemaActual.ClrSecundario;
            lblNivelGraves.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblNivelMedios.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblNivelAgudos.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblTiempoActual.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblSeparadorTiempo.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblTiempoTotal.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblVolumen.ForeColor = _objTemaActual.ClrTextoPrincipal;
            lblEfecto.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblTema.ForeColor = _objTemaActual.ClrTextoSecundario;
            lblEstado.ForeColor = _objTemaActual.ClrPrimario;
            lblMensajeContextual.ForeColor = _objTemaActual.ClrTextoSecundario;
            chkMovimientoReducido.ForeColor = _objTemaActual.ClrTextoPrincipal;

            BotonRetro[] arrBotones = { btnAbrir, btnReproducir, btnPausar, btnDetener, btnSilencio };
            foreach (BotonRetro objBoton in arrBotones)
            {
                objBoton.ClrBase = _objTemaActual.ClrFondoControl;
                objBoton.ClrBrillo = Color.FromArgb(
                    Math.Min(255, _objTemaActual.ClrFondoControl.R + 48),
                    Math.Min(255, _objTemaActual.ClrFondoControl.G + 56),
                    Math.Min(255, _objTemaActual.ClrFondoControl.B + 70));
                objBoton.ClrBorde = _objTemaActual.ClrBorde;
                objBoton.ForeColor = _objTemaActual.ClrTextoPrincipal;
                objBoton.FlatAppearance.BorderColor = _objTemaActual.ClrBorde;
            }

            btnAbrir.ClrBorde = _objTemaActual.ClrPrimario;
            btnAbrir.FlatAppearance.BorderColor = _objTemaActual.ClrPrimario;
            btnReproducir.ClrBase = Color.FromArgb(
                (_objTemaActual.ClrPrimario.R * 2) / 3,
                (_objTemaActual.ClrPrimario.G * 2) / 3,
                (_objTemaActual.ClrPrimario.B * 2) / 3);
            btnReproducir.ClrBrillo = _objTemaActual.ClrPrimario;
            btnReproducir.ClrBorde = _objTemaActual.ClrPrimario;
            btnReproducir.FlatAppearance.BorderColor = _objTemaActual.ClrPrimario;

            trkProgreso.BackColor = _objTemaActual.ClrFondoPanel;
            trkProgreso.ClrCanal = _objTemaActual.ClrFondoLienzo;
            trkProgreso.ClrRelleno = _objTemaActual.ClrPrimario;
            trkProgreso.ClrPerilla = _objTemaActual.ClrTextoPrincipal;

            trkVolumen.BackColor = _objTemaActual.ClrFondoPanel;
            trkVolumen.ClrCanal = _objTemaActual.ClrFondoLienzo;
            trkVolumen.ClrRelleno = _objTemaActual.ClrSecundario;
            trkVolumen.ClrPerilla = _objTemaActual.ClrTextoPrincipal;

            cmbEfectos.BackColor = _objTemaActual.ClrFondoControl;
            cmbEfectos.ForeColor = _objTemaActual.ClrTextoPrincipal;
            cmbTemas.BackColor = _objTemaActual.ClrFondoControl;
            cmbTemas.ForeColor = _objTemaActual.ClrTextoPrincipal;
            chkMovimientoReducido.BackColor = _objTemaActual.ClrFondoPanel;
            chkMovimientoReducido.FlatAppearance.BorderColor = _objTemaActual.ClrBorde;
            chkMovimientoReducido.FlatAppearance.CheckedBackColor = _objTemaActual.ClrPrimario;

            cmbEfectos.Invalidate();
            cmbTemas.Invalidate();
            lblEstado.Invalidate();
            pnlEncabezado.Invalidate();
            pnlParlanteIzquierdo.Invalidate();
            pnlUnidadCentral.Invalidate();
            pnlParlanteDerecho.Invalidate();
            picVisualizador.Invalidate();
        }

        private void ConfigurarAyudasContextuales()
        {
            tipAyuda.AutoPopDelay = 5000;
            tipAyuda.InitialDelay = 300;
            tipAyuda.ReshowDelay = 150;
            tipAyuda.ShowAlways = true;

            tipAyuda.SetToolTip(btnAbrir, "Abrir archivo de audio MP3 o WAV (Ctrl+O)");
            tipAyuda.SetToolTip(btnReproducir, "Iniciar o reanudar reproducción (Espacio)");
            tipAyuda.SetToolTip(btnPausar, "Pausar reproducción actual (Espacio)");
            tipAyuda.SetToolTip(btnDetener, "Detener reproducción y volver al inicio (Ctrl+S)");
            tipAyuda.SetToolTip(btnSilencio, "Silenciar o restaurar el volumen (M)");
            tipAyuda.SetToolTip(trkVolumen, "Ajustar volumen (Flecha Arriba / Abajo)");
            tipAyuda.SetToolTip(trkProgreso, "Navegar en la pista (Flecha Izquierda / Derecha)");
            tipAyuda.SetToolTip(cmbEfectos, "Seleccionar efecto visual sin detener la música (Teclas 1–5)");
            tipAyuda.SetToolTip(cmbTemas, "Cambiar paleta de colores de la interfaz y visualizaciones");
            tipAyuda.SetToolTip(chkMovimientoReducido, "Reduce la intensidad de las animaciones y evita destellos");
            tipAyuda.SetToolTip(picVisualizador, "Área de visualización gráfica sincronizada en tiempo real");
            tipAyuda.SetToolTip(lblNotaDominante, "Nota musical y frecuencia dominante");

            btnAbrir.AccessibleName = "Abrir archivo de audio";
            btnAbrir.AccessibleDescription = "Abre el diálogo para seleccionar un archivo MP3 o WAV";
            btnReproducir.AccessibleName = "Reproducir música";
            btnReproducir.AccessibleDescription = "Inicia o reanuda la reproducción del archivo cargado";
            btnPausar.AccessibleName = "Pausar música";
            btnPausar.AccessibleDescription = "Pausa temporalmente la reproducción actual";
            btnDetener.AccessibleName = "Detener música";
            btnDetener.AccessibleDescription = "Detiene la reproducción y reinicia la posición";
            btnSilencio.AccessibleName = "Alternar silencio";
            btnSilencio.AccessibleDescription = "Silencia el audio o restaura el volumen anterior";
            trkVolumen.AccessibleName = "Control de volumen";
            trkVolumen.AccessibleDescription = "Nivel de volumen entre 0 y 100 por ciento";
            trkProgreso.AccessibleName = "Barra de progreso de la canción";
            trkProgreso.AccessibleDescription = "Muestra y permite cambiar la posición actual de reproducción";
            cmbEfectos.AccessibleName = "Selector de efecto visual";
            cmbEfectos.AccessibleDescription = "Elige el modo de visualización musical";
            cmbTemas.AccessibleName = "Selector de tema de color";
            cmbTemas.AccessibleDescription = "Elige la paleta de colores oscuros o de alto contraste";
            chkMovimientoReducido.AccessibleName = "Modo de movimiento reducido";
            chkMovimientoReducido.AccessibleDescription = "Atenúa animaciones rápidas para mayor comodidad visual";
            picVisualizador.AccessibleName = "Lienzo de visualización musical";
            picVisualizador.AccessibleDescription = "Muestra ondas, espectro, figuras, curvas y modelos 3D";
            picMedidorGraves.AccessibleName = "Medidor de graves";
            picMedidorMedios.AccessibleName = "Medidor de medios";
            picMedidorAgudos.AccessibleName = "Medidor de agudos";
            lblEstado.AccessibleName = "Estado actual del reproductor";
            lblPista.AccessibleName = "Nombre de la pista cargada";
            lblNotaDominante.AccessibleName = "Nota dominante";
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
            cmbEfectos.TabIndex = 7;
            cmbTemas.TabIndex = 8;
            chkMovimientoReducido.TabIndex = 9;

            Button[] arrBotones = { btnAbrir, btnReproducir, btnPausar, btnDetener, btnSilencio };
            foreach (Button objBoton in arrBotones)
            {
                objBoton.TabStop = true;
                objBoton.Enter += (_, _) =>
                {
                    objBoton.FlatAppearance.BorderSize = 2;
                    objBoton.FlatAppearance.BorderColor = _objTemaActual.ClrPrimario;
                };
                objBoton.Leave += (_, _) =>
                {
                    objBoton.FlatAppearance.BorderSize = 1;
                    objBoton.FlatAppearance.BorderColor =
                        objBoton == btnAbrir || objBoton == btnReproducir
                            ? _objTemaActual.ClrPrimario
                            : _objTemaActual.ClrBorde;
                };
            }
        }

        private void ConectarEventos()
        {
            btnAbrir.Click += (_, _) => AbrirDialogoArchivo();
            btnReproducir.Click += (_, _) => _objControlador.Reproducir();
            btnPausar.Click += (_, _) => _objControlador.Pausar();
            btnDetener.Click += (_, _) => _objControlador.Detener();
            btnSilencio.Click += (_, _) =>
            {
                bool blnSilenciado = _objControlador.AlternarSilencio();
                ActualizarUiVolumen(blnSilenciado);
            };

            trkVolumen.ValueChanged += (_, _) =>
            {
                if (_blnActualizandoControles)
                {
                    return;
                }

                float fltVol = trkVolumen.Value / 100f;
                _objControlador.EstablecerVolumen(fltVol);
                ActualizarUiVolumen(_objControlador.BlnSilenciado);
            };

            trkProgreso.MouseDown += (_, _) => _blnArrastrandoProgreso = true;
            trkProgreso.MouseUp += (_, _) =>
            {
                _blnArrastrandoProgreso = false;
                AplicarBusquedaDesdeBarra();
            };
            trkProgreso.KeyUp += (_, _) => AplicarBusquedaDesdeBarra();

            cmbEfectos.SelectedIndexChanged += (_, _) =>
            {
                if (!_blnActualizandoControles && cmbEfectos.SelectedItem is ModoVisualizacion objModo)
                {
                    _objControlador.CambiarModoVisualizacion(objModo);
                    MostrarMensaje("Efecto", $"Visualización cambiada a {objModo} sin interrumpir la reproducción.");
                }
            };

            cmbTemas.SelectedIndexChanged += (_, _) =>
            {
                if (!_blnActualizandoControles && cmbTemas.SelectedItem is TemaVisual objTema)
                {
                    AplicarTemaVisual(objTema);
                    MostrarMensaje("Tema", $"Paleta visual cambiada a {objTema.StrNombre}.");
                }
            };

            chkMovimientoReducido.CheckedChanged += (_, _) =>
            {
                bool blnReducido = chkMovimientoReducido.Checked;
                _objControlador.CambiarMovimientoReducido(blnReducido);
                tmrAnimacion.Interval = blnReducido ? 33 : 16;
                MostrarMensaje(
                    "Accesibilidad",
                    blnReducido
                        ? "Modo de movimiento reducido activado (animaciones suaves, sin destellos)."
                        : "Modo de movimiento estándar activado.");
            };

            picVisualizador.Resize += (_, _) => AsegurarBitmapLienzo();
            Resize += (_, _) => AjustarDisenoPorResolucion();
            DragEnter += AlEntrarArrastre;
            DragDrop += AlSoltarArchivo;
        }

        private void AlEntrarArrastre(object? objRemitente, DragEventArgs objArgumentos)
        {
            if (objArgumentos.Data?.GetDataPresent(DataFormats.FileDrop) == true &&
                objArgumentos.Data.GetData(DataFormats.FileDrop) is string[] arrArchivos &&
                arrArchivos.Length > 0 &&
                ReproductorAudio.EsExtensionSoportada(arrArchivos[0]))
            {
                objArgumentos.Effect = DragDropEffects.Copy;
                MostrarMensaje("Arrastrar y soltar", "Suelta el archivo MP3 o WAV para cargarlo.");
            }
            else
            {
                objArgumentos.Effect = DragDropEffects.None;
                MostrarMensaje("Formato no admitido", "Solo se admiten archivos MP3 y WAV.");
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
                MostrarMensaje("Arrastrar y soltar", "No se recibió ningún archivo.");
                return false;
            }

            string strPrimerArchivo = arrArchivos[0];
            if (!ReproductorAudio.EsExtensionSoportada(strPrimerArchivo))
            {
                MostrarMensaje("Formato no admitido", $"El archivo '{Path.GetFileName(strPrimerArchivo)}' no es MP3 ni WAV.");
                return false;
            }

            return _objControlador.CargarArchivo(strPrimerArchivo);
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
            if (objActivo is TextBoxBase)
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
                MostrarMensaje("Volumen", blnSilenciado ? "Audio silenciado." : "Audio activado.");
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
                Keys.D5 or Keys.NumPad5 => ModoVisualizacion.Wireframe3D,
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
            _blnActualizandoControles = true;
            cmbEfectos.SelectedItem = objModo;
            _blnActualizandoControles = false;
            _objControlador.CambiarModoVisualizacion(objModo);
            MostrarMensaje("Efecto", $"Modo {objModo} seleccionado mediante teclado.");
        }

        private void ConfigurarMarcosRetro()
        {
            pnlEncabezado.Paint += (_, objArgs) =>
            {
                DibujarMarcoRedondeado(
                    objArgs.Graphics,
                    new Rectangle(10, 4, Math.Max(16, pnlEncabezado.Width - 21), Math.Max(16, pnlEncabezado.Height - 9)),
                    10,
                    _objTemaActual.ClrFondoLienzo,
                    _objTemaActual.ClrPrimario,
                    1.5f);
            };

            Panel[] arrPanelesZona = { pnlParlanteIzquierdo, pnlUnidadCentral, pnlParlanteDerecho };
            foreach (Panel objPanel in arrPanelesZona)
            {
                objPanel.Paint += (_, objArgs) =>
                {
                    DibujarMarcoRedondeado(
                        objArgs.Graphics,
                        new Rectangle(1, 1, Math.Max(12, objPanel.Width - 3), Math.Max(12, objPanel.Height - 3)),
                        10,
                        Color.Empty,
                        _objTemaActual.ClrBorde,
                        1.4f);
                };
            }

            cmbEfectos.DrawItem += DibujarElementoComboRetro;
            cmbTemas.DrawItem += DibujarElementoComboRetro;
            lblEstado.Paint += DibujarPildoraEstado;
        }

        private void DibujarElementoComboRetro(object? objRemitente, DrawItemEventArgs objArgs)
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
                ? _objTemaActual.ClrFondoLienzo
                : _objTemaActual.ClrTextoPrincipal;

            using SolidBrush objBrochaFondo = new SolidBrush(clrFondo);
            using SolidBrush objBrochaTexto = new SolidBrush(clrTexto);
            objArgs.Graphics.FillRectangle(objBrochaFondo, objArgs.Bounds);

            string strTexto = objCombo.GetItemText(objCombo.Items[objArgs.Index]) ?? string.Empty;
            Rectangle rectTexto = new Rectangle(objArgs.Bounds.X + 4, objArgs.Bounds.Y + 2, Math.Max(4, objArgs.Bounds.Width - 6), objArgs.Bounds.Height - 2);
            objArgs.Graphics.DrawString(strTexto, objArgs.Font ?? objCombo.Font, objBrochaTexto, rectTexto);
        }

        private void DibujarPildoraEstado(object? objRemitente, PaintEventArgs objArgs)
        {
            Graphics grpLienzo = objArgs.Graphics;
            grpLienzo.SmoothingMode = SmoothingMode.AntiAlias;
            grpLienzo.Clear(_objTemaActual.ClrFondoPanel);

            Rectangle rectPildora = new Rectangle(1, 2, Math.Max(16, lblEstado.Width - 3), Math.Max(14, lblEstado.Height - 5));
            DibujarMarcoRedondeado(grpLienzo, rectPildora, rectPildora.Height / 2, _objTemaActual.ClrFondoLienzo, _objTemaActual.ClrBorde, 1.2f);

            int intTamanoLed = 8;
            int intLedY = rectPildora.Y + ((rectPildora.Height - intTamanoLed) / 2);
            using (SolidBrush objBrochaLed = new SolidBrush(lblEstado.ForeColor))
            {
                grpLienzo.FillEllipse(objBrochaLed, rectPildora.X + 8, intLedY, intTamanoLed, intTamanoLed);
            }

            Rectangle rectTexto = new Rectangle(rectPildora.X + 20, rectPildora.Y, Math.Max(10, rectPildora.Width - 26), rectPildora.Height);
            TextRenderer.DrawText(
                grpLienzo,
                lblEstado.Text,
                lblEstado.Font,
                rectTexto,
                lblEstado.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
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
            int intDiametro = Math.Min(intRadio * 2, Math.Min(rectMarco.Width, rectMarco.Height));
            using GraphicsPath objRuta = new GraphicsPath();
            objRuta.AddArc(rectMarco.X, rectMarco.Y, intDiametro, intDiametro, 180, 90);
            objRuta.AddArc(rectMarco.Right - intDiametro, rectMarco.Y, intDiametro, intDiametro, 270, 90);
            objRuta.AddArc(rectMarco.Right - intDiametro, rectMarco.Bottom - intDiametro, intDiametro, intDiametro, 0, 90);
            objRuta.AddArc(rectMarco.X, rectMarco.Bottom - intDiametro, intDiametro, intDiametro, 90, 90);
            objRuta.CloseFigure();

            if (!clrRelleno.IsEmpty)
            {
                using SolidBrush objBrocha = new SolidBrush(clrRelleno);
                grpLienzo.FillPath(objBrocha, objRuta);
            }

            using Pen objLapiz = new Pen(clrBorde, fltGrosor);
            grpLienzo.DrawPath(objLapiz, objRuta);
        }

        private void AjustarDisenoPorResolucion()
        {
            if (tlpEquipoSonido.ColumnStyles.Count < 3)
            {
                return;
            }

            float fltPorcentajeLateral = ClientSize.Width >= 1600
                ? 14F
                : ClientSize.Width <= 1050
                    ? 18F
                    : 16F;

            tlpEquipoSonido.ColumnStyles[0].Width = fltPorcentajeLateral;
            tlpEquipoSonido.ColumnStyles[1].Width = 100F - (fltPorcentajeLateral * 2F);
            tlpEquipoSonido.ColumnStyles[2].Width = fltPorcentajeLateral;

            // Centra horizontalmente los controles multimedia dentro de la consola inferior
            int intAnchoControles = 0;
            foreach (Control objControl in flpMultimedia.Controls)
            {
                intAnchoControles += objControl.Width + objControl.Margin.Horizontal;
            }

            int intMargenIzq = Math.Max(0, (flpMultimedia.ClientSize.Width - intAnchoControles) / 2);
            if (flpMultimedia.Padding.Left != intMargenIzq)
            {
                flpMultimedia.Padding = new Padding(intMargenIzq, 2, 0, 0);
            }
        }

        /// <summary>
        /// Verifica que los controles principales permanezcan visibles y sin superposición en el tamaño actual.
        /// </summary>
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
            Control[] arrMultimedia = { btnAbrir, btnReproducir, btnPausar, btnDetener, btnSilencio, trkVolumen, lblVolumen };
            for (int intI = 0; intI < arrMultimedia.Length; intI++)
            {
                Rectangle objRectA = arrMultimedia[intI].Bounds;
                if (objRectA.Width <= 0 || objRectA.Height <= 0 || objRectA.Right > flpMultimedia.ClientSize.Width + 2)
                {
                    strDetalle = $"Control multimedia fuera de rango: {arrMultimedia[intI].Name} bounds={objRectA} panel={flpMultimedia.ClientSize}";
                    return false;
                }

                for (int intJ = intI + 1; intJ < arrMultimedia.Length; intJ++)
                {
                    if (objRectA.IntersectsWith(arrMultimedia[intJ].Bounds))
                    {
                        strDetalle = $"Superposición multimedia: {arrMultimedia[intI].Name} ({objRectA}) con {arrMultimedia[intJ].Name} ({arrMultimedia[intJ].Bounds})";
                        return false;
                    }
                }
            }

            Control[] arrSelectores = { lblEfecto, cmbEfectos, lblTema, cmbTemas, chkMovimientoReducido };
            for (int intI = 0; intI < arrSelectores.Length; intI++)
            {
                Rectangle objRectA = arrSelectores[intI].Bounds;
                if (objRectA.Width <= 0 || objRectA.Height <= 0 || objRectA.Right > flpSelectores.ClientSize.Width + 2)
                {
                    strDetalle = $"Selector fuera de rango: {arrSelectores[intI].Name} bounds={objRectA} panel={flpSelectores.ClientSize}";
                    return false;
                }

                for (int intJ = intI + 1; intJ < arrSelectores.Length; intJ++)
                {
                    if (objRectA.IntersectsWith(arrSelectores[intJ].Bounds))
                    {
                        strDetalle = $"Superposición selectores: {arrSelectores[intI].Name} ({objRectA}) con {arrSelectores[intJ].Name} ({arrSelectores[intJ].Bounds})";
                        return false;
                    }
                }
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
                Multiselect = false
            };

            if (objDialogo.ShowDialog(this) == DialogResult.OK)
            {
                _objControlador.CargarArchivo(objDialogo.FileName);
            }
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

            lblEstado.Text = $"Estado: {ObtenerTextoEstado(objEstado)}";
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

            if (objPista is null)
            {
                lblPista.Text = "Pista: Ninguna cargada (arrastra un archivo MP3 o WAV)";
                lblTiempoActual.Text = "00:00";
                lblTiempoTotal.Text = "00:00";
                trkProgreso.Value = 0;
            }
            else
            {
                lblPista.Text = $"Pista: {objPista.StrTitulo}";
                lblTiempoActual.Text = "00:00";
                lblTiempoTotal.Text = ReproductorAudio.FormatearTiempo(objPista.DblDuracionSegundos);
                trkProgreso.Value = 0;
            }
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

            string strPrefijo = blnEsError ? "⚠" : "ℹ";
            lblMensajeContextual.ForeColor = blnEsError ? _objTemaActual.ClrError : _objTemaActual.ClrTextoSecundario;
            lblMensajeContextual.Text = $"{strPrefijo} {strTitulo}: {strMensaje}";
        }

        private static string ObtenerTextoEstado(EstadoReproduccion objEstado)
        {
            return objEstado switch
            {
                EstadoReproduccion.SinArchivo => "○ Sin archivo",
                EstadoReproduccion.Cargado => "● Cargado",
                EstadoReproduccion.Reproduciendo => "▶ Reproduciendo",
                EstadoReproduccion.Pausado => "⏸ Pausado",
                EstadoReproduccion.Detenido => "⏹ Detenido",
                EstadoReproduccion.Finalizado => "✓ Finalizado",
                EstadoReproduccion.Error => "⚠ Error",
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

            if (picVisualizador is not null)
            {
                picVisualizador.Image = null;
            }

            if (picMedidorGraves is not null)
            {
                picMedidorGraves.Image = null;
            }

            if (picMedidorMedios is not null)
            {
                picMedidorMedios.Image = null;
            }

            if (picMedidorAgudos is not null)
            {
                picMedidorAgudos.Image = null;
            }

            _objRenderizadorGraves.Dispose();
            _objRenderizadorMedios.Dispose();
            _objRenderizadorAgudos.Dispose();
            _objBitmapLienzo?.Dispose();
            _objBitmapLienzo = null;
            _objControlador?.Dispose();
        }
    }
}
