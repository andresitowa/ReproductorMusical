using System.Diagnostics;
using AudioVision.Controlador;
using AudioVision.Interfaces;
using AudioVision.Modelo;
using AudioVision.Modelo.Audio;
using AudioVision.Modelo.Simulacion;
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
        private Bitmap? _objBitmapLienzo;
        private bool _blnArrastrandoProgreso;
        private bool _blnActualizandoControles;

        public ControladorPrincipal ObjControlador => _objControlador;

        public FrmPrincipal()
            : this(new ReproductorAudio(new ProcesadorAudio()), new VisualizadorSimulado2D(), new VisualizadorSimulado3D())
        {
        }

        public FrmPrincipal(
            IReproductorAudio objReproductor,
            IVisualizador2D? objVisualizador2D = null,
            IVisualizador3D? objVisualizador3D = null)
        {
            InitializeComponent();
            DoubleBuffered = true;

            _objControlador = new ControladorPrincipal(
                this,
                objReproductor,
                objVisualizador2D ?? new VisualizadorSimulado2D(),
                objVisualizador3D ?? new VisualizadorSimulado3D());

            ConfigurarSelectores();
            ConectarEventos();
            ActualizarEstadoReproduccion(_objControlador.ObjEstadoActual);
            InicializarCicloVisual();
        }

        private void InicializarCicloVisual()
        {
            AsegurarBitmapLienzo();
            _objCronometroFotograma.Restart();
            tmrAnimacion.Tick += AlAvanzarFotograma;
            tmrAnimacion.Start();
        }

        private void AlAvanzarFotograma(object? objRemitente, EventArgs objArgumentos)
        {
            double dblDelta = Math.Max(0.001, _objCronometroFotograma.Elapsed.TotalSeconds);
            _objCronometroFotograma.Restart();

            _objControlador.ActualizarFotograma(dblDelta);
            DatosAudio objDatos = _objControlador.ObjUltimoSnapshot;
            ActualizarIndicadoresAudio(objDatos);
            RenderizarEnBitmap(dblDelta);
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
            int intGraves = Math.Clamp((int)Math.Round(objDatos.FltEnergiaGraves * 100f * fltFactor), 0, 100);
            int intMediosAgudos = Math.Clamp((int)Math.Round(((objDatos.FltEnergiaMedios + objDatos.FltEnergiaAgudos) * 0.5f) * 100f * fltFactor), 0, 100);

            prgGraves.Value = intGraves;
            lblNivelGraves.Text = $"Nivel: {intGraves}%";
            prgMediosAgudos.Value = intMediosAgudos;
            lblNivelMediosAgudos.Text = $"Nivel: {intMediosAgudos}%";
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

            ParametrosRenderizado objParametros = new ParametrosRenderizado
            {
                IntAncho = _objBitmapLienzo.Width,
                IntAlto = _objBitmapLienzo.Height,
                DblTiempoDelta = dblTiempoDelta,
                ClrColorFondo = Color.FromArgb(16, 18, 26),
                ClrColorPrimario = Color.FromArgb(0, 212, 255),
                ClrColorSecundario = Color.FromArgb(255, 64, 129),
                ClrColorAcento = Color.FromArgb(124, 77, 255),
                ObjModoVisualizacion = _objControlador.ObjModoActual,
                BlnMovimientoReducido = _objControlador.BlnMovimientoReducido
            };

            try
            {
                using Graphics grpLienzo = Graphics.FromImage(_objBitmapLienzo);
                _objControlador.Renderizar(grpLienzo, objParametros, _objControlador.BlnEsModo3D);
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
            _blnActualizandoControles = false;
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
                }
            };

            chkMovimientoReducido.CheckedChanged += (_, _) =>
            {
                _objControlador.CambiarMovimientoReducido(chkMovimientoReducido.Checked);
            };

            picVisualizador.Resize += (_, _) => AsegurarBitmapLienzo();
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
            btnSilencio.Text = blnSilenciado ? "Activar" : "Silencio";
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
            bool blnTieneArchivo = _objControlador.ObjPistaActual is not null;
            btnReproducir.Enabled = blnTieneArchivo && objEstado != EstadoReproduccion.Reproduciendo;
            btnPausar.Enabled = objEstado == EstadoReproduccion.Reproduciendo;
            btnDetener.Enabled = blnTieneArchivo && (objEstado == EstadoReproduccion.Reproduciendo || objEstado == EstadoReproduccion.Pausado);
            trkProgreso.Enabled = blnTieneArchivo;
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

            lblMensajeContextual.Text = $"{strTitulo}: {strMensaje}";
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

            if (picVisualizador is not null)
            {
                picVisualizador.Image = null;
            }

            _objBitmapLienzo?.Dispose();
            _objBitmapLienzo = null;
            _objControlador?.Dispose();
        }
    }
}
